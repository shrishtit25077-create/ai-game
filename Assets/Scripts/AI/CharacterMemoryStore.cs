using System.Collections.Generic;
using UnityEngine;
using ParadoxMarket.Core;

namespace ParadoxMarket.AI
{
    /// <summary>
    /// Stores persistent player choices, facts, and emotional memory keys for adaptive dialogue.
    /// </summary>
    public class CharacterMemoryStore : MonoBehaviour
    {
        public static CharacterMemoryStore Instance { get; private set; }

        private readonly Dictionary<string, string> _memories = new Dictionary<string, string>();

        public static CharacterMemoryStore EnsureInstance()
        {
            if (Instance != null) return Instance;
            var go = new GameObject("CharacterMemoryStore");
            Instance = go.AddComponent<CharacterMemoryStore>();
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
        }

        public void SetMemory(string key, string value)
        {
            if (string.IsNullOrEmpty(key)) return;
            _memories[key] = value ?? "";
        }

        public string GetMemory(string key, string defaultValue = "")
        {
            return !string.IsNullOrEmpty(key) && _memories.TryGetValue(key, out var val) ? val : defaultValue;
        }

        public bool HasMemory(string key)
        {
            return !string.IsNullOrEmpty(key) && _memories.ContainsKey(key);
        }

        public Dictionary<string, string> Snapshot()
        {
            return new Dictionary<string, string>(_memories);
        }

        public void ClearAll()
        {
            _memories.Clear();
        }

        public void WriteToSave(SaveData save)
        {
            if (save == null) return;
            save.memoryKeys.Clear();
            save.memoryValues.Clear();
            foreach (var kv in _memories)
            {
                save.memoryKeys.Add(kv.Key);
                save.memoryValues.Add(kv.Value);
            }
        }

        public void LoadFromSave(SaveData save)
        {
            _memories.Clear();
            if (save == null) return;
            int count = Mathf.Min(save.memoryKeys.Count, save.memoryValues.Count);
            for (int i = 0; i < count; i++)
            {
                _memories[save.memoryKeys[i]] = save.memoryValues[i];
            }
        }
    }
}
