using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace TILageMonitor;

public sealed class AppSettings
{
    /// <summary>
    /// UI language: "system" follows Windows, "de" forces German, "en" forces English.
    /// </summary>
    [JsonPropertyName("language")]
    public string Language { get; set; } = "system";

    [JsonPropertyName("darkMode")]
    public bool DarkMode { get; set; }

    [JsonPropertyName("autoStart")]
    public bool AutoStart { get; set; }

    /// <summary>
    /// Downloads verified releases and installs them silently after the app closes.
    /// Default is opt-in to keep update control with the user.
    /// </summary>
    [JsonPropertyName("autoInstallUpdates")]
    public bool AutoInstallUpdates { get; set; }

    /// <summary>Last release whose automatic installer could not be started successfully.</summary>
    [JsonPropertyName("lastAutoInstallFailureVersion")]
    public string? LastAutoInstallFailureVersion { get; set; }

    /// <summary>UTC time before which the same failed automatic update is not retried.</summary>
    [JsonPropertyName("autoInstallRetryAfterUtc")]
    public DateTime? AutoInstallRetryAfterUtc { get; set; }

    /// <summary>
    /// Globale Benachrichtigungen (Toasts/Balloons). Default: true.
    /// Tray-Menü kann dies umschalten; pro-Dienst Filter gilt nur wenn aktiv.
    /// </summary>
    [JsonPropertyName("notificationsEnabled")]
    public bool NotificationsEnabled { get; set; } = true;

    /// <summary>
    /// Pro-Dienst Benachrichtigungen. Fehlende Keys = aktiviert.
    /// Keys: erezept, epa, kim, wanda, ogd, vsdm, tianschluss
    /// </summary>
    [JsonPropertyName("notifyServices")]
    public Dictionary<string, bool> NotifyServices { get; set; } = CreateDefaultNotifyServices();

    /// <summary>Lokale Konnektor-Anbindung (optional).</summary>
    [JsonPropertyName("connector")]
    public ConnectorSettings Connector { get; set; } = new();

    public static readonly string[] ServiceKeys =
    [
        "erezept", "epa", "kim", "wanda", "ogd", "vsdm", "tianschluss"
    ];

    public static readonly Dictionary<string, string> ServiceDisplayNames =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["erezept"] = "eRezept",
            ["epa"] = "ePA",
            ["kim"] = "KIM",
            ["wanda"] = "WANDA",
            ["ogd"] = "OGD",
            ["vsdm"] = "VSDM",
            ["tianschluss"] = "TI-Anschluss",
            // Eigener Key fuer den lokalen Konnektor-Verlauf. Der laeuft nicht ueber die
            // gematik-API, sondern ausschliesslich ueber den Konnektor selbst.
            ["konnektor"] = "Konnektor"
        };

    public static Dictionary<string, bool> CreateDefaultNotifyServices()
    {
        var dict = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
        foreach (var key in ServiceKeys)
            dict[key] = true;
        return dict;
    }

    /// <summary>True, wenn Benachrichtigungen für diesen Dienst aktiv sind (Default: true).</summary>
    public bool IsNotifyEnabled(string serviceKey)
    {
        if (NotifyServices is null || NotifyServices.Count == 0)
            return true;

        if (NotifyServices.TryGetValue(serviceKey, out var enabled))
            return enabled;

        // Case-insensitive fallback
        foreach (var kv in NotifyServices)
        {
            if (string.Equals(kv.Key, serviceKey, StringComparison.OrdinalIgnoreCase))
                return kv.Value;
        }

        return true;
    }

    public void EnsureNotifyDefaults()
    {
        Connector ??= new ConnectorSettings();
        NotifyServices ??= new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
        foreach (var key in ServiceKeys)
        {
            if (!NotifyServices.ContainsKey(key) &&
                !NotifyServices.Keys.Any(k => string.Equals(k, key, StringComparison.OrdinalIgnoreCase)))
            {
                NotifyServices[key] = true;
            }
        }
    }
}

public static class SettingsStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private static string SettingsDirectory =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "TILageMonitor");

    public static string SettingsPath =>
        Path.Combine(SettingsDirectory, "settings.json");

    public static string SettingsDirectoryPath => SettingsDirectory;

    public static bool Exists => File.Exists(SettingsPath);

    /// <summary>
    /// True, wenn eine vorhandene Einstellungsdatei nicht gelesen werden konnte (gesperrt).
    /// Dann wird nicht gespeichert – sonst ueberschriebe der naechste Save die echten
    /// Einstellungen (Konnektor-Zugang, Home Assistant) mit Standardwerten.
    /// </summary>
    private static bool _saveBlocked;

    public static AppSettings Load()
    {
        if (!File.Exists(SettingsPath))
            return Defaults();

        string? json = null;
        for (var attempt = 0; attempt < 5 && json is null; attempt++)
        {
            try
            {
                json = File.ReadAllText(SettingsPath);
            }
            catch (IOException)
            {
                // Kurz gesperrt (Virenscanner, Sicherung) – nicht gleich aufgeben.
                Thread.Sleep(200);
            }
            catch (UnauthorizedAccessException)
            {
                break;
            }
        }

        if (json is null)
        {
            _saveBlocked = true;
            return Defaults();
        }

        try
        {
            var settings = JsonSerializer.Deserialize<AppSettings>(json, JsonOptions) ?? new AppSettings();
            settings.EnsureNotifyDefaults();
            return settings;
        }
        catch (JsonException)
        {
            // Beschaedigt: die Datei zur Seite legen, damit nichts unwiederbringlich verloren
            // geht, und mit Standardwerten weitermachen.
            try
            {
                File.Copy(SettingsPath, SettingsPath + $".defekt-{DateTime.Now:yyyyMMdd-HHmmss}", overwrite: true);
            }
            catch
            {
                _saveBlocked = true; // ohne Sicherung lieber nicht ueberschreiben
            }
            return Defaults();
        }

        static AppSettings Defaults()
        {
            var defaults = new AppSettings();
            defaults.EnsureNotifyDefaults();
            return defaults;
        }
    }

    public static void Save(AppSettings settings)
    {
        if (_saveBlocked)
            return;
        try
        {
            settings.EnsureNotifyDefaults();
            Directory.CreateDirectory(SettingsDirectory);
            AtomicJsonStore.Write(SettingsPath, settings, JsonOptions);
        }
        catch
        {
            // Einstellungen sind optional – Fehler still ignorieren
        }
    }
}
