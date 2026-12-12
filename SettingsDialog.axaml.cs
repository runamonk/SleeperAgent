using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace zuul;

public partial class SettingsDialog : Window
{
    internal sealed record Result(int IdleMinutes, bool Hibernate, bool StartWithWindows);

    // Avalonia's runtime XAML loader needs a public parameterless constructor.
    public SettingsDialog()
    {
        InitializeComponent();
    }

    internal SettingsDialog(SleepSettings settings, bool startWithWindows) : this()
    {
        IdleAction.SelectedIndex = settings.Hibernate ? 1 : 0;
        IdleMinutes.Value = settings.IdleMinutes;
        StartWithWindows.IsChecked = startWithWindows;
        KeyDown += (_, e) => { if (e.Key == Key.Escape) Close(); };
    }

    private void Save_Click(object? sender, RoutedEventArgs e) =>
        Close(new Result((int)(IdleMinutes.Value ?? 60), IdleAction.SelectedIndex == 1, StartWithWindows.IsChecked == true));

    private void Cancel_Click(object? sender, RoutedEventArgs e) => Close();
}
