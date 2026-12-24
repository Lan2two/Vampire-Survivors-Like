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
        public bool VSync { get; set; } = true;

        public SettingsValues Clone() => (SettingsValues)MemberwiseClone();
    }

    public static class GameSettings
    {
        public static event Action Changed;

        private static SettingsValues _current = new();
        private static bool _loaded;

        public static SettingsValues Current
        {
            get
            {
                EnsureLoaded();
                return _current;
            }
            private set => _current = value;
        }

        public static bool AutoPause => Current.AutoPause;
        public static bool ScreenShake => Current.ScreenShake;
        public static bool DamageNumbers => Current.DamageNumbers;
        public static bool Fullscreen => Current.FullScreen;
        public static bool VSync => Current.VSync;

        public static SettingsValues Defaults() => new SettingsValues { FullScreen = false, VSync = true };

        public static void EnsureLoaded()
        {
            if (!_loaded)
            {
                Load();
            }
        }

        public static void Load()
        {
            _loaded = true;

            string path = SaveSystem.GetSavePath<SettingsSaveData>();
            bool fileFound = FileAccess.FileExists(path);
            SettingsSaveData data = SaveSystem.Load<SettingsSaveData>();

            Current = new SettingsValues
            {
                AutoPause = data.AutoPause,
                ScreenShake = data.ScreenShake,
                DamageNumbers = data.DamageNumbers,
                FullScreen = data.Fullscreen ?? IsFullscreenNow(),
                VSync = data.VSync ?? (DisplayServer.WindowGetVsyncMode() != DisplayServer.VSyncMode.Disabled)
            };

            ApplyDisplay();
            Changed?.Invoke();
        }

        public static void ReapplyDisplay() => ApplyDisplay();

        public static bool Apply(SettingsValues values)
        {
            _loaded = true;
            Current = values.Clone();
            ApplyDisplay();

            bool saved = SaveSystem.Save(new SettingsSaveData
            {
                AutoPause = Current.AutoPause,
                ScreenShake = Current.ScreenShake,
                DamageNumbers = Current.DamageNumbers,
                Fullscreen = Current.FullScreen,
                VSync = Current.VSync
            });

            Changed?.Invoke();
            return saved;
        }

        private static bool IsFullscreenNow()
        {
            DisplayServer.WindowMode mode = DisplayServer.WindowGetMode();
            return mode == DisplayServer.WindowMode.Fullscreen || mode == DisplayServer.WindowMode.ExclusiveFullscreen;
        }

        private static void ApplyDisplay()
        {
            if (IsFullscreenNow() != Current.FullScreen)
            {
                DisplayServer.WindowSetMode(Current.FullScreen ? DisplayServer.WindowMode.Fullscreen : DisplayServer.WindowMode.Windowed);
            }

            DisplayServer.VSyncMode wanted = Current.VSync ? DisplayServer.VSyncMode.Enabled : DisplayServer.VSyncMode.Disabled;
            if (DisplayServer.WindowGetVsyncMode() != wanted)
            {
                DisplayServer.WindowSetVsyncMode(wanted);
            }
        }
    }
}