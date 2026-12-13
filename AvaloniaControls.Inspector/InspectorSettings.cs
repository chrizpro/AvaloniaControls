using System.Text.Json;

namespace AvaloniaControls.Inspector;

/// <summary>Workbench preferences remembered between sessions. Unreadable or unwritable files are ignored.</summary>
internal sealed record InspectorSettings
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true };

    public double? Width { get; init; }
    public double? Height { get; init; }
    public double? TreeWidth { get; init; }
    public InspectionTree TreeMode { get; init; } = InspectionTree.Logical;
    public bool LayoutOverlay { get; init; }
    public string? TimelineKind { get; init; }

    /// <summary>The settings file, or null when AVALONIA_INSPECTOR_SETTINGS is "off".</summary>
    public static string? ResolvePath(InspectorOptions options)
    {
        if (options.SettingsPath != null) return options.SettingsPath;
        var fromEnvironment = Environment.GetEnvironmentVariable("AVALONIA_INSPECTOR_SETTINGS");
        if (string.Equals(fromEnvironment, "off", StringComparison.OrdinalIgnoreCase)) return null;
        return fromEnvironment is { Length: > 0 } ? fromEnvironment
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "AvaloniaControls.Inspector", "inspector.json");
    }

    public static InspectorSettings Load(string? path)
    {
        try
        {
            return path != null && File.Exists(path) ? JsonSerializer.Deserialize<InspectorSettings>(File.ReadAllText(path), Json) ?? new() : new();
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException)
        {
            return new();
        }
    }

    public void Save(string? path)
    {
        if (path == null) return;
        try
        {
            if (Path.GetDirectoryName(path) is { Length: > 0 } directory) Directory.CreateDirectory(directory);
            File.WriteAllText(path, JsonSerializer.Serialize(this, Json));
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException) { }
    }
}
