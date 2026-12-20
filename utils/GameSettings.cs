namespace SurvivorsGame
{
    using System;
    using Godot;

    public sealed class SettingsValues
    {
        public bool AutoPause { get; set; } = true;
        public bool ScreenShake { get; set; } = true;
        public bool DamageNumbers { get; set; } = true;
        public bool FullScreen { get; set; }
        public bool Vsync { get; set; } = true;

        public SettingsValues Clone() => (SettingsValues)MemberwiseClone();
    }

    public static class GameSettings
    {
        public static event Action Changed;

        public static SettingsValues Current { get; private set; } = new();

        public static bool AutoPause => Current.AutoPause;
        public static bool ScreenShake => Current.ScreenShake;
        public static bool DamageNumbers => Current.DamageNumbers;
        public static bool FullScreen => Current.FullScreen;
        public static bool Vsync => Current.Vsync;

        public static SettingsValues Defaults() => new SettingsValues { FullScreen = false, Vsync = true };

        public static void Load()
        {
            SettingsSaveData data = SaveSystem.Load<SettingsSaveData>();

            Current = new SettingsValues
            {
                AutoPause = data.AutoPause,
                ScreenShake = data.ScreenShake,
                DamageNumbers = data.DamageNumbers,
                FullScreen = data.FullScreen ?? IsFullScreenNow(),
                Vsync = data.Vsync ?? (DisplayServer.WindowGetVsyncMode() != DisplayServer.VSyncMode.Disabled)
            };

            ApplyDisplay();
            Changed?.Invoke();
        }

        public static bool Apply(SettingsValues values)
        {
            Current = values.Clone();
            ApplyDisplay();

            bool saved = SaveSystem.Save(new SettingsSaveData
            {
                AutoPause = AutoPause,
                ScreenShake = ScreenShake,
                DamageNumbers = DamageNumbers,
                FullScreen = FullScreen,
                Vsync = Vsync
            });

            Changed?.Invoke();
            return saved;
        }

        public static bool IsFullScreenNow()
        {
            DisplayServer.WindowMode mode = DisplayServer.WindowGetMode();
            return mode == DisplayServer.WindowMode.Fullscreen || mode == DisplayServer.WindowMode.ExclusiveFullscreen;
        }

        public static void ApplyDisplay()
        {
            if (IsFullScreenNow() != FullScreen)
            {
                DisplayServer.WindowSetMode(FullScreen ? DisplayServer.WindowMode.Fullscreen : DisplayServer.WindowMode.Windowed);
            }

            DisplayServer.VSyncMode wanted = Vsync ? DisplayServer.VSyncMode.Enabled : DisplayServer.VSyncMode.Disabled;
            if (DisplayServer.WindowGetVsyncMode() != wanted)
            {
                DisplayServer.WindowSetVsyncMode(wanted);
            }
        }
    }
}