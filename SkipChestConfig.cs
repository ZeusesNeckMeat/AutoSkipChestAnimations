using BepInEx.Configuration;

using System;

namespace AutoSkipChestAnimations
{
    internal static class SkipChestConfig
    {
        private static ConfigEntry<bool> _isEnabled;
        private static ConfigEntry<bool> _shouldAutoDisableOnStart;

        public static void SetupConfig(ConfigFile configFile)
        {
            _isEnabled = configFile.Bind("General",
                "EnableAutoSkipChestAnimations",
                true,
                "When enabled the mod will automatically enable or disable Skip Chest Animations when all banishes have been used");

            _shouldAutoDisableOnStart = configFile.Bind("General",
                "AutoDisableSkipChestAnimOnRunStart",
                true,
                "When enabled the Skip Chest Animations setting will automatically be disabled when a new run starts");
        }

        public static bool IsEnabled => _isEnabled.Value;
        public static bool ShouldAutoDisableOnStart => IsEnabled && _shouldAutoDisableOnStart.Value;

        public static void OnIsEnabledChanged(Action callback)
        {
            _isEnabled.SettingChanged += (s, e) => callback();
        }
    }
}