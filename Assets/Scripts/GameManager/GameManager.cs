using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using ParadoxMarket.AI;
using ParadoxMarket.Missions;

namespace ParadoxMarket.Core
{
    /// <summary>
    /// Root persistent game coordinator managing state, inventory, flags, cursor lock, and saves.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public GamePhase CurrentPhase { get; private set; } = GamePhase.Exploration;
        public GameSettingsData Settings { get; private set; }
        public SaveData CurrentSave { get; private set; }

        private readonly HashSet<string> _flags = new HashSet<string>();
        private readonly HashSet<string> _inventory = new HashSet<string>();

        public event Action<GamePhase> OnPhaseChanged;
        public event Action<string> OnFlagAdded;
        public event Action<string> OnItemAdded;

        public static GameManager EnsureInstance()
        {
            if (Instance != null) return Instance;
            var go = new GameObject("GameManager");
            Instance = go.AddComponent<GameManager>();
            DontDestroyOnLoad(go);
            return Instance;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            Settings = SaveSystem.LoadSettings();
            CurrentSave = new SaveData();

            AudioManager.EnsureInstance().ApplySettings(Settings);
            SceneTransitionManager.EnsureInstance();
            CharacterMemoryStore.EnsureInstance();
            OptionalAIService.EnsureInstance();
            MissionManager.EnsureInstance();

            SceneManager.sceneLoaded += HandleSceneLoaded;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                SceneManager.sceneLoaded -= HandleSceneLoaded;
            }
        }

        private void Update()
        {
            if (CurrentPhase == GamePhase.Exploration && InputHelper.WasPausePressed())
            {
                SetPhase(GamePhase.Paused);
            }
            else if (CurrentPhase == GamePhase.Paused && InputHelper.WasPausePressed())
            {
                SetPhase(GamePhase.Exploration);
            }
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name == "MainMenu")
            {
                SetPhase(GamePhase.MainMenu);
            }
            else
            {
                CurrentSave.currentSceneName = scene.name;
                SetPhase(GamePhase.Exploration);
            }
        }

        public void SetPhase(GamePhase phase)
        {
            CurrentPhase = phase;
            bool lockCursor = (phase == GamePhase.Exploration);
            Cursor.lockState = lockCursor ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !lockCursor;

            Time.timeScale = (phase == GamePhase.Paused) ? 0f : 1f;
            OnPhaseChanged?.Invoke(phase);
        }

        public void StartNewGame()
        {
            SaveSystem.DeleteSave();
            _flags.Clear();
            _inventory.Clear();
            CurrentSave = new SaveData
            {
                currentSceneName = "Earth",
                currentObjective = (int)ChapterObjectiveId.ExploreHomestead
            };

            CharacterMemoryStore.EnsureInstance().ClearAll();
            MissionManager.EnsureInstance().SetObjective(ChapterObjectiveId.ExploreHomestead);
            SaveCurrentProgress();

            SceneTransitionManager.EnsureInstance().TransitionToScene("Earth", 1.2f, "CHAPTER I — THE LAST HARVEST");
        }

        public void ContinueSavedGame()
        {
            CurrentSave = SaveSystem.LoadGame();
            _flags.Clear();
            _inventory.Clear();

            foreach (var f in CurrentSave.completedFlags) _flags.Add(f);
            foreach (var item in CurrentSave.inventoryItems) _inventory.Add(item);

            CharacterMemoryStore.EnsureInstance().LoadFromSave(CurrentSave);
            MissionManager.EnsureInstance().SetObjective((ChapterObjectiveId)CurrentSave.currentObjective);

            string targetScene = string.IsNullOrEmpty(CurrentSave.currentSceneName) ? "Earth" : CurrentSave.currentSceneName;
            SceneTransitionManager.EnsureInstance().TransitionToScene(targetScene, 1.0f);
        }

        public void ReturnToMainMenu()
        {
            Time.timeScale = 1f;
            SceneTransitionManager.EnsureInstance().TransitionToScene("MainMenu", 0.9f);
        }

        public void UpdateSettings(GameSettingsData updated)
        {
            Settings = updated ?? new GameSettingsData();
            SaveSystem.SaveSettings(Settings);
            AudioManager.EnsureInstance().ApplySettings(Settings);
        }

        public void SetFlag(string flag)
        {
            if (string.IsNullOrEmpty(flag)) return;
            if (_flags.Add(flag))
            {
                CurrentSave.completedFlags = new List<string>(_flags);
                OnFlagAdded?.Invoke(flag);
                SaveCurrentProgress();
            }
        }

        public bool HasFlag(string flag)
        {
            return !string.IsNullOrEmpty(flag) && _flags.Contains(flag);
        }

        public void AddItem(string itemId)
        {
            if (string.IsNullOrEmpty(itemId)) return;
            if (_inventory.Add(itemId))
            {
                CurrentSave.inventoryItems = new List<string>(_inventory);
                OnItemAdded?.Invoke(itemId);
                SaveCurrentProgress();
            }
        }

        public bool HasItem(string itemId)
        {
            return !string.IsNullOrEmpty(itemId) && _inventory.Contains(itemId);
        }

        public void SaveCurrentProgress()
        {
            CurrentSave.completedFlags = new List<string>(_flags);
            CurrentSave.inventoryItems = new List<string>(_inventory);
            CurrentSave.currentObjective = (int)MissionManager.EnsureInstance().CurrentObjective;
            CharacterMemoryStore.EnsureInstance().WriteToSave(CurrentSave);
            SaveSystem.SaveGame(CurrentSave);
        }
    }
}
