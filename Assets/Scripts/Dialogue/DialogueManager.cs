using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ParadoxMarket.AI;
using ParadoxMarket.Core;
using ParadoxMarket.Missions;

namespace ParadoxMarket.Dialogue
{
    /// <summary>
    /// Controls scripted and AI-assisted dialogue playback, choices, and camera focus hooks.
    /// </summary>
    public class DialogueManager : MonoBehaviour
    {
        public static DialogueManager Instance { get; private set; }

        public bool IsDialogueActive { get; private set; }
        public DialogueLine CurrentLine { get; private set; }

        public event Action<DialogueLine, string> OnLineDisplayed;
        public event Action<List<DialogueChoice>> OnChoicesPresented;
        public event Action OnDialogueEnded;

        private DialogueData _activeDialogue;
        private int _lineIndex;
        private Action _onCompleteCallback;
        private bool _waitingForChoice;
        private bool _isFetchingAi;
        private float _inputCooldown;

        public static DialogueManager EnsureInstance()
        {
            if (Instance != null) return Instance;
            var go = new GameObject("DialogueManager");
            Instance = go.AddComponent<DialogueManager>();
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

        private void Update()
        {
            if (!IsDialogueActive) return;

            if (_inputCooldown > 0f)
            {
                _inputCooldown -= Time.unscaledDeltaTime;
                return;
            }

            if (_isFetchingAi) return;

            if (_waitingForChoice && CurrentLine != null && CurrentLine.choices != null)
            {
                for (int i = 0; i < Mathf.Min(3, CurrentLine.choices.Count); i++)
                {
                    if (InputHelper.WasChoiceKeyPressed(i))
                    {
                        SelectChoice(i);
                        return;
                    }
                }
                return;
            }

            if (InputHelper.WasAdvanceDialoguePressed())
            {
                AdvanceLine();
            }
        }

        public void StartDialogue(DialogueData data, Action onComplete = null)
        {
            if (data == null || data.lines == null || data.lines.Count == 0)
            {
                onComplete?.Invoke();
                return;
            }

            _activeDialogue = data;
            _lineIndex = 0;
            _onCompleteCallback = onComplete;
            _waitingForChoice = false;
            _inputCooldown = 0.25f;
            IsDialogueActive = true;

            GameManager.EnsureInstance().SetPhase(GamePhase.Dialogue);
            ShowCurrentLine();
        }

        public void SelectChoice(int choiceIndex)
        {
            if (!IsDialogueActive || !_waitingForChoice || CurrentLine == null) return;
            if (choiceIndex < 0 || choiceIndex >= CurrentLine.choices.Count) return;

            var choice = CurrentLine.choices[choiceIndex];
            _waitingForChoice = false;
            AudioManager.EnsureInstance().PlaySfx("ui_click", 0.7f);

            if (!string.IsNullOrEmpty(choice.memoryKey))
            {
                CharacterMemoryStore.EnsureInstance().SetMemory(choice.memoryKey, choice.memoryValue);
            }

            StartCoroutine(PlayChoiceReplyAndContinue(choice));
        }

        private IEnumerator PlayChoiceReplyAndContinue(DialogueChoice choice)
        {
            if (!string.IsNullOrEmpty(choice.responseLine))
            {
                var replyLine = new DialogueLine
                {
                    speakerName = string.IsNullOrEmpty(choice.responseSpeaker) ? "Aris" : choice.responseSpeaker,
                    text = choice.responseLine,
                    focusTargetName = "Player"
                };
                CurrentLine = replyLine;
                OnChoicesPresented?.Invoke(null);
                OnLineDisplayed?.Invoke(replyLine, replyLine.text);
                yield return WaitForPlayerAdvance();
            }

            if (!string.IsNullOrEmpty(choice.followUpLine))
            {
                var followLine = new DialogueLine
                {
                    speakerName = choice.followUpSpeaker,
                    text = choice.followUpLine
                };
                CurrentLine = followLine;
                OnLineDisplayed?.Invoke(followLine, followLine.text);
                yield return WaitForPlayerAdvance();
            }

            if (choice.jumpToLineIndex >= 0 && choice.jumpToLineIndex < _activeDialogue.lines.Count)
            {
                _lineIndex = choice.jumpToLineIndex;
            }
            else
            {
                _lineIndex++;
            }

            ShowCurrentLine();
        }

        private IEnumerator WaitForPlayerAdvance()
        {
            yield return new WaitForSecondsRealtime(0.22f);
            while (!InputHelper.WasAdvanceDialoguePressed())
            {
                yield return null;
            }
        }

        public void AdvanceLine()
        {
            if (!IsDialogueActive || _waitingForChoice || _isFetchingAi) return;
            AudioManager.EnsureInstance().PlaySfx("ui_click", 0.5f);
            _lineIndex++;
            ShowCurrentLine();
        }

        private void ShowCurrentLine()
        {
            if (_activeDialogue == null || _lineIndex >= _activeDialogue.lines.Count)
            {
                EndDialogue();
                return;
            }

            CurrentLine = _activeDialogue.lines[_lineIndex];
            _inputCooldown = 0.18f;

            if (!string.IsNullOrEmpty(CurrentLine.audioCueKey))
            {
                AudioManager.EnsureInstance().PlaySfx(CurrentLine.audioCueKey, 0.8f);
            }

            if (CurrentLine.allowOptionalAiEnrichment)
            {
                StartCoroutine(ResolveOptionalAiLineRoutine(CurrentLine));
            }
            else
            {
                PresentLine(CurrentLine, CurrentLine.text);
            }
        }

        private IEnumerator ResolveOptionalAiLineRoutine(DialogueLine line)
        {
            _isFetchingAi = true;
            var task = OptionalAIService.EnsureInstance().RequestDialogueAsync(new AIContext
            {
                SpeakerId = line.speakerName,
                SceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name,
                ScriptedFallbackLine = line.text,
                PlayerPrompt = CharacterMemoryStore.EnsureInstance().GetMemory("last_player_stance", "Seeking a home for humanity.")
            });

            while (!task.IsCompleted)
            {
                yield return null;
            }

            _isFetchingAi = false;
            string resolvedText = task.Result != null && !string.IsNullOrEmpty(task.Result.Text) ? task.Result.Text : line.text;
            PresentLine(line, resolvedText);
        }

        private void PresentLine(DialogueLine line, string displayText)
        {
            OnLineDisplayed?.Invoke(line, displayText);

            if (line.choices != null && line.choices.Count > 0)
            {
                _waitingForChoice = true;
                OnChoicesPresented?.Invoke(line.choices);
            }
            else
            {
                _waitingForChoice = false;
                OnChoicesPresented?.Invoke(null);
            }
        }

        private void EndDialogue()
        {
            IsDialogueActive = false;
            _waitingForChoice = false;
            OnChoicesPresented?.Invoke(null);

            var gm = GameManager.EnsureInstance();
            if (_activeDialogue != null)
            {
                if (!string.IsNullOrEmpty(_activeDialogue.completionFlag))
                {
                    gm.SetFlag(_activeDialogue.completionFlag);
                }
                if (!string.IsNullOrEmpty(_activeDialogue.grantItemId))
                {
                    gm.AddItem(_activeDialogue.grantItemId);
                }
                if (_activeDialogue.setObjectiveOnComplete != ChapterObjectiveId.None)
                {
                    MissionManager.EnsureInstance().SetObjective(_activeDialogue.setObjectiveOnComplete);
                }
            }

            CurrentLine = null;
            _activeDialogue = null;
            OnDialogueEnded?.Invoke();

            if (gm.CurrentPhase == GamePhase.Dialogue)
            {
                gm.SetPhase(GamePhase.Exploration);
            }

            var cb = _onCompleteCallback;
            _onCompleteCallback = null;
            cb?.Invoke();
        }
    }
}
