using System.Text.Json;

namespace SleeperAgent.Core;

// A null DarkTheme follows Windows. Hibernate false means sleep.
// Start with Windows isn't kept here; the Run key in the registry is the only copy.
public sealed record SleeperSettings(string? ColorTheme = null, bool? DarkTheme = null, int IdleMinutes = 60, bool Hibernate = true,
    bool Monitoring = true, bool AutoUpdateApp = true, int AppCheckHours = 24, DateTime? AppCheckUtc = null, string? LastVersion = null)
{
    // Window titles that keep the computer awake while open, matched anywhere in the title, any case.
    public static readonly string[] DefaultKeepAwake = ["VMWare", "Chrome Remote Desktop", "VMWare Horizon Client"];
    public string[] KeepAwake { get; init; } = DefaultKeepAwake;

    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true, PropertyNameCaseInsensitive = true };

    public static SleeperSettings Read(string path)
    {
        try { return JsonSerializer.Deserialize<SleeperSettings>(File.ReadAllText(path), JsonOptions) ?? new(); }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException) { return new(); }
    }

    public void Save(string path) => AtomicFile.WriteAllText(path, JsonSerializer.Serialize(this, JsonOptions));
}
