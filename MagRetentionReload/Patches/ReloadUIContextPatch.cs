using Comfort.Common;
using EFT;
using EFT.Communications;
using EFT.InventoryLogic;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using System;
using System.Reflection;
using Tosox.MagRetentionReload.Compatibility;
using Tosox.MagRetentionReload.Retention;

namespace Tosox.MagRetentionReload.Patches
{
    internal class ReloadUIContextPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(
                typeof(ItemUiContext),
                nameof(ItemUiContext.ReloadWeapon)
            );
        }

        // Low, so it runs after UI Fixes has set up its own reload
        [PatchPrefix]
        [HarmonyPriority(Priority.Low)]
        public static bool Prefix(
            ItemUiContext __instance,
            Weapon weapon,
            Il2CppSystem.Collections.Generic.IEnumerable<CompoundItem> collections)
        {
            UiFixes.StopContextMenuReload();

            if (weapon.IsUnderBarrelDeviceActive || __instance.TryExamineMalfunction(weapon))
                return true;

            // Only the local player reloads here, and out of raid there is only the profile
            var profile = __instance._profile ?? GamePlayerOwner.MyPlayer?.Profile;
            if (!RetentionRules.IsAllowed(profile, weapon))
                return true;

            var itemController = __instance._itemController;
            var currentMagazine = weapon.GetCurrentMagazine();
            if (currentMagazine == null || !itemController.Examined(currentMagazine))
                return true;

            var magazineSlot = weapon.GetMagazineSlot();
            var foundMagazine = __instance.FindSuitableMagazine(magazineSlot, collections);
            if (foundMagazine == null || foundMagazine.PinLockState == EItemPinLockState.Locked)
                return true;

            // A held weapon goes through the reload pipeline, like pressing the reload key
            var handsController = GamePlayerOwner.MyPlayer?.HandsController as IFirearmHandsController;
            if (handsController != null && handsController.Item == weapon)
            {
                handsController.ReloadMag(foundMagazine, null, null);
                return false;
            }

            var retainedAddress = foundMagazine.CurrentAddress;
            if (retainedAddress == null)
                return true;

            var swap = ItemManipulator.Swap(
                currentMagazine, retainedAddress, foundMagazine, magazineSlot.CreateItemAddress(), itemController, true);
            if (swap.Failed)
                return true;

            itemController.TryRunNetworkTransaction(swap, new Action<IResult>(result =>
            {
                if (result.Failed)
                    NotificationManager.DisplayWarningNotification(result.Error, ENotificationDurationType.Default);
            }));

            return false;
        }
    }
}
