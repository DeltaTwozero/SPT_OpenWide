using System.Text.Json.Serialization;

namespace OpenWide.Server.Models;

/// <summary>
/// Everything the client needs. Served as JSON from /openwide/config.
/// All lists hold item template ids (24 character hex).
/// </summary>
public sealed class OpenWideConfig
{
    [JsonPropertyName("enabled")]
    public bool Enabled { get; set; } = true;

    /// <summary>Keycard doors open the same way as key-locked doors (blacklisted keys still stay locked).</summary>
    [JsonPropertyName("allowKeycardDoors")]
    public bool AllowKeycardDoors { get; set; } = false;

    /// <summary>Any door can be opened, including doors with no key. Overrides <see cref="AllowKeycardDoors"/>.</summary>
    [JsonPropertyName("blastAnyDoor")]
    public bool BlastAnyDoor { get; set; } = false;

    /// <summary>Ignore the key/keycard and door blacklists without deleting them.</summary>
    [JsonPropertyName("ignoreBlacklists")]
    public bool IgnoreBlacklists { get; set; } = false;

    /// <summary>Locked containers such as car trunks can be opened by shooting or hitting them.</summary>
    [JsonPropertyName("openContainers")]
    public bool OpenContainers { get; set; } = false;

    /// <summary>Locked safes can be opened by shooting or hitting them.</summary>
    [JsonPropertyName("openSafes")]
    public bool OpenSafes { get; set; } = false;

    /// <summary>Any ammo and any melee weapon works. The ammo and melee lists are ignored but kept.</summary>
    [JsonPropertyName("useAnyAmmo")]
    public bool UseAnyAmmo { get; set; } = false;

    /// <summary>Melee weapons never open anything, even with <see cref="UseAnyAmmo"/> on. The melee list is kept.</summary>
    [JsonPropertyName("disableMelee")]
    public bool DisableMelee { get; set; } = false;

    /// <summary>How many hits a door takes before it opens. Not used with <see cref="HingeShotsOnly"/>. Trunks and safes always take one.</summary>
    [JsonPropertyName("hitsToOpen")]
    public int HitsToOpen { get; set; } = 1;

    /// <summary>Bullets have to hit every hinge of the door. Melee and sliding doors aren't affected.</summary>
    [JsonPropertyName("hingeShotsOnly")]
    public bool HingeShotsOnly { get; set; } = false;

    /// <summary>How many hits each hinge takes with <see cref="HingeShotsOnly"/>. Melee and sliding doors take this many in total.</summary>
    [JsonPropertyName("hitsPerHinge")]
    public int HitsPerHinge { get; set; } = 1;

    /// <summary>Ammo that opens a key-locked door when it hits one.</summary>
    [JsonPropertyName("ammoTemplateIds")]
    public List<string> AmmoTemplateIds { get; set; } = [];

    /// <summary>Melee weapons that open a key-locked door with one hit.</summary>
    [JsonPropertyName("meleeWeaponTemplateIds")]
    public List<string> MeleeWeaponTemplateIds { get; set; } = [];

    /// <summary>Doors using one of these keys are never opened. Keycard doors are always skipped by the client.</summary>
    [JsonPropertyName("blacklistedKeyIds")]
    public List<string> BlacklistedKeyIds { get; set; } = [];

    /// <summary>Optional extra blacklist by door id (as printed in the client log).</summary>
    [JsonPropertyName("blacklistedDoorIds")]
    public List<string> BlacklistedDoorIds { get; set; } = [];
}
