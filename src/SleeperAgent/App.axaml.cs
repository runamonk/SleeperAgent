using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;

namespace SleeperAgent;

public partial class App : Application
{
    internal static MainWindow? Window { get; private set; }

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Lives in the tray, so the window isn't the lifetime's MainWindow (that would show it).
            desktop.ShutdownMode = ShutdownMode.OnExplicitShutdown;
            Window = new MainWindow();
            if (!Program.StartInTray) Window.ShowWindow();
        }

        base.OnFrameworkInitializationCompleted();
    }
}
