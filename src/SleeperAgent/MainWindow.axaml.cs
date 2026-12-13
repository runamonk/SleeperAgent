using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Avalonia.Threading;
using Microsoft.Win32;
using SleeperAgent.Core;

namespace SleeperAgent;

public partial class MainWindow : Window
{
    private const int MaxLogLines = 300;
    private static string SettingsPath => Path.Combine(Program.DataFolder, "settings.json");

    private readonly Input _input = new();
    private readonly ThemeCatalog _themes = new(Program.DataFolder);
    private readonly DispatcherTimer _tick = new() { Interval = TimeSpan.FromSeconds(5) };
    private readonly NativeMenuItem _menuMonitoring = new("Monitoring") { ToggleType = MenuItemToggleType.CheckBox };
    private readonly NativeMenuItem _menuSleep = new("Sleep now");
    private readonly List<string> _log = [];
    private readonly TrayIcon _tray;
    private SleeperSettings _settings = SleeperSettings.Read(SettingsPath);
    // Idle time counts from here at the latest: start, waking up, or its own sleep.
    private long _restarted = Environment.TickCount64;
    private string? _keptBy;
    private volatile bool _appRequestSleep;
    private bool _quitting;

    public MainWindow()
    {
        InitializeComponent();
        try { _themes.Reload(_settings.ColorTheme); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or InvalidDataException or System.Text.Json.JsonException)
        { Log("Couldn't read themes.json, so the built-in themes are used: " + e.Message); }
        _tray = AddTrayIcon();
        // Subscribed off the UI thread, so the event arrives straight away instead of
        // waiting for a UI thread that is stuck inside our own SetSuspendState.
        Task.Run(() => SystemEvents.PowerModeChanged += OnPowerModeChanged).Wait();
        Opened += (_, _) => AppThemes.ApplyTitleBar(this, _themes.Resolve(_settings));
        Activated += (_, _) => ScrollLogToEnd();
        PropertyChanged += (_, e) =>
        {
            if (e.Property == WindowStateProperty && WindowState == WindowState.Minimized) Hide();
        };
        // The title bar's X hides to the tray; Quit is on the tray icon's menu.
        Closing += (_, e) =>
        {
            if (_quitting) return;
            e.Cancel = true;
            Hide();
        };
        KeyDown += (_, e) => { if (e.Key == Key.Escape) Hide(); };
        MonitorSwitch.IsChecked = _settings.Monitoring;
        MonitorSwitch.IsCheckedChanged += (_, _) => SetMonitoring(MonitorSwitch.IsChecked == true);
        _menuMonitoring.IsChecked = _settings.Monitoring;
        _tick.Tick += (_, _) => Tick();
        _tick.Start();
        Log(_settings.Monitoring ? "Monitoring." : "Monitoring is off.");
        ApplyTheme();
        InitializeAppUpdates();
        Tick();
    }

    internal void ShowWindow()
    {
        Show();
        WindowState = WindowState.Normal;
        Activate();
    }

    private TrayIcon AddTrayIcon()
    {
        var open = new NativeMenuItem("Open Sleeper Agent");
        open.Click += (_, _) => ShowWindow();
        _menuMonitoring.Click += (_, _) => MonitorSwitch.IsChecked = MonitorSwitch.IsChecked != true;
        _menuSleep.Click += (_, _) => SleepNow();
        var update = new NativeMenuItem("Check for updates");
        update.Click += async (_, _) => await CheckNow();
        var quit = new NativeMenuItem("Quit");
        quit.Click += (_, _) => Quit();
        var tray = new TrayIcon
        {
            Icon = Icon,
            ToolTipText = "Sleeper Agent",
            Menu = new NativeMenu { Items = { open, _menuMonitoring, _menuSleep, new NativeMenuItemSeparator(), update, quit } }
        };
        tray.Clicked += (_, _) => ShowWindow();
        TrayIcon.SetIcons(Application.Current!, new TrayIcons { tray });
        return tray;
    }

