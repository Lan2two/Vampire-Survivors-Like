namespace SurvivorsGame
{
    using System;
    using System.Collections.Generic;
    using System.Text.Json;
    using System.Text.Json.Serialization;
    using System.Text.Json.Serialization.Metadata;
    using Godot;
    public partial class SaveSystem : Node
    {
        private static string GetPath<T>()
        {
            return typeof(T) switch
            {
                Type t when t == typeof(GameSaveData) => "user://savegame.json",
                Type t when t == typeof(UpgradeSaveData) => "user://upgrades.json",
                Type t when t == typeof(KeybindSaveData) => "user://keybinds.json",
                _ => throw new InvalidOperationException("")
            };
        }
        private JavaScriptObject _onWebExitCallback;
        private bool _sceneChangePending;
        private Timer _autosaveTimer;
        private const double AutosaveInterval = 15.0f;

        public override void _Ready()
        {
            GetTree().AutoAcceptQuit = false;

            if (OS.HasFeature("web"))
            {
                SetupWebExitHooks();
            }

            SetupAutosave();
            LoadAndApplyKeybinds();
        }

        public override void _Notification(int what)
        {
            if (what == NotificationWMCloseRequest)
            {
                Stats.FlushToSave();
                GetTree().Quit();
            }
        }

        private void SetupWebExitHooks()
        {
            _onWebExitCallback = JavaScriptBridge.CreateCallback(
                Callable.From<Godot.Collections.Array>(OnBrowserExit)
            );

            JavaScriptObject window = JavaScriptBridge.GetInterface("window");
            JavaScriptObject document = JavaScriptBridge.GetInterface("document");

            if (window != null)
            {
                window.Call("addEventListener", "beforeunload", _onWebExitCallback);
                window.Call("addEventListener", "pagehide", _onWebExitCallback);
            }

            if (document != null)
            {
                document.Call("addEventListener", "visibilitychange", _onWebExitCallback);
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

        private void OnBrowserExit(Godot.Collections.Array args)
        {
            Stats.FlushToSave();
        }

        public static bool Save<T>(T data)
        {
            var typeInfo = (JsonTypeInfo<T>)SaveJsonContext.Default.GetTypeInfo(typeof(T))
                ?? throw new InvalidOperationException($"Type {typeof(T).Name} is not registered in SaveJsonContext.");

            return SaveToFile(GetPath<T>(), data, typeInfo);
        }

        public static T Load<T>() where T : new()
        {
            var typeInfo = (JsonTypeInfo<T>)SaveJsonContext.Default.GetTypeInfo(typeof(T))
                ?? throw new InvalidOperationException($"Type {typeof(T).Name} is not registered in SaveJsonContext.");

            return LoadFromFile(GetPath<T>(), typeInfo);
        }

        private static bool SaveToFile<T>(string path, T data, JsonTypeInfo<T> typeInfo)
        {
            using FileAccess file = FileAccess.Open(path, FileAccess.ModeFlags.Write);
            if (file == null)
            {
                GD.PrintErr($"SaveSystem: Failed to open file for writing at {path}. Error: {FileAccess.GetOpenError()}");
                return false;
            }

            byte[] jsonBytes = JsonSerializer.SerializeToUtf8Bytes(data, typeInfo);
            file.StoreBuffer(jsonBytes);
            return true;
        }

        private static T LoadFromFile<T>(string path, JsonTypeInfo<T> typeInfo) where T : new()
        {
            if (!FileAccess.FileExists(path)) return new T();

            using FileAccess file = FileAccess.Open(path, FileAccess.ModeFlags.Read);
            if (file == null)
            {
                GD.PrintErr($"SaveSystem: Failed to open file for reading at {path}. Error: {FileAccess.GetOpenError()}");
                return new T();
            }

            byte[] jsonBytes = file.GetBuffer((long)file.GetLength());
            if (jsonBytes.Length == 0) return new T();

            try
            {
                return JsonSerializer.Deserialize(jsonBytes, typeInfo) ?? new T();
            }
            catch (JsonException ex)
            {
                GD.PrintErr($"SaveSystem: Failed to parse JSON at {path}. Returning default data. Details: {ex.Message}");
                return new T();
            }
        }

        public static bool SaveKeybinds()
        {
            var data = new KeybindSaveData();

            foreach (StringName actionName in InputMap.GetActions())
            {
                string action = actionName.ToString();

                if (action.StartsWith("ui_", StringComparison.Ordinal)) continue;

                var events = InputMap.ActionGetEvents(actionName);

                if (events.Count == 0)
                {
                    data.Bindings[action] = new SavedInput();
                }
                else if (events[0] is InputEventKey keyEvent)
                {
                    data.Bindings[action] = new SavedInput
                    {
                        Keycode = (long)keyEvent.Keycode,
                        PhysicalKeycode = (long)keyEvent.PhysicalKeycode
                    };
                }
                else if (events[0] is InputEventMouseButton mouseEvent)
                {
                    data.Bindings[action] = new SavedInput
                    {
                        IsMouse = true,
                        Code = (long)mouseEvent.ButtonIndex
                    };
                }
            }

            return SaveToFile(GetPath<KeybindSaveData>(), data, SaveJsonContext.Default.KeybindSaveData);
        }


        public static void LoadAndApplyKeybinds()
        {
            InputMap.LoadFromProjectSettings();
            bool hasSavedKeybinds = FileAccess.FileExists(GetPath<KeybindSaveData>());
            GD.Print($"SaveSystem: Keybind file {(hasSavedKeybinds ? "found" : "not found")} at {GetPath<KeybindSaveData>()}.");
            if (!hasSavedKeybinds)
            {
                GD.Print("SaveSystem: Using project keybind defaults.");
                return;
            }

            KeybindSaveData data = LoadFromFile(GetPath<KeybindSaveData>(), SaveJsonContext.Default.KeybindSaveData);
            GD.Print($"SaveSystem: Applying {data.Bindings.Count} saved keybinds.");

            foreach (var kvp in data.Bindings)
            {
                string action = kvp.Key;
                SavedInput saved = kvp.Value;

                if (!InputMap.HasAction(action))
                {
                    GD.PrintErr($"SaveSystem: Skipping saved keybind for unknown action '{action}'.");
                    continue;
                }

                InputEvent newEvent;
                if (saved.IsMouse)
                {
                    long buttonIndex = saved.Code;
                    if (buttonIndex == 0)
                    {
                        GD.Print($"SaveSystem: Skipping invalid mouse binding for '{action}'.");
                        continue;
                    }

                    newEvent = new InputEventMouseButton { ButtonIndex = (MouseButton)buttonIndex };
                    GD.Print($"SaveSystem: Loaded '{action}' as mouse button {buttonIndex}.");
                }
                else
                {
                    long keycode = saved.Keycode;
                    long physicalKeycode = saved.PhysicalKeycode;

                    // Older saves stored either keycode or physical keycode in Code.
                    if (keycode == 0 && physicalKeycode == 0)
                    {
                        keycode = saved.Code;
                    }

                    if (keycode == 0 && physicalKeycode == 0)
                    {
                        InputMap.ActionEraseEvents(action);
                        GD.Print($"SaveSystem: Loaded '{action}' as unassigned.");
                        continue;
                    }

                    newEvent = new InputEventKey
                    {
                        Keycode = (Key)keycode,
                        PhysicalKeycode = (Key)physicalKeycode
                    };
                    GD.Print($"SaveSystem: Loaded '{action}' with keycode {keycode} and physical keycode {physicalKeycode}.");
                }

                InputMap.ActionEraseEvents(action);
                InputMap.ActionAddEvent(action, newEvent);
            }
        }

        public static void ResetKeybinds()
        {
            if (FileAccess.FileExists(GetPath<KeybindSaveData>()))
            {
                DirAccess.RemoveAbsolute(GetPath<KeybindSaveData>());
            }
            InputMap.LoadFromProjectSettings();
        }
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
    internal partial class SaveJsonContext : JsonSerializerContext
    {
    }

}