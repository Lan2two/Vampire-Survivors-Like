namespace SurvivorsGame
{
    using System.Collections.Generic;
    using System.Text.Json.Serialization;
    using Godot;
    public partial class SaveSystem : Node
    {
        private const double AutosaveInterval = 15.0;

        private Timer _autosaveTimer;

        public override void _Ready()
        {
            GetTree().AutoAcceptQuit = false;

            SetupAutosave();
            KeybindStore.LoadAndApply();
            GameSettings.Load();
            Callable.From(GameSettings.ReapplyDisplay).CallDeferred();
        }

        public override void _Notification(int what)
        {
            if (what == NotificationWMCloseRequest)
            {
                Stats.FlushToSave();
                GetTree().Quit();
            }
        }

        private void SetupAutosave()
        {
            _autosaveTimer = new Timer
            {
                WaitTime = AutosaveInterval,
                OneShot = false,
                Autostart = true,
                ProcessMode = ProcessModeEnum.Always
            };
            _autosaveTimer.Timeout += Stats.FlushToSave;
            AddChild(_autosaveTimer);
        }

        internal static string GetSavePath<T>() => SaveFile.PathFor<T>();
        public static bool Save<T>(T data) => SaveFile.Save(data);
        public static T Load<T>() where T : new() => SaveFile.Load<T>();

        public static bool SaveKeybinds() => KeybindStore.Save();
        public static void LoadAndApplyKeybinds() => KeybindStore.LoadAndApply();
        public static void ResetKeybinds() => KeybindStore.Reset();
    }

    public class GameSaveData
    {
        public int TotalSeconds { get; set; }
        public int TotalKills { get; set; }
        public int TotalDamageDealt { get; set; }
        public int TotalDamageTaken { get; set; }
        public int TotalHealthHealed { get; set; }
        public int TotalCampfiresLit { get; set; }
        public int TotalTotalXp { get; set; }
        public int Coins { get; set; }
        public int TotalCoins { get; set; }
        public Dictionary<string, int> Inventory { get; set; } = new();
    }

    public class UpgradeSaveData
    {
        public Dictionary<string, int> PurchasedUpgrades { get; set; } = new();
    }

    public class KeybindSaveData
    {
        public Dictionary<string, SavedInput> Bindings { get; set; } = new();
    }

    public class SettingsSaveData
    {
        public bool AutoPause { get; set; } = true;
        public bool ScreenShake { get; set; } = true;
        public bool DamageNumbers { get; set; } = true;
        public bool? Fullscreen { get; set; }
        public bool? VSync { get; set; }
    }

    public class SavedInput
    {
        public bool IsMouse { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public long Code { get; set; }

        public long Keycode { get; set; }
        public long PhysicalKeycode { get; set; }
    }

    [JsonSourceGenerationOptions(WriteIndented = true)]
    [JsonSerializable(typeof(GameSaveData))]
    [JsonSerializable(typeof(UpgradeSaveData))]
    [JsonSerializable(typeof(KeybindSaveData))]
    [JsonSerializable(typeof(SettingsSaveData))]
    internal partial class SaveJsonContext : JsonSerializerContext
    {
    }

}