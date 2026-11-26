using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ParadoxMarket.AI
{
    public enum AIInteractionMode
    {
        NpcDialogue,
        AlienLanguageInterpretation,
        CivilizationNegotiation
    }

    public class AIContext
    {
        public string SpeakerId;
        public string SceneName;
        public string PlayerPrompt;
        public string ScriptedFallbackLine;
        public AIInteractionMode Mode = AIInteractionMode.NpcDialogue;
        public Dictionary<string, string> Memories = new Dictionary<string, string>();
    }

    public class AIResponse
    {
        public string Text;
        public bool UsedLiveAI;
        public string ProviderName;
    }

    /// <summary>
    /// Contract for optional AI dialogue and negotiation providers.
    /// Must never mutate deterministic game mechanics directly.
    /// </summary>
    public interface IAIServiceProvider
    {
        string Name { get; }
        Task<AIResponse> GenerateDialogueAsync(AIContext context, CancellationToken ct);
    }
}
