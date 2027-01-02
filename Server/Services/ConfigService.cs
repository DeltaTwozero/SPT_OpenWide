using System.Reflection;
using OpenWide.Server.Models;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Helpers;
using SPTarkov.Server.Core.Helpers.Server;
using SPTarkov.Server.Core.Models.Utils;
using SPTarkov.Server.Core.Utils;

namespace OpenWide.Server.Services;

/// <summary>
/// Holds the settings and presets. config.json has the settings in use, presets.json has every preset.
/// presets.json isn't part of the release, so updating the mod never overwrites it.
/// </summary>
[Injectable(InjectionType.Singleton)]
public class ConfigService(ModHelper modHelper, JsonUtil jsonUtil, ISptLogger<ConfigService> logger)
{
    public const int MaxPresetNameLength = 40;

    private readonly string _modFolder = modHelper.GetAbsolutePathToModFolder(Assembly.GetExecutingAssembly());
    private readonly SemaphoreSlim _lock = new(1, 1);

    private PresetStore _store = new() { Presets = [new SettingsPreset { Id = SettingsPreset.DefaultId, Name = SettingsPreset.DefaultName }] };

    private string ConfigPath => Path.Combine(_modFolder, "config.json");
    private string PresetsPath => Path.Combine(_modFolder, "presets.json");

    /// <summary>The settings in use, which are those of the active preset.</summary>
    public OpenWideConfig Config => ActivePreset.Settings;

    /// <summary>Every preset, Default first.</summary>
    public IReadOnlyList<SettingsPreset> Presets => _store.Presets;

    public SettingsPreset ActivePreset => Active(_store);

    public async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        var config = await jsonUtil.DeserializeFromFileAsync<OpenWideConfig>(ConfigPath, cancellationToken);
        var store = await LoadPresetsAsync(cancellationToken) ?? new PresetStore();

        var defaultPreset = store.Presets.FirstOrDefault(p => p.IsDefault)
            ?? new SettingsPreset { Id = SettingsPreset.DefaultId, Settings = GetDefaults() };
        defaultPreset.Name = SettingsPreset.DefaultName;
        store.Presets = [defaultPreset, .. store.Presets.Where(p => !p.IsDefault)];

        if (store.Presets.All(p => p.Id != store.ActivePresetId))
        {
            store.ActivePresetId = SettingsPreset.DefaultId;
        }

        if (config is null)
        {
            logger.Warning("[Open Wide] Could not read config.json, using the settings of the active preset");
            await PersistAsync(store);
            return;
        }

