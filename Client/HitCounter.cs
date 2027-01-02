using System.Collections.Generic;

namespace OpenWide
{
    /// <summary>Counts the hits each door, or each hinge of a door, has taken this raid.</summary>
    internal static class HitCounter
    {
        // One shot can hit a door several times (buckshot pellets, the frame and then the door), and so can one swing.
        private const float SameCartridgeSeconds = 2f;
        private const float SameShotSeconds = 0.03f;
        private const float SameSwingSeconds = 0.3f;

        private sealed class Progress
        {
            internal int Hits;
            internal string Cartridge;
            internal float Time;
        }

        /// <summary>Used instead of a hinge number when the hit counts for the door as a whole.</summary>
        internal const int WholeDoor = -1;

        private static readonly Dictionary<(string Door, int Hinge), Progress> Doors = new();

        internal static void Reset() => Doors.Clear();

        /// <summary>Adds a hit and returns how many that hinge, or the whole door, has taken. Hits from the same shot or swing count once.</summary>
        /// <param name="cartridge">ID of the fired cartridge, or empty if it isn't known.</param>
        internal static int Add(string doorId, int hinge, string cartridge, bool melee, float now)
        {
            if (!Doors.TryGetValue((doorId, hinge), out var door))
            {
                Doors[(doorId, hinge)] = new Progress { Hits = 1, Cartridge = cartridge, Time = now };
                return 1;
            }

            var elapsed = now - door.Time;
            var sameShot = melee
                ? elapsed < SameSwingSeconds
                : elapsed < SameShotSeconds || (cartridge.Length > 0 && cartridge == door.Cartridge && elapsed < SameCartridgeSeconds);
            if (!sameShot)
            {
                door.Hits++;
                door.Cartridge = cartridge;
                door.Time = now;
            }

            return door.Hits;
        }

        internal static int Count(string doorId, int hinge) => Doors.TryGetValue((doorId, hinge), out var door) ? door.Hits : 0;

        internal static void Forget(string doorId, int hingeCount)
        {
            for (var hinge = WholeDoor; hinge < hingeCount; hinge++)
            {
                Doors.Remove((doorId, hinge));
            }
        }
    }
}