    private void Tick()
    {
        var idle = TimeSpan.FromMilliseconds(Math.Min(_input.Idle.TotalMilliseconds, Environment.TickCount64 - _restarted));
        var action = _settings.Hibernate ? "Hibernates" : "Sleeps";
        string status, note;
        if (!_settings.Monitoring)
        {
            _keptBy = null;
            (status, note) = ("Off duty", "Monitoring is off, so it won't sleep on its own.");
        }
        else
        {
            var kept = IdleRules.KeepAwake(OpenWindowTitles(), _settings.KeepAwake);
            if (kept?.Name != _keptBy)
            {
                if (kept is { } k) Log($"Kept awake: \"{k.Title}\" is open.");
                else if (_keptBy != null) Log($"No longer kept awake by {_keptBy}.");
                _keptBy = kept?.Name;
            }
            var left = IdleRules.Remaining(idle, _settings.IdleMinutes);
            if (_keptBy != null)
                (status, note) = ("Kept awake", $"{_keptBy} is open. Idle for {IdleRules.Describe(idle)}.");
            else if (left == TimeSpan.Zero)
            {
                DoSleep(manual: false);
                return;
            }
            else (status, note) = ($"{action} in {IdleRules.Describe(left)}",
                $"Idle for {IdleRules.Describe(idle)} of {IdleRules.Describe(TimeSpan.FromMinutes(_settings.IdleMinutes))}.");
        }
        Status.Text = status;
        IdleNote.Text = note;
        SleepButton.Content = _settings.Hibernate ? "Hibernate now" : "Sleep now";
        _menuSleep.Header = (string)SleepButton.Content;
        _tray.ToolTipText = $"Sleeper Agent: {status}";
    }

    // Titles of the visible top-level windows.
    private static List<string> OpenWindowTitles()
    {
        var titles = new List<string>();
        EnumWindows((window, _) =>
        {
            if (!IsWindowVisible(window)) return true;
            var length = GetWindowTextLength(window);
            if (length == 0) return true;
            var text = new StringBuilder(length + 1);
            GetWindowText(window, text, text.Capacity);
            titles.Add(text.ToString());
            return true;
        }, 0);
        return titles;
    }

    private void Log(string text)
    {
        _log.Add($"{DateTime.Now:g}  {text}");
        if (_log.Count > MaxLogLines) _log.RemoveRange(0, _log.Count - MaxLogLines);
        TextLog.Text = string.Join(Environment.NewLine, _log);
        ScrollLogToEnd();
    }

    private void ScrollLogToEnd() => TextLog.CaretIndex = TextLog.Text?.Length ?? 0;

    private void DoSleep(bool manual)
    {
        var action = _settings.Hibernate ? "Hibernating" : "Sleeping";
        Log(manual ? $"{action} now, as asked." : $"{action}: idle for {_settings.IdleMinutes} min.");
        _appRequestSleep = true;
        try
        {
            if (!SetSuspendState(_settings.Hibernate, true, true))
                Log($"Windows refused (error {Marshal.GetLastWin32Error()}). Is {(_settings.Hibernate ? "hibernation" : "sleep")} turned on?");
        }
        finally
        {
            _appRequestSleep = false;
            _restarted = Environment.TickCount64;
        }
    }

    private void SleepNow()
    {
        Hide();
        DoSleep(manual: true);
        Tick();
    }

    private void Sleep_Click(object? sender, RoutedEventArgs e) => SleepNow();

    private void SetMonitoring(bool on)
    {
        if (on == _settings.Monitoring) return;
        Save(_settings with { Monitoring = on });
        _menuMonitoring.IsChecked = on;
        _restarted = Environment.TickCount64;
        Log(on ? "Monitoring." : "Monitoring is off.");
        Tick();
    }

    private void Quit()
    {
        _quitting = true;
        SystemEvents.PowerModeChanged -= OnPowerModeChanged;
        _tick.Stop();
        _appUpdateTimer.Stop();
        _input.Dispose();
        _tray.Dispose();
        Close();
        (Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.Shutdown();
    }

    // Runs on the SystemEvents thread.
    private void OnPowerModeChanged(object? sender, PowerModeChangedEventArgs e)
    {
        var ours = _appRequestSleep;
        Dispatcher.UIThread.Post(() =>
        {
            _restarted = Environment.TickCount64;
            if (e.Mode == PowerModes.Suspend && !ours) Log("Windows went to sleep.");
            else if (e.Mode == PowerModes.Resume) Log("Awake again.");
            Tick();
        });
    }

    private void Save(SleeperSettings settings)
    {
        _settings = settings;
        try { _settings.Save(SettingsPath); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { Log("Couldn't save settings: " + e.Message); }
    }

    private async void Settings_Click(object? sender, RoutedEventArgs e)
    {
        var startsWithWindows = false;
        try { startsWithWindows = StartWithWindows.IsOn; }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or System.Security.SecurityException)
        { Log("Couldn't read the startup setting: " + error.Message); }

        var dialog = new SettingsDialog(_settings, startsWithWindows, AppVersion, CheckNow);
        dialog.Opened += (_, _) => AppThemes.ApplyTitleBar(dialog, _themes.Resolve(_settings));
        if (await dialog.ShowDialog<SettingsDialog.Result?>(this) is not { } result) return;

        Save(_settings with { IdleMinutes = result.IdleMinutes, Hibernate = result.Hibernate, AutoUpdateApp = result.AutoUpdate }
            with { KeepAwake = result.KeepAwake });
        if (result.StartWithWindows != startsWithWindows)
        {
            try { StartWithWindows.Set(result.StartWithWindows); }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or System.Security.SecurityException)
            { Log("Couldn't change the startup setting: " + error.Message); }
        }
        Tick();
    }

