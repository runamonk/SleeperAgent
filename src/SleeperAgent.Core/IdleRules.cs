namespace SleeperAgent.Core;

public static class IdleRules
{
    // One name per line; commas also split, as the old keepawake setting did.
    public static string[] ParseNames(string? text) =>
        (text ?? "").Split([',', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase).ToArray();

    // The first open window whose title holds one of the names, or null.
    public static (string Name, string Title)? KeepAwake(IEnumerable<string> titles, IReadOnlyList<string> names)
    {
        foreach (var title in titles)
            foreach (var name in names)
                if (name.Length > 0 && title.Contains(name, StringComparison.OrdinalIgnoreCase))
                    return (name, title);
        return null;
    }

    // How long until it acts; zero once the idle time is up.
    public static TimeSpan Remaining(TimeSpan idle, int idleMinutes)
    {
        var left = TimeSpan.FromMinutes(Math.Max(1, idleMinutes)) - idle;
        return left > TimeSpan.Zero ? left : TimeSpan.Zero;
    }

    // "45 s", "12 min", "1 h 5 min".
    public static string Describe(TimeSpan span)
    {
        if (span < TimeSpan.FromMinutes(1)) return $"{Math.Max(0, (int)span.TotalSeconds)} s";
        var minutes = (int)Math.Ceiling(span.TotalMinutes - 1e-9);
        return minutes < 60 ? $"{minutes} min" : minutes % 60 == 0 ? $"{minutes / 60} h" : $"{minutes / 60} h {minutes % 60} min";
    }
}
