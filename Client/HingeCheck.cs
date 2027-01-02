using System;

namespace OpenWide
{
    /// <summary>Works out which of a door's hinges was hit, if any. Uses the hit position in the door's local space.</summary>
    internal readonly struct HingeCheck
    {
        // How far from a hinge a shot may land and still count, in metres.
        internal const float MaxSide = 0.18f;
        internal const float MaxHeight = 0.18f;

        /// <summary>True when the hinge heights of this door model are known.</summary>
        internal readonly bool Known;
        /// <summary>Distance from the hinge edge.</summary>
        internal readonly float Side;
        /// <summary>Height of the hit along the door, from the door's origin.</summary>
        internal readonly float Height;
        /// <summary>Vertical distance to the nearest hinge. 0 if the heights aren't known.</summary>
        internal readonly float FromHinge;
        /// <summary>How many hinges the door has. Without known heights, the two halves of the hinge edge count as hinges.</summary>
        internal readonly int HingeCount;
        /// <summary>The hinge that was hit, counted from the bottom starting at 0, or -1 if none was.</summary>
        internal readonly int Hinge;

        /// <param name="entry">The door's hinge heights, or null if they aren't known.</param>
        /// <param name="fallbackUpAxis">Upright local axis to use without an entry: 0 = X, 1 = Y, 2 = Z.</param>
        internal HingeCheck(HingeTable.Entry entry, int fallbackUpAxis, float x, float y, float z)
        {
            var axis = entry?.UpAxis ?? fallbackUpAxis;
            Height = axis == 0 ? x : axis == 1 ? y : z;
            var a = axis == 0 ? y : x;
            var b = axis == 2 ? y : z;
            Side = MathF.Sqrt(a * a + b * b);
            Known = entry != null;

            int nearest;
            if (entry == null)
            {
                HingeCount = 2;
                FromHinge = 0f;
                nearest = Height < 0f ? 0 : 1;
            }
            else
            {
                HingeCount = entry.Heights.Length;
                nearest = 0;
                for (var i = 1; i < entry.Heights.Length; i++)
                {
                    if (MathF.Abs(Height - entry.Heights[i]) < MathF.Abs(Height - entry.Heights[nearest]))
                    {
                        nearest = i;
                    }
                }

                FromHinge = MathF.Abs(Height - entry.Heights[nearest]);
            }

            Hinge = Side <= MaxSide && FromHinge <= MaxHeight ? nearest : -1;
        }
    }
}
