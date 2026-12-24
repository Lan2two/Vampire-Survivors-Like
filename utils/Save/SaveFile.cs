namespace SurvivorsGame
{
    using System;
    using System.Collections.Generic;
    using System.Text.Json;
    using System.Text.Json.Serialization;
    using System.Text.Json.Serialization.Metadata;
    using Godot;

    public static class SaveFile
    {
        private const ulong BackupIntervalMsec = 60_000;
        private static readonly Dictionary<string, ulong> LastBackupMsec = new();

        public static string PathFor<T>()
        {
            return typeof(T) switch
            {
                Type t when t == typeof(GameSaveData) => "user://savegame.json",
                Type t when t == typeof(UpgradeSaveData) => "user://upgrades.json",
                Type t when t == typeof(KeybindSaveData) => "user://keybinds.json",
                Type t when t == typeof(SettingsSaveData) => "user://settings.json",
                _ => throw new InvalidOperationException($"No save path for {typeof(T).Name}")
            };
        }

        public static bool Save<T>(T data)
        {
            return SaveToFile(PathFor<T>(), data, TypeInfo<T>());
        }

        public static T Load<T>() where T : new()
        {
            return LoadFromFile(PathFor<T>(), TypeInfo<T>());
        }

        public static bool SaveToFile<T>(string path, T data, JsonTypeInfo<T> typeInfo)
        {
            byte[] jsonBytes = JsonSerializer.SerializeToUtf8Bytes(data, typeInfo);
            string tempPath = path + ".tmp";

            using (FileAccess file = FileAccess.Open(tempPath, FileAccess.ModeFlags.Write))
            {
                if (file == null)
                {
                    GD.PrintErr($"SaveFile: Failed to open file for writing at {tempPath}. Error: {FileAccess.GetOpenError()}");
                    return false;
                }
                file.StoreBuffer(jsonBytes);
            }

            BackUpIfDue(path, typeInfo);

            Error renameError = DirAccess.RenameAbsolute(tempPath, path);
            if (renameError != Error.Ok)
            {
                GD.PrintErr($"SaveFile: Failed to replace {path}. Error: {renameError}");
                return false;
            }
            return true;
        }

        public static T LoadFromFile<T>(string path, JsonTypeInfo<T> typeInfo) where T : new()
        {
            if (TryReadFile(path, typeInfo, out T value)) return value;

            if (TryReadFile(path + ".bak", typeInfo, out value))
            {
                GD.PushWarning($"SaveFile: {path} was unreadable, restored from backup.");
                return value;
            }

            return new T();
        }

        public static bool TryReadFile<T>(string path, JsonTypeInfo<T> typeInfo, out T value)
        {
            value = default;
            if (!FileAccess.FileExists(path)) return false;

            using FileAccess file = FileAccess.Open(path, FileAccess.ModeFlags.Read);
            if (file == null)
            {
                GD.PrintErr($"SaveFile: Failed to open file for reading at {path}. Error {FileAccess.GetOpenError()}");
                return false;
            }

            byte[] jsonBytes = file.GetBuffer((long)file.GetLength());
            if (jsonBytes.Length == 0) return false;

            try
            {
                value = JsonSerializer.Deserialize(jsonBytes, typeInfo);
                return value != null;
            }
            catch (JsonException ex)
            {
                GD.PrintErr($"SaveFile: Failed to parse JSON at {path}. Log: {ex.Message}");
                return false;
            }
        }

        private static void BackUpIfDue<T>(string path, JsonTypeInfo<T> typeInfo)
        {
            ulong now = Time.GetTicksMsec();
            if (LastBackupMsec.TryGetValue(path, out ulong last) && now - last < BackupIntervalMsec) return;

            if (TryReadFile(path, typeInfo, out T _))
            {
                DirAccess.CopyAbsolute(path, path + ".bak");
                LastBackupMsec[path] = now;
            }
        }

        private static JsonTypeInfo<T> TypeInfo<T>()
        {
            return (JsonTypeInfo<T>)SaveJsonContext.Default.GetTypeInfo(typeof(T))
                ?? throw new InvalidOperationException($"Type {typeof(T).Name} is not registered in SaveJsonContext");
        }
    }
}