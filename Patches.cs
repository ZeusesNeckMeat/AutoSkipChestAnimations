using Assets.Scripts.Actors.Player;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;

using HarmonyLib;

using Main = AutoSkipChestAnimations.AutoSkipChestAnimations;

namespace AutoSkipChestAnimations;

[HarmonyPatch(typeof(MapController), nameof(MapController.RestartRun))]
internal static class MapController_RestartRun_Patch
{
    [HarmonyPostfix]
    public static void Postfix()
    {
        Main.Logger.LogDebug("RestartRun called, checking if Skip Chest Animations should be disabled when restarting a run...");
        if (!SkipChestConfig.ShouldAutoDisableOnStart)
        {
            Main.Logger.LogDebug("Auto Disable Skip Chest Animations on Run Start is disabled, not disabling Skip Chest Animations setting when restarting a run");
            return;
        }

        Main.Logger.LogDebug("Disabling Skip Chest Animations setting on run restart...");
        SaveManager.Instance.config.cfGameSettings.skip_chest_animation = 0;
        SaveManager.Instance.SaveConfig();
    }
}

[HarmonyPatch(typeof(MapController), nameof(MapController.StartNewMap))]
internal static class MapController_StartNewMap_Patch
{
    [HarmonyPostfix]
    public static void Postfix()
    {
        if (!SkipChestConfig.ShouldAutoDisableOnStart)
        {
            Main.Logger.LogDebug("Auto Disable Skip Chest Animations on Run Start is disabled, not disabling Skip Chest Animations setting when starting a new map");
            return;
        }

        var isFirstStage = MapController.IsFirstStage();
        Main.Logger.LogDebug($"StartNewMap called. Is First Stage: {isFirstStage}");

        if (!isFirstStage)
        {
            Main.Logger.LogDebug("Will only attempt to auto disable Skip Chest Animations on the first stage");
            return;
        }

        Main.Logger.LogDebug("Disabling Skip Chest Animations setting on new map start...");
        SaveManager.Instance.config.cfGameSettings.skip_chest_animation = 0;
        SaveManager.Instance.SaveConfig();
    }
}

[HarmonyPatch(typeof(BanishItem), nameof(BanishItem.Set))]
internal static class BanishItem_Set_Patch
{
    [HarmonyPostfix]
    public static void Postfix(UnlockableBase unlockable)
    {
        Main.Logger.LogDebug($"BanishItem.Set called for item: {unlockable.name}. Checking if Skip Chest Animations should be enabled when all banishes are used up...");

        if (!SkipChestConfig.IsEnabled)
        {
            Main.Logger.LogDebug("Auto Skip Chest Animations when all banishes used up is disabled, not enabling Skip Chest Animations setting when banishing an item");
            return;
        }

        var banishesLeft = MyPlayer.Instance.inventory.banishes;
        Main.Logger.LogDebug($"Banishes Remaining: {banishesLeft}");

        if (banishesLeft <= 0)
        {
            Main.Logger.LogInfo("All banishes have been used. Enabling Skip Chest Animations setting...");
            SaveManager.Instance.config.cfGameSettings.skip_chest_animation = 1;
            SaveManager.Instance.SaveConfig();
        }
        else
        {
            Main.Logger.LogDebug("Not all banishes have been used");
        }
    }
}