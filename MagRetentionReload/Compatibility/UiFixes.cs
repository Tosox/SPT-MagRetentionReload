using BepInEx;
using SPTushonka.Reflection.Patching;
using System.Reflection;
using Tosox.MagRetentionReload.Configuration;

namespace Tosox.MagRetentionReload.Compatibility
{
    // Also blocks reloads this mod declines, or UI Fixes would retain below the required mastering
    internal static class UiFixes
    {
        // Their reload key handler
        private static MethodBase _swapIfNoSpacePrefix;

        // Set during their context menu reload, which only acts while it is
        private static FieldInfo _isReloading;

        internal static void Init(PluginInfo pluginInfo)
        {
            if (pluginInfo?.Instance == null)
                return;

            var assembly = pluginInfo.Instance.GetType().Assembly;
            var patches = assembly.GetType("UIFixes.ReloadInPlacePatches", false);

            _swapIfNoSpacePrefix = patches?.GetNestedType("SwapIfNoSpacePatch")?.GetMethod("Prefix");
            _isReloading = patches?.GetField("IsReloading", BindingFlags.NonPublic | BindingFlags.Static);

            // Both or none, otherwise neither mod handles the reload end to end
            if (_swapIfNoSpacePrefix == null || _isReloading == null)
            {
                _isReloading = null;
                Plugin.Log.LogWarning("UI Fixes is installed but its in-place reload could not be found!");
                return;
            }

            new SwapIfNoSpacePrefixPatch().Enable();
        }

        // Their prefix is small enough to get inlined, so it can't be patched
        internal static void StopContextMenuReload()
        {
            if (Settings.Enabled.Value)
                _isReloading?.SetValue(null, false);
        }

        // Answer in their place, since no answer reads as a no and swallows the reload
        internal class SwapIfNoSpacePrefixPatch : ModulePatch
        {
            protected override MethodBase GetTargetMethod()
            {
                return _swapIfNoSpacePrefix;
            }

            [PatchPrefix]
            public static bool Prefix(ref bool __result)
            {
                if (!Settings.Enabled.Value)
                    return true;

                __result = true;
                return false;
            }
        }
    }
}
