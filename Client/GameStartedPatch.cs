using System.Reflection;
using EFT;
using SPTushonka.Reflection.Patching;

namespace OpenWide
{
    /// <summary>Re-reads the server config at the start of every raid, so SIC changes apply without a restart.</summary>
    internal class GameStartedPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return typeof(GameWorld).GetMethod("OnGameStarted", BindingFlags.Public | BindingFlags.Instance);
        }

        [PatchPostfix]
        public static void PatchPostfix()
        {
            RemoteConfig.Refresh();
            HitCounter.Reset();
        }
    }
}
