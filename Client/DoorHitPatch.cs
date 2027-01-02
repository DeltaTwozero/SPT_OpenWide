using System;
using System.Reflection;
using Comfort.Common;
using EFT;
using EFT.Ballistics;
using EFT.Interactive;
using EFT.InventoryLogic;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace OpenWide
{
    /// <summary>
    /// Opens key-locked doors when hit (once, or as often as "Hits to open" says) and the ammo (or melee weapon) is on the server's list.
    /// Door detection and the open sequence are adapted from dvize's BackdoorBandit (MIT).
    /// </summary>
    internal class DoorHitPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return typeof(BallisticCollider).GetMethod(nameof(BallisticCollider.ApplyHit));
        }

        [PatchPostfix]
        public static void PatchPostfix(DamageInfo damageInfo, ShotId shotID)
        {
            try
            {
                if (damageInfo.Player == null || !damageInfo.Player.iPlayer.IsYourPlayer)
                {
                    return;
                }

                var collider = damageInfo.HittedBallisticCollider;
                if (collider == null)
                {
                    return;
                }

                var door = collider.GetComponentInParent<Door>();
                var isMelee = damageInfo.DamageType == EDamageType.Melee;
                var isFrameHit = false;

                var weapon = damageInfo.Weapon;
                var weaponId = weapon != null ? weapon.TemplateId.ToString() : string.Empty;
                // SourceId can be null (melee, some shotgun/other damage sources).
                var ammoId = damageInfo.SourceId?.ToString() ?? string.Empty;

                if (door == null)
                {
                    // Car trunks and safes are both "Trunk" objects (not doors).
                    var other = collider.GetComponentInParent<WorldInteractiveObject>();
                    if (other != null)
                    {
                        HandleContainer(other, damageInfo, ammoId, weaponId, collider.name);
                        return;
                    }

                    // Most hinges belong to the door frame, which isn't part of the door object.
                    if (isMelee || !(Plugin.LogDoorHits.Value || (RemoteConfig.Enabled && RemoteConfig.HingeShotsOnly)))
                    {
                        return;
                    }

                    door = FindDoorNear(damageInfo.HitPoint);
                    if (door == null)
                    {
                        return;
                    }

                    isFrameHit = true;
                }

                if (Plugin.LogDoorHits.Value)
                {
                    var hinge = CheckHinge(door, damageInfo.HitPoint);
                    var local = door.transform.InverseTransformPoint(damageInfo.HitPoint);
                    Plugin.LogSource.LogWarning(
                        $"[OpenWide] hinge check | hinge={hinge.Hinge + 1} of {hinge.HingeCount} side={hinge.Side:F2} height={hinge.Height:F2} fromHinge={hinge.FromHinge:F2} " +
                        $"known={hinge.Known} frame={isFrameHit} model={door.name} parent={ParentName(door)} part={collider.name} " +
                        $"local=({local.x:F2} {local.y:F2} {local.z:F2}) cartridge={shotID?._ammoId} fireIndex={damageInfo.FireIndex} time={Time.time:F3}");
                    Plugin.LogSource.LogWarning(
                        $"[OpenWide] door hit | damageType={damageInfo.DamageType} ammoId={ammoId} weaponId={weaponId} " +
                        $"doorId={door.Id} keyId={door.KeyId} key={DescribeKey(door.KeyId)} state={door.DoorState} material={collider.TypeOfMaterial}");
                }

                RemoteConfig.EnsureLoaded();
                if (!RemoteConfig.Enabled || (isFrameHit && !RemoteConfig.HingeShotsOnly))
                {
                    return;
                }

                var hasKey = !string.IsNullOrEmpty(door.KeyId);
                var blastAny = RemoteConfig.BlastAny;

                // Normally only doors that are still locked and have a key. "Blast open any door" also allows
                // doors that are only shut or locked without a key. Open or moving doors are always left alone.
                if (door.DoorState != EDoorState.Locked && !(blastAny && door.DoorState == EDoorState.Shut))
                {
                    return;
                }

                if (!blastAny && !hasKey)
                {
                    return;
                }

                if (!CanBreach(damageInfo.DamageType, ammoId, weaponId))
                {
                    return;
                }

                // Blacklists (keys, keycards and doors) can be switched off in SIC without deleting them.
                if (!RemoteConfig.IgnoreBlacklists
                    && ((hasKey && RemoteConfig.IsBlacklistedKey(door.KeyId)) || RemoteConfig.IsBlacklistedDoor(door.Id)))
                {
                    return;
                }

                // Keycard doors (Labs, etc.) stay closed unless SIC allows them or "blast any door" is on.
                // If the key can't be identified, leave the door alone.
                if (hasKey && !RemoteConfig.AllowKeycards && !IsPlainKey(door.KeyId))
                {
                    return;
                }

                if (!CountHit(door, damageInfo, CartridgeOf(shotID, ammoId), isMelee, isFrameHit))
                {
                    return;
                }

                Open(door, damageInfo.Player.AIData.Player);
            }
            catch (Exception e)
            {
                Plugin.LogSource.LogError("[OpenWide] hit patch failed: " + e);
            }
        }

        // The ID of the cartridge that was fired, which every pellet of a shell shares. Empty if there is none,
        // or if it's only the ammo type, because that can't tell two shots apart.
        private static string CartridgeOf(ShotId shotId, string ammoId)
        {
            var cartridge = shotId?._ammoId ?? string.Empty;
            return cartridge == ammoId ? string.Empty : cartridge;
        }

        // Adds this hit to the door and returns true when it has taken enough to open.
        private static bool CountHit(Door door, DamageInfo damageInfo, string cartridge, bool isMelee, bool isFrameHit)
        {
            var hingeMode = RemoteConfig.HingeShotsOnly;
            var needed = hingeMode ? RemoteConfig.HitsPerHinge : RemoteConfig.HitsToOpen;
            var hingeCount = 0;
            bool open;
            string progress;

            // Melee works anywhere on the door, and sliding doors have no hinges.
            if (hingeMode && !isMelee && (isFrameHit || door.TryCast<SlidingDoor>() == null))
            {
                // Every hinge needs its own hits, in any order.
                var check = CheckHinge(door, damageInfo.HitPoint);
                if (check.Hinge < 0)
                {
                    return false;
                }

                hingeCount = check.HingeCount;
                HitCounter.Add(door.Id, check.Hinge, cartridge, false, Time.time);
                open = true;
                progress = $"hit hinge {check.Hinge + 1} of {hingeCount}, hits from the bottom up:";
                for (var hinge = 0; hinge < hingeCount; hinge++)
                {
                    var hits = HitCounter.Count(door.Id, hinge);
                    open &= hits >= needed;
                    progress += $" {hits}/{needed}";
                }
            }
            else
            {
                var hits = needed > 1 ? HitCounter.Add(door.Id, HitCounter.WholeDoor, cartridge, isMelee, Time.time) : 1;
                open = hits >= needed;
                progress = $"hit {hits} of {needed}";
            }

            if (Plugin.LogDoorHits.Value)
            {
                Plugin.LogSource.LogWarning($"[OpenWide] progress | {progress} open={open} doorId={door.Id}");
            }

            if (open)
            {
                HitCounter.Forget(door.Id, hingeCount);
            }

            return open;
        }

        private static string ParentName(Door door)
        {
            var parent = door.transform.parent;
            return parent != null ? parent.name : string.Empty;
        }

        private static HingeCheck CheckHinge(Door door, Vector3 hitPoint)
        {
            var local = door.transform.InverseTransformPoint(hitPoint);
            var up = door.transform.InverseTransformDirection(Vector3.up);
            var upAxis = Mathf.Abs(up.z) > 0.7f ? 2 : Mathf.Abs(up.y) > 0.7f ? 1 : 0;
            return new HingeCheck(HingeTable.Find(door.name, ParentName(door)), upAxis, local.x, local.y, local.z);
        }

        // The door whose hinge edge is closest to a hit on something next to it, such as the door frame.
        private static Door FindDoorNear(Vector3 hitPoint)
        {
            Door nearest = null;
            var nearestSide = float.MaxValue;
            foreach (var near in Physics.OverlapSphere(hitPoint, 0.35f))
            {
                var door = near.GetComponentInParent<Door>();
                if (door == null)
                {
                    continue;
                }

                var side = CheckHinge(door, hitPoint).Side;
                if (side < nearestSide)
                {
                    nearest = door;
                    nearestSide = side;
                }
            }

            return nearest;
        }

        // Locked containers (car trunks, safes, ...). Safes and other containers have separate switches.
        private static void HandleContainer(WorldInteractiveObject container, DamageInfo damageInfo, string ammoId, string weaponId, string colliderName)
        {
            var name = PathOf(container.transform);
            var isSafe = name.IndexOf("safe", StringComparison.OrdinalIgnoreCase) >= 0;

            if (Plugin.LogDoorHits.Value)
            {
                Plugin.LogSource.LogWarning(
                    $"[OpenWide] container hit | type={container.GetType().Name} damageType={damageInfo.DamageType} ammoId={ammoId} weaponId={weaponId} " +
                    $"containerId={container.Id} keyId={container.KeyId} key={DescribeKey(container.KeyId)} state={container.DoorState} " +
                    $"object={name} collider={colliderName} safe={isSafe}");
            }

            RemoteConfig.EnsureLoaded();
            if (!RemoteConfig.Enabled)
            {
                return;
            }

            // "Open containers" and "Open safes" blast open any trunk or safe, locked or just shut.
            if (container.DoorState != EDoorState.Locked && container.DoorState != EDoorState.Shut)
            {
                return;
            }

            if (isSafe ? !RemoteConfig.OpenSafes : !RemoteConfig.OpenContainers)
            {
                return;
            }

            if (!CanBreach(damageInfo.DamageType, ammoId, weaponId))
            {
                return;
            }

            var hasKey = !string.IsNullOrEmpty(container.KeyId);
            if (!RemoteConfig.IgnoreBlacklists
                && ((hasKey && RemoteConfig.IsBlacklistedKey(container.KeyId)) || RemoteConfig.IsBlacklistedDoor(container.Id)))
            {
                return;
            }

            // Containers that need a keycard follow the keycard switch, same as doors.
            if (hasKey && !RemoteConfig.AllowKeycards && !IsPlainKey(container.KeyId))
            {
                return;
            }

            var player = damageInfo.Player.AIData.Player;
            container.DoorState = EDoorState.Shut;
            var usesAnimation = container.interactWithoutAnimation;
            container.interactWithoutAnimation = true;
            player.CurrentManagedState.ExecuteDoorInteraction(container, new InteractionResult(EInteractionType.Open), null, player);
            container.interactWithoutAnimation = usesAnimation;
        }

        // "Use any ammo" accepts every bullet and melee hit. Grenade fragments and explosions are not ammo, so they don't count.
        // "Disable melee weapons" rejects every melee hit, even when "Use any ammo" is on.
        private static bool CanBreach(EDamageType damageType, string ammoId, string weaponId)
        {
            if (RemoteConfig.DisableMelee && damageType == EDamageType.Melee)
            {
                return false;
            }

            if (RemoteConfig.UseAnyAmmo && (damageType == EDamageType.Bullet || damageType == EDamageType.Melee))
            {
                return true;
            }

            return damageType == EDamageType.Melee
                ? weaponId.Length > 0 && RemoteConfig.IsBreachMelee(weaponId)
                : RemoteConfig.IsBreachAmmo(ammoId);
        }

        private static string PathOf(UnityEngine.Transform t)
        {
            var path = t.name;
            for (var i = 0; i < 4 && t.parent != null; i++)
            {
                t = t.parent;
                path = t.name + "/" + path;
            }

            return path;
        }

        private static bool IsPlainKey(string keyId)
        {
            try
            {
                var template = Singleton<ItemFactory>.Instance.ItemTemplates[keyId];
                return template != null && template.GetType().Name == "KeyTemplate";
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static string DescribeKey(string keyId)
        {
            if (string.IsNullOrEmpty(keyId))
            {
                return "none";
            }

            try
            {
                var template = Singleton<ItemFactory>.Instance.ItemTemplates[keyId];
                return template == null ? "unknown" : $"{template.Name} ({template.GetType().Name})";
            }
            catch (Exception)
            {
                return "lookup failed";
            }
        }

        // Adapted from BackdoorBandit's OpenDoorIfNotAlreadyOpen (Door case), without the Fika sync.
        private static void Open(Door door, Player player)
        {
            // "Shut" is unlocked-but-closed; then run the normal interaction without the open animation.
            door.DoorState = EDoorState.Shut;
            bool usesAnimation = door.interactWithoutAnimation;

            door.interactWithoutAnimation = true;
            player.CurrentManagedState.ExecuteDoorInteraction(door, new InteractionResult(EInteractionType.Breach), null, player);
            door.interactWithoutAnimation = usesAnimation;
        }
    }
}
