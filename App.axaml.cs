using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;

namespace zuul;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Starts in the tray, so the window isn't the lifetime's MainWindow (that would show it).
            desktop.ShutdownMode = ShutdownMode.OnExplicitShutdown;
            _ = new MainWindow();
        }

        base.OnFrameworkInitializationCompleted();
    }
}
