using System.IO.Pipes;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Threading;

namespace SleeperAgent;

internal static class Program
{
    // Per user, so two people signed in to one computer each get their own copy.
    private static string InstanceName = "SleeperAgent-" + Environment.UserName;

    // Settings live here. --data points somewhere else, handy for a test run.
    public static string DataFolder { get; private set; } =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SleeperAgent");

    // A --data run: leaves the installed copy's startup entry alone.
    public static bool TestRun { get; private set; }

    // It starts in the tray; --show is how the updater brings back a copy whose window was open.
    public static bool StartShown { get; private set; }

    [STAThread]
    public static void Main(string[] args)
    {
        StartShown = args.Contains("--show", StringComparer.OrdinalIgnoreCase);
        var data = Array.IndexOf(args, "--data");
        if (data >= 0 && data + 1 < args.Length)
        {
            DataFolder = Path.GetFullPath(args[data + 1]);
            TestRun = true;
            // A test run gets its own instance, and leaves the installed copy's settings and startup entry alone.
            InstanceName += "-" + Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(
                System.Text.Encoding.UTF8.GetBytes(DataFolder.ToUpperInvariant())))[..12];
        }
        else MoveFromZuulSleep();
        // Two copies would both try to put the computer to sleep, so a second launch just shows the first.
        using var running = new Mutex(false, InstanceName, out var first);
        if (!first && ShowOpenCopy()) return;
        ListenForCopies();
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();

    // It used to be called zuul Sleep. Brings the old settings and startup entry along, once.
    private static void MoveFromZuulSleep()
    {
        var old = Path.Combine(Path.GetDirectoryName(DataFolder)!, "zuulSleep");
        if (Directory.Exists(old) && !Directory.Exists(DataFolder))
        {
            // If the old copy is still running and holds a file, carry on in the old folder.
            try { Directory.Move(old, DataFolder); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { DataFolder = old; }
        }
        try { StartWithWindows.MoveOldEntry(); }
        catch (Exception e) when (e is UnauthorizedAccessException or IOException or System.Security.SecurityException) { }
    }

    // False when the open copy doesn't answer, so this one starts instead of doing nothing.
    private static bool ShowOpenCopy()
    {
        try
        {
            // Lets the open copy take the foreground; Windows only allows that with this process's say-so.
            AllowSetForegroundWindow(-1);
            using var pipe = new NamedPipeClientStream(".", InstanceName, PipeDirection.Out);
            // Connecting is the whole message; the open copy hangs up straight away.
            pipe.Connect(2000);
            return true;
        }
        catch (Exception e) when (e is IOException or TimeoutException or UnauthorizedAccessException) { return false; }
    }

    private static void ListenForCopies() => new Thread(() =>
    {
        while (true)
        {
            try
            {
                using var pipe = new NamedPipeServerStream(InstanceName, PipeDirection.In,
                    NamedPipeServerStream.MaxAllowedServerInstances, PipeTransmissionMode.Byte, PipeOptions.CurrentUserOnly);
                pipe.WaitForConnection();
                Dispatcher.UIThread.Post(() => App.Window?.ShowWindow());
            }
            catch (IOException) { return; }
        }
    }) { IsBackground = true }.Start();

    [DllImport("user32.dll")]
    private static extern bool AllowSetForegroundWindow(int processId);
}
