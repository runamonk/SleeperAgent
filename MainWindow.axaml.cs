using System.Configuration;
using System.Diagnostics;
using System.Runtime.InteropServices;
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

namespace zuul;

public partial class MainWindow : Window
{
    private readonly LowLevelHooks _hooks = new LowLevelHooks();
    private readonly DispatcherTimer _idleCheck = new() { Interval = TimeSpan.FromMinutes(1) };
    private readonly NativeMenuItem _menuToggle = new("Toggle On/Off") { ToggleType = MenuItemToggleType.CheckBox };
    private SleepSettings _settings = SleepSettings.Read();
    private volatile bool _appRequestSleep;
    private bool _quitting;

    public MainWindow()
    {
        InitializeComponent();
        UpdateIdleNote();
        _idleCheck.Tick += (_, _) => DoIdleCheck();
        // Subscribed off the UI thread, so the event arrives straight away instead of
        // waiting for a UI thread that is stuck inside our own SetSuspendState.
        Task.Run(() => SystemEvents.PowerModeChanged += OnPowerModeChanged).Wait();
        AddTrayIcon();
        Opened += (_, _) => AppThemes.ApplyTitleBar(this, AppThemes.Resolve(_settings));
        Activated += (_, _) => ScrollLogToEnd();
        PropertyChanged += (_, e) =>
        {
            if (e.Property == WindowStateProperty && WindowState == WindowState.Minimized) Hide();
        };
        // The title bar's X hides to the tray like Escape; Close quits.
        Closing += (_, e) =>
        {
            if (_quitting) return;
            e.Cancel = true;
            Hide();
        };
        KeyDown += (_, e) => { if (e.Key == Key.Escape) Hide(); };
        MonitorSwitch.IsCheckedChanged += (_, _) => ToggleMonitoring();
        MonitorSwitch.IsChecked = true;
        ApplyTheme();
    }

