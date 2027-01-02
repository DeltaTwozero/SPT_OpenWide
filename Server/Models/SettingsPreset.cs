using System.Text.Json.Serialization;

namespace OpenWide.Server.Models;

/// <summary>A named set of settings that can be picked on the SIC page.</summary>
public sealed class SettingsPreset
{
    public const string DefaultId = "default";
    public const string DefaultName = "Default";

    [JsonPropertyName("id")]
    public string Id { get; set; } = "";

    [JsonPropertyName("name")]
    public string Name { get; set; } = "";

    [JsonPropertyName("settings")]
    public OpenWideConfig Settings { get; set; } = new();

    /// <summary>The Default preset always exists. Its settings can change, but it can't be renamed or deleted.</summary>
    [JsonIgnore]
    public bool IsDefault => Id == DefaultId;
}

/// <summary>Shape of presets.json. The active preset's settings are also in config.json, which is what the client gets.</summary>
public sealed class PresetStore
{
    [JsonPropertyName("activePresetId")]
    public string ActivePresetId { get; set; } = SettingsPreset.DefaultId;

    [JsonPropertyName("presets")]
    public List<SettingsPreset> Presets { get; set; } = [];
}
