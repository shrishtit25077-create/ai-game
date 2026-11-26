using System.Threading;
using System.Threading.Tasks;

namespace ParadoxMarket.AI
{
    /// <summary>
    /// Offline deterministic fallback AI provider requiring zero network or API credentials.
    /// </summary>
    public class ScriptedFallbackAIProvider : IAIServiceProvider
    {
        public string Name => "ScriptedFallbackOffline";

        public Task<AIResponse> GenerateDialogueAsync(AIContext context, CancellationToken ct)
        {
            string line = context?.ScriptedFallbackLine ?? "";

            if (context != null && context.SpeakerId == "FormlessOne")
            {
                if (context.Memories.TryGetValue("daughter_promise", out var promise) && !string.IsNullOrEmpty(promise))
                {
                    if (string.IsNullOrEmpty(line))
                    {
                        line = promise == "fierce"
                            ? "You carry a vow spoken against the wind: that distance cannot break your return."
                            : "A gentle promise lingers in your chest—and a child's brass compass rests against your heart.";
                    }
                }
            }
            else if (context != null && context.Mode == AIInteractionMode.AlienLanguageInterpretation && string.IsNullOrEmpty(line))
            {
                line = "[Resonance Translation]: Mass, memory, and time are equivalent currencies across the veil.";
            }

            return Task.FromResult(new AIResponse
            {
                Text = line,
                UsedLiveAI = false,
                ProviderName = Name
            });
        }
    }
}
