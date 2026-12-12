using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using SleeperAgent.Core;

namespace SleeperAgent;

public partial class SettingsDialog : Window
{
    internal sealed record Result(int IdleMinutes, bool Hibernate, string[] KeepAwake, bool StartWithWindows, bool AutoUpdate);

    private readonly Func<Task>? _checkNow;

    // Avalonia's runtime XAML loader needs a public parameterless constructor.
    public SettingsDialog()
    {
        InitializeComponent();
    }

    internal SettingsDialog(SleeperSettings settings, bool startWithWindows, string version, Func<Task> checkNow) : this()
    {
        _checkNow = checkNow;
        IdleAction.SelectedIndex = settings.Hibernate ? 1 : 0;
        IdleMinutes.Value = settings.IdleMinutes;
        KeepAwake.Text = string.Join(Environment.NewLine, settings.KeepAwake);
        StartWithWindows.IsChecked = startWithWindows;
        StartWithWindows.IsEnabled = !Program.TestRun;
        AutoUpdate.IsChecked = settings.AutoUpdateApp;
        VersionText.Text = $"Version {version}";
        KeyDown += (_, e) => { if (e.Key == Key.Escape) Close(); };
    }

    private void Save_Click(object? sender, RoutedEventArgs e) =>
        Close(new Result((int)(IdleMinutes.Value ?? 60), IdleAction.SelectedIndex == 1, IdleRules.ParseNames(KeepAwake.Text),
            StartWithWindows.IsChecked == true, AutoUpdate.IsChecked == true));

    private void Cancel_Click(object? sender, RoutedEventArgs e) => Close();

    // The answer goes to the main window's log.
    private async void CheckNow_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button) button.IsEnabled = false;
        try { if (_checkNow != null) await _checkNow(); }
        finally { if (sender is Button b) b.IsEnabled = true; }
    }
}
