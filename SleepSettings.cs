using System.Text.Json;
using Microsoft.Win32;

namespace zuul;

// A null DarkTheme follows Windows. Hibernate false means sleep.
// Start with Windows isn't kept here; the Run key in the registry is the only copy.
internal sealed record SleepSettings(string? ColorTheme = null, bool? DarkTheme = null, int IdleMinutes = 60, bool Hibernate = true)
{
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string RunName = "zuulSleep";

    private static string FilePath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "zuulSleep", "settings.json");

    public static SleepSettings Read()
    {
        try { return JsonSerializer.Deserialize<SleepSettings>(File.ReadAllText(FilePath)) ?? new(); }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException) { return new(); }
    }

    public void Save()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        File.WriteAllText(FilePath, JsonSerializer.Serialize(this));
    }

    public static bool StartsWithWindows
    {
        get
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKey);
            return key?.GetValue(RunName) != null;
        }
        set
        {
            using var key = Registry.CurrentUser.CreateSubKey(RunKey);
            if (value) key.SetValue(RunName, $"\"{Environment.ProcessPath}\"");
            else key.DeleteValue(RunName, false);
        }
    }
}