        // config.json can be edited by hand, so it wins over the copy in presets.json.
        // Without a presets.json this also makes the existing settings the Default preset.
        Active(store).Settings = config;
        _store = store;
    }

    /// <summary>The settings the mod ships with. Does not change or save the current config.</summary>
    public OpenWideConfig GetDefaults()
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("default-config.json")
            ?? throw new InvalidOperationException("default-config.json is missing from the server mod");
        using var reader = new StreamReader(stream);
        return jsonUtil.Deserialize<OpenWideConfig>(reader.ReadToEnd())
            ?? throw new InvalidOperationException("default-config.json could not be read");
    }

    /// <summary>Saves settings to one preset. They're only used in raids while that preset is active.</summary>
    public Task<bool> SaveAsync(string presetId, OpenWideConfig config) =>
        UpdateAsync(store =>
        {
            var index = store.Presets.FindIndex(p => p.Id == presetId);
            if (index < 0)
            {
                return false;
            }

            store.Presets[index] = new SettingsPreset { Id = presetId, Name = store.Presets[index].Name, Settings = config };
            return true;
        });

    /// <summary>Makes a preset the active one.</summary>
    public Task<bool> SwitchAsync(string presetId) =>
        UpdateAsync(store =>
        {
            store.ActivePresetId = presetId;
            return store.Presets.Any(p => p.Id == presetId);
        });

    /// <summary>Adds a preset with these settings under a free name ("Preset 1", ...) and makes it active.</summary>
    public async Task<SettingsPreset> CreateAsync(OpenWideConfig config)
    {
        var preset = new SettingsPreset { Id = Guid.NewGuid().ToString("N"), Settings = config };
        await UpdateAsync(store =>
        {
            var number = 1;
            while (IsNameTaken(store, $"Preset {number}", preset.Id))
            {
                number++;
            }

            preset.Name = $"Preset {number}";
            store.Presets.Add(preset);
            store.ActivePresetId = preset.Id;
            return true;
        });

        return preset;
    }

    /// <summary>Renames a preset. Returns the reason if it can't, or null when it worked.</summary>
    public async Task<string?> RenameAsync(string presetId, string? name)
    {
        var newName = name?.Trim() ?? "";
        if (newName.Length == 0)
        {
            return "Enter a name for the preset.";
        }

        if (newName.Length > MaxPresetNameLength)
        {
            return $"Preset names can be up to {MaxPresetNameLength} characters.";
        }

        string? error = null;
        await UpdateAsync(store =>
        {
            var index = store.Presets.FindIndex(p => p.Id == presetId);
            if (index < 0)
            {
                error = "This preset no longer exists.";
            }
            else if (store.Presets[index].IsDefault)
            {
                error = "The Default preset can't be renamed.";
            }
            else if (IsNameTaken(store, newName, presetId))
            {
                error = $"There is already a preset named \"{newName}\".";
            }
            else
            {
                store.Presets[index] = new SettingsPreset { Id = presetId, Name = newName, Settings = store.Presets[index].Settings };
            }

            return error is null;
        });

        return error;
    }

    /// <summary>Deletes a preset. If it was the active one, Default becomes active.</summary>
    public Task<bool> DeleteAsync(string presetId) =>
        UpdateAsync(store =>
        {
            if (store.ActivePresetId == presetId)
            {
                store.ActivePresetId = SettingsPreset.DefaultId;
            }

            return store.Presets.RemoveAll(p => p.Id == presetId && !p.IsDefault) > 0;
        });

    private static SettingsPreset Active(PresetStore store) => store.Presets.First(p => p.Id == store.ActivePresetId);

    private static bool IsNameTaken(PresetStore store, string name, string exceptId) =>
        store.Presets.Any(p => p.Id != exceptId && string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));

    // Works on a copy and only starts using it once it's on disk. Nothing happens if the change returns false.
    private async Task<bool> UpdateAsync(Func<PresetStore, bool> change)
    {
        await _lock.WaitAsync();
        try
        {
            var copy = new PresetStore { ActivePresetId = _store.ActivePresetId, Presets = [.. _store.Presets] };
            if (!change(copy))
            {
                return false;
            }

            await PersistAsync(copy);
            return true;
        }
        finally
        {
            _lock.Release();
        }
    }

    private async Task PersistAsync(PresetStore store)
    {
        await WriteAsync(PresetsPath, store);
        await WriteAsync(ConfigPath, Active(store).Settings);
        _store = store;
    }

    // Writes to a temporary file first, so a crash can't leave a half-written file behind.
    private async Task WriteAsync<T>(string path, T value)
    {
        var temporary = path + ".tmp";
        await File.WriteAllTextAsync(temporary, jsonUtil.Serialize(value, true));
        File.Move(temporary, path, true);
    }

    private async Task<PresetStore?> LoadPresetsAsync(CancellationToken cancellationToken)
    {
        if (!File.Exists(PresetsPath))
        {
            return null;
        }

        try
        {
            var store = await jsonUtil.DeserializeFromFileAsync<PresetStore>(PresetsPath, cancellationToken);
            if (store?.Presets is not null && store.Presets.All(p => p?.Settings is not null && !string.IsNullOrEmpty(p.Id)))
            {
                return store;
            }
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            logger.Warning($"[Open Wide] {e.Message}");
        }

        // Keep the unreadable file, because the next save would replace it.
        File.Copy(PresetsPath, PresetsPath + ".bad", true);
        logger.Warning("[Open Wide] Could not read presets.json. Kept a copy as presets.json.bad and started with only the Default preset");
        return null;
    }
}
