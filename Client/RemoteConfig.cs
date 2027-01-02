using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using SPTushonka.Common.Http;

namespace OpenWide
{
    /// <summary>Shape of the JSON the server mod serves at /openwide/config.</summary>
    internal sealed class RemoteConfigDto
    {
        [JsonPropertyName("enabled")] public bool Enabled { get; set; } = true;
        [JsonPropertyName("allowKeycardDoors")] public bool AllowKeycardDoors { get; set; }
        [JsonPropertyName("blastAnyDoor")] public bool BlastAnyDoor { get; set; }
        [JsonPropertyName("ignoreBlacklists")] public bool IgnoreBlacklists { get; set; }
        [JsonPropertyName("openContainers")] public bool OpenContainers { get; set; }
        [JsonPropertyName("openSafes")] public bool OpenSafes { get; set; }
        [JsonPropertyName("useAnyAmmo")] public bool UseAnyAmmo { get; set; }
        [JsonPropertyName("disableMelee")] public bool DisableMelee { get; set; }
        [JsonPropertyName("hitsToOpen")] public int HitsToOpen { get; set; } = 1;
        [JsonPropertyName("hingeShotsOnly")] public bool HingeShotsOnly { get; set; }
        [JsonPropertyName("hitsPerHinge")] public int HitsPerHinge { get; set; } = 1;
        [JsonPropertyName("ammoTemplateIds")] public List<string> AmmoTemplateIds { get; set; } = new();
        [JsonPropertyName("meleeWeaponTemplateIds")] public List<string> MeleeWeaponTemplateIds { get; set; } = new();
        [JsonPropertyName("blacklistedKeyIds")] public List<string> BlacklistedKeyIds { get; set; } = new();
        [JsonPropertyName("blacklistedDoorIds")] public List<string> BlacklistedDoorIds { get; set; } = new();
    }

    /// <summary>Holds the server config as lookup sets. Refreshed when a raid starts.</summary>
    internal static class RemoteConfig
    {
        private static HashSet<string> _ammo = new();
        private static HashSet<string> _melee = new();
        private static HashSet<string> _keys = new();
        private static HashSet<string> _doors = new();
        private static bool _enabled;
        private static bool _allowKeycards;
        private static bool _blastAny;
        private static bool _ignoreBlacklists;
        private static bool _openContainers;
        private static bool _openSafes;
        private static bool _useAnyAmmo;
        private static bool _disableMelee;
        private static int _hitsToOpen = 1;
        private static bool _hingeShotsOnly;
        private static int _hitsPerHinge = 1;
        private static bool _loaded;
        private static bool _warned;

        internal static bool Enabled => _enabled;
        internal static bool AllowKeycards => _allowKeycards;
        internal static bool BlastAny => _blastAny;
        internal static bool IgnoreBlacklists => _ignoreBlacklists;
        internal static bool OpenContainers => _openContainers;
        internal static bool OpenSafes => _openSafes;
        internal static bool UseAnyAmmo => _useAnyAmmo;
        internal static bool DisableMelee => _disableMelee;
        internal static int HitsToOpen => _hitsToOpen;
        internal static bool HingeShotsOnly => _hingeShotsOnly;
        internal static int HitsPerHinge => _hitsPerHinge;

        internal static bool IsBreachAmmo(string ammoId) => _ammo.Contains(ammoId);
        internal static bool IsBreachMelee(string weaponId) => _melee.Contains(weaponId);
        internal static bool IsBlacklistedKey(string keyId) => _keys.Contains(keyId);
        internal static bool IsBlacklistedDoor(string doorId) => _doors.Contains(doorId);

        /// <summary>Loads the config the first time it is needed.</summary>
        internal static void EnsureLoaded()
        {
            if (!_loaded)
            {
                Refresh();
            }
        }

        internal static void Refresh()
        {
            try
            {
                var json = RequestHandler.GetJson("/openwide/config");
                var dto = JsonSerializer.Deserialize<RemoteConfigDto>(json);
                if (dto == null)
                {
                    throw new InvalidOperationException("empty config");
                }

                _enabled = dto.Enabled;
                _allowKeycards = dto.AllowKeycardDoors;
                _blastAny = dto.BlastAnyDoor;
                _ignoreBlacklists = dto.IgnoreBlacklists;
                _openContainers = dto.OpenContainers;
                _openSafes = dto.OpenSafes;
                _useAnyAmmo = dto.UseAnyAmmo;
                _disableMelee = dto.DisableMelee;
                _hitsToOpen = Math.Max(1, dto.HitsToOpen);
                _hingeShotsOnly = dto.HingeShotsOnly;
                _hitsPerHinge = Math.Max(1, dto.HitsPerHinge);
                _ammo = new HashSet<string>(dto.AmmoTemplateIds, StringComparer.OrdinalIgnoreCase);
                _melee = new HashSet<string>(dto.MeleeWeaponTemplateIds, StringComparer.OrdinalIgnoreCase);
                _keys = new HashSet<string>(dto.BlacklistedKeyIds, StringComparer.OrdinalIgnoreCase);
                _doors = new HashSet<string>(dto.BlacklistedDoorIds, StringComparer.OrdinalIgnoreCase);
                _loaded = true;
                _warned = false;
            }
            catch (Exception e)
            {
                // Without the server config the mod simply does nothing.
                _enabled = false;
                if (!_warned)
                {
                    Plugin.LogSource.LogWarning("[OpenWide] Could not load the config from the server (is the server mod installed?): " + e.Message);
                    _warned = true;
                }
            }
        }
    }
}
