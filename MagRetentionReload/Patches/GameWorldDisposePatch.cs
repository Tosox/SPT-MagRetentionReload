using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using System.Reflection;
using Tosox.MagRetentionReload.Retention;

namespace Tosox.MagRetentionReload.Patches
{
    // Reloads cut short, by dying for example, never finish or roll back
    internal class GameWorldDisposePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(GameWorld), nameof(GameWorld.Dispose));
        }

        [PatchPostfix]
        public static void Postfix()
        {
            RetainedMagazines.Operations.Clear();
        }
    }
}
