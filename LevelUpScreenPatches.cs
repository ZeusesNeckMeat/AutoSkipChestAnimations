using Assets.Scripts.Actors.Player;

using HarmonyLib;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Main = AutoSkipChestAnimations.AutoSkipChestAnimations;

namespace AutoSkipChestAnimations;

[HarmonyPatch(typeof(LevelupScreen), nameof(LevelupScreen.Skip))]
internal class LevelUpScreenPatches
{
    [HarmonyPostfix]
    public static void Postfix()
    {
        if (!SkipChestConfig.IsEnabled)
        {
            Main.Logger.LogDebug("Auto Disable Skip Chest Animations on Level Up is disabled, not disabling Skip Chest Animations setting when leveling up");
            return;
        }

        if (SaveManager.Instance.config.cfGameSettings.skip_chest_animation == 1)
        {
            Main.Logger.LogDebug("Skip chest animations already enabled.");
            return;
        }

        Main.Logger.LogDebug($"Skips Info: Skips: {MyPlayer.Instance.inventory.skips}, Skips Used: { MyPlayer.Instance.inventory.skipsUsed }");
    }
}
