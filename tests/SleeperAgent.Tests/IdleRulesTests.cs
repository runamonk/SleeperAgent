using SleeperAgent.Core;

namespace SleeperAgent.Tests;

public class IdleRulesTests
{
    [Fact]
    public void NamesSplitOnLinesAndCommas()
    {
        Assert.Equal(["VMWare", "Chrome Remote Desktop", "Plex"], IdleRules.ParseNames("VMWare, Chrome Remote Desktop\r\n\r\n  Plex \nvmware"));
        Assert.Empty(IdleRules.ParseNames(null));
        Assert.Empty(IdleRules.ParseNames(" ,\n "));
    }

    [Fact]
    public void KeepAwakeMatchesAnywhereInATitleIgnoringCase()
    {
        string[] titles = ["Inbox - Outlook", "anton - chrome remote desktop - Google Chrome"];
        Assert.Equal(("Chrome Remote Desktop", titles[1]), IdleRules.KeepAwake(titles, ["Plex", "Chrome Remote Desktop"]));
        Assert.Null(IdleRules.KeepAwake(titles, ["Plex"]));
        Assert.Null(IdleRules.KeepAwake(titles, []));
    }

    [Fact]
    public void RemainingStopsAtZero()
    {
        Assert.Equal(TimeSpan.FromMinutes(45), IdleRules.Remaining(TimeSpan.FromMinutes(15), 60));
        Assert.Equal(TimeSpan.Zero, IdleRules.Remaining(TimeSpan.FromMinutes(61), 60));
        Assert.Equal(TimeSpan.FromSeconds(30), IdleRules.Remaining(TimeSpan.FromSeconds(30), 0));
    }

    [Fact]
    public void DescribeRoundsMinutesUp()
    {
        Assert.Equal("45 s", IdleRules.Describe(TimeSpan.FromSeconds(45)));
        Assert.Equal("2 min", IdleRules.Describe(TimeSpan.FromSeconds(61)));
        Assert.Equal("1 h", IdleRules.Describe(TimeSpan.FromMinutes(60)));
        Assert.Equal("1 h 5 min", IdleRules.Describe(TimeSpan.FromMinutes(65)));
    }
}
