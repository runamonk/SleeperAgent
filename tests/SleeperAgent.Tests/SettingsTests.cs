using SleeperAgent.Core;

namespace SleeperAgent.Tests;

public sealed class SettingsTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "SleeperAgent-settings-test-" + Guid.NewGuid().ToString("N"));
    private string FilePath => Path.Combine(_folder, "settings.json");

    [Fact]
    public void ReadsTheOldSleepFile()
    {
        Directory.CreateDirectory(_folder);
        File.WriteAllText(FilePath, """{"ColorTheme":"Nord","DarkTheme":true,"IdleMinutes":30,"Hibernate":false}""");
        var settings = SleeperSettings.Read(FilePath);
        Assert.Equal("Nord", settings.ColorTheme);
        Assert.Equal(30, settings.IdleMinutes);
        Assert.False(settings.Hibernate);
        Assert.True(settings.Monitoring);
        Assert.True(settings.AutoUpdateApp);
        Assert.Equal(SleeperSettings.DefaultKeepAwake, settings.KeepAwake);
    }

    [Fact]
    public void SavedSettingsComeBack()
    {
        var saved = new SleeperSettings(IdleMinutes: 15, Monitoring: false) { KeepAwake = ["Plex"] };
        saved.Save(FilePath);
        var read = SleeperSettings.Read(FilePath);
        Assert.Equal(15, read.IdleMinutes);
        Assert.False(read.Monitoring);
        Assert.Equal(["Plex"], read.KeepAwake);
    }

    [Fact]
    public void AMissingOrBrokenFileGivesDefaults()
    {
        Assert.Equal(60, SleeperSettings.Read(FilePath).IdleMinutes);
        Directory.CreateDirectory(_folder);
        File.WriteAllText(FilePath, "{ not json");
        Assert.Equal(60, SleeperSettings.Read(FilePath).IdleMinutes);
    }

    public void Dispose() { if (Directory.Exists(_folder)) Directory.Delete(_folder, true); }
}
