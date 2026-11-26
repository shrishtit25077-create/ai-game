using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using ParadoxMarket.Core;

namespace ParadoxMarket.AI
{
    /// <summary>
    /// Facade for optional AI dialogue enrichment with deterministic offline fallback.
    /// </summary>
    public class OptionalAIService : MonoBehaviour
    {
        public static OptionalAIService Instance { get; private set; }

        private readonly ScriptedFallbackAIProvider _fallbackProvider = new ScriptedFallbackAIProvider();

        public static OptionalAIService EnsureInstance()
        {
            if (Instance != null) return Instance;
            var go = new GameObject("OptionalAIService");
            Instance = go.AddComponent<OptionalAIService>();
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

        public async Task<AIResponse> RequestDialogueAsync(AIContext context, CancellationToken ct = default)
        {
            if (context == null)
            {
                return new AIResponse { Text = "", UsedLiveAI = false, ProviderName = _fallbackProvider.Name };
            }

            context.Memories = CharacterMemoryStore.EnsureInstance().Snapshot();

            var settings = GameManager.Instance != null ? GameManager.Instance.Settings : SaveSystem.LoadSettings();
            if (settings != null && settings.optionalAiEnabled && !string.IsNullOrEmpty(settings.optionalAiEndpoint))
            {
                var liveProvider = new LocalOrHttpLLMProvider(settings.optionalAiEndpoint, settings.optionalAiModel);
                var liveResponse = await liveProvider.GenerateDialogueAsync(context, ct);
                if (liveResponse != null && !string.IsNullOrEmpty(liveResponse.Text))
                {
                    return liveResponse;
                }
            }

            return await _fallbackProvider.GenerateDialogueAsync(context, ct);
        }
    }
}
