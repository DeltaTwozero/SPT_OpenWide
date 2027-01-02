using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;

namespace OpenWide
{
    // Same GUID as the server mod, so the Forge treats them as one mod.
    [BepInPlugin("com.vrdoktor.openwide", "VRDoktor-OpenWide", "1.2.0")]
    [BepInDependency("com.sptushonka.core")]
    public class Plugin : BasePlugin
    {
        internal static ManualLogSource LogSource;
        internal static ConfigEntry<bool> LogDoorHits;

        public override void Load()
        {
            LogSource = Log;

            // Which ammo/weapons/keys count is configured on the server (SIC), not here.
            LogDoorHits = Config.Bind("Advanced", "Log Door Hits", false,
                new ConfigDescription(
                    "Debug tool. Prints the ammo, weapon, door and key IDs of every door you hit to the BepInEx log, for building the lists in SIC. Off by default.",
                    null,
                    new ConfigurationManagerAttributes { IsAdvanced = true }));

            new GameStartedPatch().Enable();
            new DoorHitPatch().Enable();
        }
    }

    /// <summary>Tag read by BepInEx.ConfigurationManager (matched by field name).</summary>
    internal sealed class ConfigurationManagerAttributes
    {
        public bool? IsAdvanced;
    }
}
