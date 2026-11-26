using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace ParadoxMarket.AI
{
    /// <summary>
    /// Optional HTTP LLM adapter (e.g., local Ollama server) for future adaptive NPC dialogue.
    /// Gracefully returns null on timeout/error so OptionalAIService falls back seamlessly.
    /// </summary>
    public class LocalOrHttpLLMProvider : IAIServiceProvider
    {
        private readonly string _endpoint;
        private readonly string _model;

        public string Name => "OptionalHttpLLM";

        public LocalOrHttpLLMProvider(string endpoint, string model)
        {
            _endpoint = endpoint;
            _model = string.IsNullOrEmpty(model) ? "llama3.2" : model;
        }

        [Serializable]
        private class OllamaRequest
        {
            public string model;
            public string prompt;
            public bool stream = false;
        }

        [Serializable]
        private class OllamaResponse
        {
            public string response;
        }

        public async Task<AIResponse> GenerateDialogueAsync(AIContext context, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(_endpoint) || context == null)
            {
                return null;
            }

            string prompt = $"You are {context.SpeakerId} in the sci-fi game The Paradox Market ({context.SceneName}). " +
                            $"Respond in 1-2 atmospheric sentences. Player said: {context.PlayerPrompt}. " +
                            $"Baseline meaning: {context.ScriptedFallbackLine}";

            string payload = JsonUtility.ToJson(new OllamaRequest { model = _model, prompt = prompt, stream = false });

            using (var req = new UnityWebRequest(_endpoint, "POST"))
            {
                byte[] bodyRaw = Encoding.UTF8.GetBytes(payload);
                req.uploadHandler = new UploadHandlerRaw(bodyRaw);
                req.downloadHandler = new DownloadHandlerBuffer();
                req.SetRequestHeader("Content-Type", "application/json");
                req.timeout = 3;

                var op = req.SendWebRequest();
                while (!op.isDone)
                {
                    if (ct.IsCancellationRequested)
                    {
                        req.Abort();
                        return null;
                    }
                    await Task.Yield();
                }

                if (req.result != UnityWebRequest.Result.Success)
                {
                    return null;
                }

                try
                {
                    var parsed = JsonUtility.FromJson<OllamaResponse>(req.downloadHandler.text);
                    if (parsed != null && !string.IsNullOrWhiteSpace(parsed.response))
                    {
                        return new AIResponse
                        {
                            Text = parsed.response.Trim(),
                            UsedLiveAI = true,
                            ProviderName = Name
                        };
                    }
                }
                catch
                {
                    return null;
                }
            }

            return null;
        }
    }
}
