using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;

using HarmonyLib;

namespace AutoSkipChestAnimations;

[BepInPlugin(Constants.GUID, Constants.MODNAME, Constants.VERSION)]
public class AutoSkipChestAnimations : BasePlugin
{
    public static ManualLogSource Logger;

    private static AutoSkipChestAnimations _instance;

    public AutoSkipChestAnimations()
    {
        Logger = Log;
        _instance = this;
    }

    public override void Load()
    {
        var harmony = new Harmony(Constants.GUID);

        SkipChestConfig.SetupConfig(Config);
        if (SkipChestConfig.IsEnabled)
        {
            Logger.LogDebug("Mod enabled. Applying Harmony patches...");
            harmony.PatchAll();
        }
        else
            Logger.LogDebug("Mod is disabled. Skipping Harmony patching, but listening for config updates...");

        SkipChestConfig.OnIsEnabledChanged(() =>
        {
            if (SkipChestConfig.IsEnabled)
            {
                Logger.LogInfo("Skip Chest Animations has been enabled via config. Applying Harmony patches...");
                harmony.PatchAll();
            }
        });
    }
}