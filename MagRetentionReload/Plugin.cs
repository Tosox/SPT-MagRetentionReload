using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using SPTushonka.Reflection.Commands;
using Tosox.MagRetentionReload.Commands;
using Tosox.MagRetentionReload.Compatibility;
using Tosox.MagRetentionReload.Configuration;
using Tosox.MagRetentionReload.Fika;
using Tosox.MagRetentionReload.Patches;

namespace Tosox.MagRetentionReload
{
    [BepInPlugin(ModInfo.ModGuid, ModInfo.Name, ModInfo.Version)]
    [BepInDependency("com.fika.core", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency("com.tyfon.uifixes", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency("com.sptushonka.core", "~5.0.0")]
    public class Plugin : BasePlugin
    {
        internal static new ManualLogSource Log { get; private set; }

        public override void Load()
        {
            Log = base.Log;
            Settings.Init(Config);

            ConsoleCommandRegistry.RegisterCommandGroup<DebugCommands>();

            new ReloadRunPatch().Enable();
            new ReloadDropModPatch().Enable();
            new ReloadRaiseEventsPatch().Enable();
            new ReloadRollbackPatch().Enable();
            new ReloadUIContextPatch().Enable();
            new GameWorldDisposePatch().Enable();

            var plugins = IL2CPPChainloader.Instance.Plugins;
            if (plugins.ContainsKey("com.fika.core"))
                FikaSync.Init();

            if (plugins.TryGetValue("com.tyfon.uifixes", out var uiFixes))
                UiFixes.Init(uiFixes);

            Log.LogInfo("Plugin loaded successfully");
        }
    }
}