    [DllImport("powrprof.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.I1)]
    private static extern bool SetSuspendState([MarshalAs(UnmanagedType.I1)] bool hibernate,
        [MarshalAs(UnmanagedType.I1)] bool forceCritical, [MarshalAs(UnmanagedType.I1)] bool disableWakeEvent);

    private void AddTrayIcon()
    {
        _menuToggle.Click += (_, _) => MonitorSwitch.IsChecked = MonitorSwitch.IsChecked != true;
        var sleep = new NativeMenuItem("Sleep");
        sleep.Click += (_, _) => Sleep_Click(null, new RoutedEventArgs());
        var close = new NativeMenuItem("Close");
        close.Click += (_, _) => Quit();
        var tray = new TrayIcon
        {
            Icon = Icon,
            ToolTipText = "zuul Sleep",
            Menu = new NativeMenu { Items = { _menuToggle, sleep, new NativeMenuItemSeparator(), close } }
        };
        tray.Clicked += (_, _) =>
        {
            Show();
            WindowState = WindowState.Normal;
            Activate();
        };
        TrayIcon.SetIcons(Application.Current!, new TrayIcons { tray });
    }

    private void AddToLog(string newText, bool showDateTime, bool clearLog, bool addExtraSpace = false)
    {
        var log = clearLog ? "" : TextLog.Text ?? "";

        if (log.Length > 0)
            log += Environment.NewLine;
        if (addExtraSpace)
            log += Environment.NewLine;

        TextLog.Text = log + (showDateTime ? DateTime.Now + " // " + newText : newText);
        ScrollLogToEnd();
    }

    private void ScrollLogToEnd() => TextLog.CaretIndex = TextLog.Text?.Length ?? 0;

    private bool AllowSleep()
    {
        // checks to see if we have app titles running that we want to keep us awake.
        string[] keepawakeList = (ConfigurationManager.AppSettings["keepawake"] ?? "").ToLower().Split(',');
        bool keepAwake = false;

        if (keepawakeList.Length > 0 && keepawakeList[0].Trim() != "")
        {
            var plist = Process.GetProcesses();
            // check to see if any of our defined processes are there.
            foreach (var p in plist)
            {
                string title = p.MainWindowTitle.ToLower().Trim();
                if (string.IsNullOrEmpty(title))
                    continue;

                Console.WriteLine("Process: " + title);

                foreach (string s in keepawakeList)
                {
                    Console.WriteLine(s + " in " + title + " :" + title.Contains(s.Trim()));
                    if (title.Contains(s.Trim()))
                    {
                        keepAwake = true;

                        AddToLog("Keepawake process: " + title + " found.", false, false);
                        break;
                    }
                }
                if (keepAwake) break;
            }
        }

        AddToLog("Last Input Event: " + _hooks.LastEventTime, false, false);
        AddToLog("Can Sleep: " + !keepAwake, false, false);

        return !keepAwake;
    }

    private void DoIdleCheck()
    {
        if (Convert.ToInt32((DateTime.Now - _hooks.LastEventTime).TotalMinutes) >= _settings.IdleMinutes)
        {
            if (AllowSleep())
                DoSleep(false);
            else
                _hooks.SetLastEventTimeToNow();
        }
    }

    private void DoSleep(bool isManual)
    {
        _appRequestSleep = true;
        var action = _settings.Hibernate ? "hibernate" : "sleep";
        AddToLog(isManual ? $"User initiated {action}." : $"Idle initiated {action}.", true, false);
        SetSuspendState(_settings.Hibernate, true, true);
        _hooks.SetLastEventTimeToNow();
        _appRequestSleep = false;
    }

    private void Quit()
    {
        _quitting = true;
        SystemEvents.PowerModeChanged -= OnPowerModeChanged;
        _idleCheck.Stop();
        _hooks.Stop();
        Close();
        (Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.Shutdown();
    }

    private void Check_Click(object? sender, RoutedEventArgs e) => AllowSleep();

    private void Close_Click(object? sender, RoutedEventArgs e) => Quit();

    private void Hide_Click(object? sender, RoutedEventArgs e) => Hide();

    private void Sleep_Click(object? sender, RoutedEventArgs e)
    {
        Hide();
        DoSleep(true);
    }

    // Runs on the SystemEvents thread.
    private void OnPowerModeChanged(object? sender, PowerModeChangedEventArgs e)
    {
        if (_appRequestSleep) return;
        Dispatcher.UIThread.Post(() =>
        {
            _hooks.SetLastEventTimeToNow();
            if (e.Mode == PowerModes.Suspend)
                AddToLog("System initiated sleep.", true, false);
            else if (e.Mode == PowerModes.Resume)
                AddToLog("System awake.", true, false);
        });
    }

    private void ToggleMonitoring()
    {
        if (MonitorSwitch.IsChecked == true)
        {
            _idleCheck.Start();
            _hooks.Start();
            AddToLog("Monitoring started.", true, false);
        }
        else
        {
            _idleCheck.Stop();
            _hooks.Stop();
            AddToLog("Monitoring stopped.", true, false);
        }

        _menuToggle.IsChecked = MonitorSwitch.IsChecked == true;
    }

    private void UpdateIdleNote() =>
        IdleNote.Text = $"{(_settings.Hibernate ? "Hibernates" : "Sleeps")} after {_settings.IdleMinutes} idle minutes.";

    private async void Settings_Click(object? sender, RoutedEventArgs e)
    {
        var startsWithWindows = false;
        try { startsWithWindows = SleepSettings.StartsWithWindows; }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or System.Security.SecurityException)
        { AddToLog("Could not read the startup setting: " + error.Message, true, false); }

        var dialog = new SettingsDialog(_settings, startsWithWindows);
        dialog.Opened += (_, _) => AppThemes.ApplyTitleBar(dialog, AppThemes.Resolve(_settings));
        if (await dialog.ShowDialog<SettingsDialog.Result?>(this) is not { } result) return;

        _settings = _settings with { IdleMinutes = result.IdleMinutes, Hibernate = result.Hibernate };
        try { _settings.Save(); }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        { AddToLog("Could not save settings: " + error.Message, true, false); }
        if (result.StartWithWindows != startsWithWindows)
        {
            try { SleepSettings.StartsWithWindows = result.StartWithWindows; }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or System.Security.SecurityException)
            { AddToLog("Could not change the startup setting: " + error.Message, true, false); }
        }
        UpdateIdleNote();
    }

    private void Theme_Click(object? sender, RoutedEventArgs e)
    {
        var active = AppThemes.Resolve(_settings);
        var menu = new MenuFlyout { Placement = PlacementMode.Top };
        // Disabled so it can't be picked, but in the theme's text color rather than the dim disabled one.
        var heading = new TextBlock { Text = "APPEARANCE" };
        heading.Bind(TextBlock.ForegroundProperty, new DynamicResourceExtension("AppTextBrush"));
        menu.Items.Add(new MenuItem { Header = heading, IsEnabled = false });
        foreach (var theme in AppThemes.All)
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
                _settings = _settings with { ColorTheme = theme.Name, DarkTheme = theme.Dark };
                try { _settings.Save(); }
                catch (Exception error) when (error is IOException or UnauthorizedAccessException)
                { AddToLog("Could not remember the theme: " + error.Message, true, false); }
                ApplyTheme();
            };
            menu.Items.Add(item);
        }
        AppearanceButton.Flyout = menu;
        menu.ShowAt(AppearanceButton);
    }

    private void ApplyTheme()
    {
        var theme = AppThemes.Resolve(_settings);
        AppThemes.Apply(theme);
        AppThemes.ApplyTitleBar(this, theme);
    }
}
