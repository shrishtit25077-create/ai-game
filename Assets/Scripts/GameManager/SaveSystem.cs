using System;
using System.IO;
using UnityEngine;

namespace ParadoxMarket.Core
{
    /// <summary>
    /// Handles deterministic JSON save files and PlayerPrefs settings persistence.
    /// </summary>
    public static class SaveSystem
    {
        private const string SettingsPrefKey = "ParadoxMarket_Settings_v1";
        private static string SaveFilePath => Path.Combine(Application.persistentDataPath, "paradox_market_save.json");

        public static bool HasSaveFile()
        {
            return File.Exists(SaveFilePath);
        }

        public static void SaveGame(SaveData data)
        {
            if (data == null) return;
            try
            {
                data.lastSavedIsoTime = DateTime.UtcNow.ToString("o");
                string json = JsonUtility.ToJson(data, true);
                File.WriteAllText(SaveFilePath, json);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[SaveSystem] Failed to write save file: {ex.Message}");
            }
        }

        public static SaveData LoadGame()
        {
            try
            {
                if (!File.Exists(SaveFilePath))
                {
                    return new SaveData();
                }

                string json = File.ReadAllText(SaveFilePath);
                SaveData data = JsonUtility.FromJson<SaveData>(json);
                return data ?? new SaveData();
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[SaveSystem] Failed to read save file, returning fresh save: {ex.Message}");
                return new SaveData();
            }
        }

        public static void DeleteSave()
        {
            try
            {
                if (File.Exists(SaveFilePath))
                {
                    File.Delete(SaveFilePath);
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[SaveSystem] Failed to delete save file: {ex.Message}");
            }
        }

        public static void SaveSettings(GameSettingsData settings)
        {
            if (settings == null) return;
            PlayerPrefs.SetString(SettingsPrefKey, JsonUtility.ToJson(settings));
            PlayerPrefs.Save();
        }

        public static GameSettingsData LoadSettings()
        {
            if (!PlayerPrefs.HasKey(SettingsPrefKey))
            {
                return new GameSettingsData();
            }

            try
            {
                string json = PlayerPrefs.GetString(SettingsPrefKey);
                return JsonUtility.FromJson<GameSettingsData>(json) ?? new GameSettingsData();
            }
            catch
            {
                return new GameSettingsData();
            }
        }
    }
}
