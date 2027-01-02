using System;
using System.Collections.Generic;

namespace OpenWide
{
    /// <summary>
    /// The height of every hinge on each door model, from low to high, in metres from the door object's own origin along its upright axis.
    /// The origin sits on the hinge edge. Measured from the door and frame meshes of EFT 1.3.5; the game has no hinge objects.
    /// Models that aren't listed (no clear hinges) use the lower and upper half of the hinge edge instead.
    /// </summary>
    internal static class HingeTable
    {
        internal sealed class Entry
        {
            /// <summary>Which local axis of the door is upright: 1 = Y, 2 = Z.</summary>
            internal int UpAxis;
            internal float[] Heights;
        }

        private static Entry Y(params float[] heights) => new() { UpAxis = 1, Heights = heights };
        private static Entry Z(params float[] heights) => new() { UpAxis = 2, Heights = heights };

        /// <summary>Finds a door by its object name. Doors just named "door" are listed with their parent's name.</summary>
        internal static Entry Find(string doorName, string parentName)
        {
            var name = WithoutCopyNumber(doorName);
            if (name == "door")
            {
                name = WithoutCopyNumber(parentName) + "/door";
            }

            return Models.TryGetValue(name, out var entry) ? entry : null;
        }

        // "Some_Door (3)" is a copy of "Some_Door".
        private static string WithoutCopyNumber(string name)
        {
            var bracket = name.LastIndexOf(" (", StringComparison.Ordinal);
            return bracket > 0 && name.EndsWith(")", StringComparison.Ordinal) ? name.Substring(0, bracket) : name;
        }