    private void Theme_Click(object? sender, RoutedEventArgs e)
    {
        var active = _themes.Resolve(_settings);
        var menu = new MenuFlyout { Placement = PlacementMode.Top };
        // Disabled so it can't be picked, but in the theme's text color rather than the dim disabled one.
        var heading = new TextBlock { Text = "APPEARANCE" };
        heading.Bind(TextBlock.ForegroundProperty, new DynamicResourceExtension("AppTextBrush"));
        menu.Items.Add(new MenuItem { Header = heading, IsEnabled = false });
        foreach (var theme in _themes.Themes.OrderBy(t => t.Name, StringComparer.CurrentCultureIgnoreCase))
        {
            var row = new Grid { ColumnDefinitions = new ColumnDefinitions("24,*,24"), Width = 230 };
            row.Children.Add(new TextBlock { Text = theme.Name == active.Name ? "●" : "○", Foreground = new SolidColorBrush(Color.Parse(theme.Accent)) });
            var label = new TextBlock { Text = theme.Name };
            Grid.SetColumn(label, 1);
            row.Children.Add(label);
            var swatch = new Border { Width = 16, Height = 16, CornerRadius = new CornerRadius(8), BorderThickness = new Thickness(1),
                Background = new SolidColorBrush(Color.Parse(theme.Swatch ?? theme.Accent)) };
            swatch.Bind(Border.BorderBrushProperty, new DynamicResourceExtension("AppLineBrush"));
            Grid.SetColumn(swatch, 2);
            row.Children.Add(swatch);
            var item = new MenuItem { Header = row };
            item.Click += (_, _) =>
            {
                Save(_settings with { ColorTheme = theme.Name, DarkTheme = theme.Dark });
                ApplyTheme();
            };
            menu.Items.Add(item);
        }
        menu.Items.Add(new Separator());
        var edit = new MenuItem { Header = "Edit themes…" };
        edit.Click += async (_, _) =>
        {
            ThemeEditorDialog dialog;
            try { dialog = new ThemeEditorDialog(_themes, _themes.Resolve(_settings).Name); }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                Log("Could not open the themes file: " + error.Message);
                return;
            }
            dialog.Opened += (_, _) => AppThemes.ApplyTitleBar(dialog, _themes.Resolve(_settings));
            if (await dialog.ShowDialog<bool>(this))
            {
                ApplyTheme();
                Log("Themes saved.");
            }
        };
        menu.Items.Add(edit);
        var open = new MenuItem { Header = "Open themes file" };
        open.Click += (_, _) =>
        {
            try
            {
                _themes.EnsureFile();
                Process.Start(new ProcessStartInfo(_themes.FilePath) { UseShellExecute = true });
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or System.ComponentModel.Win32Exception)
            { Log("Couldn't open the themes file: " + error.Message); }
        };
        menu.Items.Add(open);
        var reload = new MenuItem { Header = "Reload themes" };
        reload.Click += (_, _) =>
        {
            try
            {
                _themes.Reload(_settings.ColorTheme);
                ApplyTheme();
                Log("Themes reloaded.");
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or InvalidDataException or System.Text.Json.JsonException)
            { Log("Couldn't reload themes: " + error.Message); }
        };
        menu.Items.Add(reload);
        AppearanceButton.Flyout = menu;
        menu.ShowAt(AppearanceButton);
    }

    private void ApplyTheme()
    {
        var theme = _themes.Resolve(_settings);
        AppThemes.Apply(theme);
        AppThemes.ApplyTitleBar(this, theme);
    }

    [DllImport("powrprof.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.I1)]
    private static extern bool SetSuspendState([MarshalAs(UnmanagedType.I1)] bool hibernate,
        [MarshalAs(UnmanagedType.I1)] bool forceCritical, [MarshalAs(UnmanagedType.I1)] bool disableWakeEvent);

    private delegate bool EnumWindowsProc(IntPtr window, IntPtr data);

    [DllImport("user32.dll")]
    private static extern bool EnumWindows(EnumWindowsProc callback, IntPtr data);

    [DllImport("user32.dll")]
    private static extern bool IsWindowVisible(IntPtr window);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int GetWindowTextLength(IntPtr window);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int GetWindowText(IntPtr window, StringBuilder text, int max);
}
