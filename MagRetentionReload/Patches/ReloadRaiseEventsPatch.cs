using EFT;
using EFT.InventoryLogic;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using System.Reflection;
using Tosox.MagRetentionReload.Retention;

namespace Tosox.MagRetentionReload.Patches
{
    internal class ReloadRaiseEventsPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(
                typeof(Player.FirearmController.ReloadExternalMagResult),
                nameof(Player.FirearmController.ReloadExternalMagResult.RaiseEvents)
            );
        }

        [PatchPostfix]
        public static void PatchPostfix(Player.FirearmController.ReloadExternalMagResult __instance, ItemController controller, CommandStatus status)
        {
            if (!RetainedMagazines.Operations.TryGetValue(__instance, out var operations))
                return;

            foreach (var op in operations)
                op.RaiseEvents(controller, status);
            if (status == CommandStatus.Succeed || status == CommandStatus.Failed)
                RetainedMagazines.Operations.Remove(__instance);
        }
    }
}