        private static readonly Dictionary<string, Entry> Models = new(StringComparer.Ordinal)
        {
            ["Biotoilet_01_Open_door"] = Z(-0.85f, -0.34f, 0.22f, 0.72f),
            ["Bunker_Door_B_01_R_220-110_Door"] = Z(-0.73f, 0.67f),
            ["Bunker_Door_B_01_R_hideout_220-110_Door"] = Z(-0.73f, 0.67f),
            ["Bunker_Door_B_02_R_220-110_Door"] = Z(-0.73f, 0.67f),
            ["Collector_door_metal_round_Door"] = Z(-0.41f, 0.41f),
            ["door_hospital_old_210-100_door"] = Z(-0.61f, 0.63f),
            ["door_plastic"] = Z(-0.92f, 0.85f),
            ["door_wood02_new/door"] = Z(-0.72f, 0.71f),
            ["door_wood1_new/door"] = Z(-0.65f, 0.74f),
            ["door_yellow_small_R_door"] = Z(-0.85f, 0.45f, 0.87f),
            ["Enterance_Gate_01_Door"] = Z(-0.8f, 0.81f),
            ["Exterior_door_02_destroyed_rotate"] = Z(-0.65f, 0.65f),
            ["Exterior_door_02_door"] = Z(-0.65f, 0.65f),
            ["gate_R/door"] = Z(-0.77f, 0.79f),
            ["Icebreaker_interior_door_01_door"] = Z(-0.86f, 0.33f, 0.78f),
            ["Icebreaker_interior_door_02_door_1"] = Z(-0.86f, 0.33f, 0.78f),
            ["Inside_Door_Fence_01_R_Door_210-100"] = Z(-0.53f, 0.44f),
            ["Inside_Door_Fence_02_L_210-100_door"] = Z(-0.45f, 0.52f),
            ["Inside_Door_Glass_01_L_210-130_Door"] = Z(-0.45f, 0.52f),
            ["Inside_Door_Metal_01_R_210-110_Door"] = Z(-0.8f, 0.75f),
            ["Inside_Door_Metal_02_L_210-110_door"] = Z(-0.73f, 0.81f),
            ["Inside_Door_Metal_02_L_210_110_door"] = Z(-0.85f, 0.69f),
            ["Inside_Door_Metal_02_R_210-110_door"] = Z(-0.77f, 0.77f),
            ["Inside_Door_Metal_03_L_210-110_door"] = Z(-0.73f, 0.8f),
            ["Inside_Door_Metal_03_R_210-110_door"] = Z(-0.81f, 0.73f),
            ["Inside_Door_Metal_05_L_210-110_Door"] = Z(-0.74f, 0.7f),
            ["Inside_Door_Metal_06_270-220_Door_L"] = Z(-0.6f, 0.84f),
            ["Inside_Door_Metal_06_270-220_Door_R"] = Z(-0.67f, 0.77f),
            ["Inside_Door_Metal_07_L_200-100_Door"] = Z(-0.45f, 0.52f),
            ["Inside_Door_Metal_08_R_210-110_Door"] = Z(-0.66f, 0.63f),
            ["Inside_Door_Metal_08_R_210-110_Door_Grill"] = Z(-0.66f, 0.63f),
            ["Inside_Door_Metal_09_R_210-100_door_R"] = Z(-0.73f, -0.01f, 0.78f),
            ["Inside_Door_Metal_10_R_210-100_Door"] = Z(-0.66f, 0.54f),
            ["Inside_Door_Metal_11_210-180_door_L"] = Z(-0.75f, -0.02f, 0.77f),
            ["Inside_Door_Metal_11_210-180_door_R"] = Z(-0.75f, -0.02f, 0.77f),
            ["Inside_Door_Metal_12_R_210-110_door_R"] = Z(-0.81f, 0.55f, 0.78f),
            ["Inside_Door_Metal_13_210-220_door_L"] = Z(-0.81f, 0.55f, 0.78f),
            ["Inside_Door_Metal_13_210-220_door_R"] = Z(-0.81f, 0.55f, 0.78f),
            ["Inside_Door_Metal_15_L_220-140_door"] = Z(-0.85f, 0.45f, 0.87f),
            ["Inside_Door_Metal_15_R_220-140_door"] = Z(-0.85f, 0.45f, 0.87f),
            ["Inside_Door_Metal_16_220-210_door_L"] = Z(-0.85f, 0.45f, 0.87f),
            ["Inside_Door_Metal_16_220-210_door_R"] = Z(-0.89f, 0.41f, 0.84f),
            ["Inside_Door_Metal_Grille_02_L_Door"] = Z(-0.78f, 0.71f),
            ["Inside_Door_Metal_Grille_03_L_208-95_door_L"] = Z(-0.66f, 0.69f),
            ["Inside_Door_Metal_Grille_04_L_208-95_door_L"] = Z(-0.66f, 0.69f),
            ["Inside_Door_Metal_Grille_05_L_210-110_door_L"] = Z(-0.48f, 0.65f),
            ["Inside_Door_Metal_Grille_L/door"] = Z(-0.78f, 0.71f),
            ["Inside_Door_Metal_Grille_lock_01_L_Door"] = Z(-0.78f, 0.71f),
            ["Inside_Door_Plastic_01_L_210-110_door"] = Z(-0.91f, 0.88f),
            ["Inside_Door_Plastic_02_L_210-100_door"] = Z(-0.91f, 0.88f),
            ["Inside_Door_Plastic_04_L_210-110_door"] = Z(-0.91f, 0.88f),
            ["Inside_Door_Plastic_06_L_210-180_Door_L"] = Z(-0.91f, 0.88f),
            ["Inside_Door_Plastic_07_R_210-100_Door"] = Z(-0.92f, 0.85f),
            ["Inside_Door_Wood_01_L_210-180_door_01"] = Z(-0.59f, 0.84f),
            ["Inside_Door_Wood_02_R_210-110_Door"] = Z(-0.8f, 0.73f),
            ["Inside_Door_Wood_03_L_210-110_door"] = Z(-0.66f, 0.72f),
            ["Inside_Door_Wood_03_R_210-110_door"] = Z(-0.66f, 0.72f),
            ["Inside_Door_Wood_04_L_210-110_door"] = Z(-0.85f, 0.73f),
            ["Inside_Door_Wood_04_R_210-110_door"] = Z(-0.81f, 0.77f),
            ["Inside_Door_Wood_05_L_210-110_door"] = Z(-0.62f, 0.78f),
            ["Inside_Door_Wood_05_R_210-110_door"] = Z(-0.62f, 0.78f),
            ["Inside_Door_wood_07_R_210-100_door"] = Z(-0.67f, 0.57f),
            ["Inside_Door_Wood_10_2_L_210-110_Door"] = Z(-0.51f, 0.54f),
            ["Inside_Door_Wood_10_L_210-110_Door"] = Z(-0.51f, 0.54f),
            ["Inside_Door_Wood_10_R_210-110_Door"] = Z(-0.51f, 0.54f),
            ["Inside_Door_wood_17_R_210-100_door"] = Z(-0.8f, 0.73f),
            ["Inside_Door_Wood_18_210-180_Door_L"] = Z(-0.82f, 0.78f),
            ["Inside_Door_Wood_18_210-180_Door_R"] = Z(-0.82f, 0.78f),
            ["Inside_Door_Wood_19_L_210-100_Door"] = Z(-0.79f, 0.75f),
            ["Inside_Door_Wood_19_R_210-100_Door"] = Z(-0.79f, 0.75f),
            ["Inside_Door_Wood_20_L_210-100_Door"] = Z(-0.84f, 0.82f),
            ["Inside_Door_Wood_20_L_210-110_Door"] = Z(-0.83f, 0.81f),
            ["Inside_Door_Wood_20_R_210-110_Door"] = Z(-0.83f, 0.81f),
            ["Inside_Door_Wood_21_L_210-110_Door"] = Z(-0.78f, -0.06f, 0.61f),
            ["Inside_Door_Wood_22_R_210-100_Door"] = Z(-0.8f, 0.73f),
            ["Inside_Door_Wood_23_L_210-180_door_L"] = Z(-0.82f, 0.29f, 0.84f),
            ["Inside_Door_Wood_23_L_260-180_door_L"] = Z(-0.82f, 0.29f, 0.84f),
            ["Inside_Door_Wood_24_R_210-110_Door"] = Z(-0.67f, 0.74f),
            ["Inside_Door_Wood_25_L_210-110_door"] = Z(-0.73f, 0.8f),
            ["Inside_Door_Wood_26_R_210-110_door"] = Z(-0.72f, 0.71f),
            ["Inside_Door_Wood_8_R/door"] = Z(-0.72f, 0.71f),
            ["Mall_BilboardTower_R_Door"] = Z(-0.76f, 0.7f),
            ["Metal_gates_04_rusted_door"] = Z(-0.77f, 0.79f),
            ["Outside_door_fence_01_Door_R_240-110"] = Z(-0.64f, 0.45f),
            ["Outside_Door_Fence_02_R_210-110_Door"] = Z(-0.72f, 0.72f),
            ["Outside_Door_Fence_03_L_Door"] = Z(-0.74f, 0.72f),
            ["Outside_Door_Metal_02_R_210-110_door"] = Z(-0.78f, 0.71f),
            ["Outside_Door_Metal_03_R_210-140_door_02"] = Z(-0.79f, 0.68f),
            ["Outside_Door_Metal_04_R_210-110_Door"] = Z(-0.78f, 0.36f, 0.71f),
            ["Outside_Door_Metal_07_R_170-90_Door"] = Z(-0.62f, 0.65f),
            ["Outside_Door_Metal_08_L_210-140_door"] = Z(-0.71f, 0.68f),
            ["Outside_Door_Metal_09_L_210-180_Door_L"] = Z(-0.7f, 0.7f),
            ["Outside_Door_Metal_09_R_210-180_Door_R"] = Z(-0.7f, 0.7f),
            ["Outside_Door_Metal_11_R_210-310_door"] = Z(-1.1f, 0f),
            ["Outside_Door_metal_13_R_210-140_Door"] = Z(-1.09f, -0.42f, 0.55f),
            ["Outside_Door_Metal_14_R_290-110_Door"] = Z(-0.83f, 0.45f),
            ["Outside_Door_Metal_15_R_210-150_door_R"] = Z(-0.86f, 0.8f),
            ["Outside_Door_Metal_16_L_210-110_door"] = Z(-0.45f, 0.68f),
            ["Outside_Door_Metal_17_L_210-100_Door"] = Z(-0.46f, 0.79f),
            ["Outside_Door_Metal_17_R_210-100_Door"] = Z(-0.46f, 0.79f),
            ["Outside_Door_Metal_17_R_210-140_Door_R"] = Z(-0.46f, 0.79f),
            ["Outside_Door_Metal_18_R_210-100_door_R"] = Z(-0.86f, 0.8f),
            ["Outside_Door_Metal_19_R_225-112_door_R"] = Z(-0.66f, 0.69f),
            ["Outside_Door_Metal_20_R_210-100_door"] = Z(-1f, -0.06f, 0.47f),
            ["Outside_Door_Metal_21_R_210-140_door_R"] = Z(-0.67f, 0.62f),
            ["Outside_Door_Metal_22_R_220-220_door"] = Z(-0.68f, 0.68f),
            ["Outside_Door_Metal_24_L_210-110_door"] = Y(-0.86f, 0.76f),
            ["Outside_Door_Metal_25_L_210-110_leaf"] = Z(-0.82f, 0.45f),
            ["Outside_Door_Metal_3_R/door"] = Z(-0.46f, 0.79f),
            ["Outside_Door_Metal_door"] = Z(-0.66f, 0.69f),
            ["Outside_Door_Plastic_03_210-180_L"] = Y(-0.81f, 0.92f),
            ["Outside_Door_Plastic_03_210-180_R"] = Y(-0.81f, 0.92f),
            ["Outside_Door_Plastic_04_L_210-110_door"] = Z(-0.7f, 0.91f),
            ["Outside_Door_Wood_04_L_210-110_door"] = Z(-0.88f, 0.78f),
            ["Outside_Door_Wood_05_210-180_door_L"] = Z(-0.71f, 0.97f),
            ["Outside_Door_Wood_05_210-180_door_R"] = Z(-0.71f, 0.97f),
            ["Outside_Door_Wood_07_L_210-100_door"] = Z(-0.36f, 0.68f),
            ["Outside_Door_Wood_08_L_210-100_door"] = Z(-0.66f, 0.76f),
            ["Outside_Door_Wood_10_R_252-105_Door"] = Z(-1.06f, 1.06f),
            ["Outside_Door_Wood_11_L_170-110_door"] = Z(-0.69f, 0.3f),
            ["Outside_Door_Wood_12_L_190-93_door"] = Z(-0.7f, 0.32f),
            ["Outside_Door_Wood_14_R_150-100_door"] = Z(-0.75f, 0.52f),
            ["Outside_Door_Wood_15_R_230-110_Door"] = Z(0.17f, 0.86f, 1.98f),
            ["Reserve_Tower_Door"] = Z(-0.76f, -0.07f, 0.84f),
            ["safe_01_boor"] = Z(-0.29f, 0.21f),
            ["Stall_01_Door"] = Z(-0.8f, 0.8f),
            ["Stall_01_shutters_Door"] = Z(-0.8f, 0.8f),
            ["Village_Garage_04_Door_R"] = Z(-0.99f, 0.88f),
        };
    }
}
