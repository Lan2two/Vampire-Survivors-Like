namespace SurvivorsGame
{
    using System;
    using System.Collections.Generic;
    using Godot;
    using Godot.Collections;

    public static class KeybindStore
    {
        public static bool Save()
        {
            KeybindSaveData data = new KeybindSaveData();

            foreach (StringName actionName in InputMap.GetActions())
            {
                string action = actionName.ToString();

                if (action.StartsWith("ui_", StringComparison.Ordinal)) continue;

                Array<InputEvent> events = InputMap.ActionGetEvents(actionName);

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

            return SaveFile.SaveToFile(SaveFile.PathFor<KeybindSaveData>(), data, SaveJsonContext.Default.KeybindSaveData);
        }

        public static void LoadAndApply()
        {
            string path = SaveFile.PathFor<KeybindSaveData>();
            InputMap.LoadFromProjectSettings();

            if (!FileAccess.FileExists(path))
            {
                GD.Print("KeybindStore: no saved keybinds, using project defaults.");
                return;
            }

            KeybindSaveData data = SaveFile.LoadFromFile(path, SaveJsonContext.Default.KeybindSaveData);
            GD.Print($"KeybindStore: applying {data.Bindings.Count} saved keybinds");

            foreach (KeyValuePair<string, SavedInput> kvp in data.Bindings)
            {
                string action = kvp.Key;
                SavedInput saved = kvp.Value;

                if (!InputMap.HasAction(action))
                {
                    GD.PrintErr($"KeybindStore: Skipping saved keybind for unknown action '{action}'.");
                    continue;
                }

                InputEvent newEvent;
                if (saved.IsMouse)
                {
                    if (saved.Code == 0)
                    {
                        GD.Print($"KeybindStore: Skipping invalid mouse binding for '{action}'.");
                        continue;
                    }

                    newEvent = new InputEventMouseButton { ButtonIndex = (MouseButton)saved.Code };
                }
                else
                {
                    long keyCode = saved.Keycode;
                    long physicalKeycode = saved.PhysicalKeycode;

                    if (keyCode == 0 && physicalKeycode == 0)
                    {
                        keyCode = saved.Code;
                    }

                    if (keyCode == 0 && physicalKeycode == 0)
                    {
                        InputMap.ActionEraseEvents(action);
                        continue;
                    }

                    newEvent = new InputEventKey
                    {
                        Keycode = (Key)keyCode,
                        PhysicalKeycode = (Key)physicalKeycode
                    };
                }

                InputMap.ActionEraseEvents(action);
                InputMap.ActionAddEvent(action, newEvent);
            }
        }

        public static void Reset()
        {
            string path = SaveFile.PathFor<KeybindSaveData>();
            if (FileAccess.FileExists(path))
            {
                DirAccess.RemoveAbsolute(path);
            }
            InputMap.LoadFromProjectSettings();
        }
    }
}