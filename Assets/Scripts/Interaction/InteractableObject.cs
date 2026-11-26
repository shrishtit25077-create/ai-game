using System;
using UnityEngine;
using UnityEngine.Events;
using ParadoxMarket.Core;
using ParadoxMarket.Dialogue;
using ParadoxMarket.Missions;

namespace ParadoxMarket.Interaction
{
    public enum InteractionActionType
    {
        InspectDialogue,
        NpcDialogue,
        SceneTransition,
        CustomEvent
    }

    /// <summary>
    /// Modular interactable component supporting dialogue, inspection, scene transitions, and custom triggers.
    /// </summary>
    public class InteractableObject : MonoBehaviour, IInteractable
    {
        [Header("Prompt & Requirements")]
        [SerializeField] private string promptLabel = "Inspect";
        [SerializeField] private float interactionRadius = 3.2f;
        [SerializeField] private string requiredFlag = "";
        [SerializeField] private string blockedMessage = "Not ready yet.";
        [SerializeField] private bool singleUse = false;

        [Header("Action")]
        [SerializeField] private InteractionActionType actionType = InteractionActionType.InspectDialogue;
        [SerializeField] private DialogueData dialogueAsset;
        [SerializeField] private string inlineSpeaker = "Aris";
        [TextArea(2, 5)]
        [SerializeField] private string[] inlineLines;
        [SerializeField] private string setFlagOnComplete = "";
        [SerializeField] private ChapterObjectiveId advanceObjectiveOnComplete = ChapterObjectiveId.None;

        [Header("Scene Transition")]
        [SerializeField] private string targetSceneName = "";
        [SerializeField] private string transitionCaption = "";

        [Header("Visual Marker")]
        [SerializeField] private Transform markerAnchor;
        [SerializeField] private UnityEvent onInteracted;

        private bool _hasBeenUsed;
        private Action _customCallback;

        public float InteractionRadius => interactionRadius;

        public string PromptText
        {
            get
            {
                if (!string.IsNullOrEmpty(requiredFlag) && GameManager.Instance != null && !GameManager.Instance.HasFlag(requiredFlag))
                {
                    return $"{promptLabel} (Locked)";
                }
                return promptLabel;
            }
        }

        public bool CanInteract => !(singleUse && _hasBeenUsed);

        public Vector3 MarkerPosition => markerAnchor != null ? markerAnchor.position : transform.position + Vector3.up * 1.1f;

        public void ConfigureInspect(string label, string speaker, string[] lines, string completionFlag = "", ChapterObjectiveId nextObjective = ChapterObjectiveId.None, bool oneShot = false)
        {
            promptLabel = label;
            actionType = InteractionActionType.InspectDialogue;
            inlineSpeaker = speaker;
            inlineLines = lines;
            setFlagOnComplete = completionFlag;
            advanceObjectiveOnComplete = nextObjective;
            singleUse = oneShot;
        }

        public void ConfigureDialogue(string label, DialogueData data, Action onDone = null)
        {
            promptLabel = label;
            actionType = InteractionActionType.NpcDialogue;
            dialogueAsset = data;
            _customCallback = onDone;
        }

        public void ConfigureTransition(string label, string sceneName, string caption, string reqFlag = "", string blockedMsg = "")
        {
            promptLabel = label;
            actionType = InteractionActionType.SceneTransition;
            targetSceneName = sceneName;
            transitionCaption = caption;
            requiredFlag = reqFlag;
            blockedMessage = blockedMsg;
        }

        public void ConfigureCustom(string label, Action callback, string reqFlag = "", string blockedMsg = "")
        {
            promptLabel = label;
            actionType = InteractionActionType.CustomEvent;
            _customCallback = callback;
            requiredFlag = reqFlag;
            blockedMessage = blockedMsg;
        }

        public void Interact(GameObject interactor)
        {
            if (!CanInteract) return;

            var gm = GameManager.EnsureInstance();
            if (!string.IsNullOrEmpty(requiredFlag) && !gm.HasFlag(requiredFlag))
            {
                var blockedData = ScriptableObject.CreateInstance<DialogueData>();
                blockedData.lines.Add(new DialogueLine
                {
                    speakerName = "Aris",
                    text = string.IsNullOrEmpty(blockedMessage) ? "I need to finish what I came here for first." : blockedMessage
                });
                DialogueManager.EnsureInstance().StartDialogue(blockedData);
                return;
            }

            if (singleUse) _hasBeenUsed = true;
            AudioManager.EnsureInstance().PlaySfx("ui_click", 0.6f);

            switch (actionType)
            {
                case InteractionActionType.InspectDialogue:
                case InteractionActionType.NpcDialogue:
                    TriggerDialogue();
                    break;

                case InteractionActionType.SceneTransition:
                    if (!string.IsNullOrEmpty(setFlagOnComplete)) gm.SetFlag(setFlagOnComplete);
                    if (advanceObjectiveOnComplete != ChapterObjectiveId.None)
                    {
                        MissionManager.EnsureInstance().SetObjective(advanceObjectiveOnComplete);
                    }
                    SceneTransitionManager.EnsureInstance().TransitionToScene(targetSceneName, 1.1f, transitionCaption);
                    break;

                case InteractionActionType.CustomEvent:
                    onInteracted?.Invoke();
                    _customCallback?.Invoke();
                    break;
            }
        }

        private void TriggerDialogue()
        {
            DialogueData dataToPlay = dialogueAsset;
            if (dataToPlay == null && inlineLines != null && inlineLines.Length > 0)
            {
                dataToPlay = ScriptableObject.CreateInstance<DialogueData>();
                dataToPlay.completionFlag = setFlagOnComplete;
                dataToPlay.setObjectiveOnComplete = advanceObjectiveOnComplete;
                foreach (string lineText in inlineLines)
                {
                    dataToPlay.lines.Add(new DialogueLine
                    {
                        speakerName = inlineSpeaker,
                        text = lineText
                    });
                }
            }

            DialogueManager.EnsureInstance().StartDialogue(dataToPlay, () =>
            {
                if (!string.IsNullOrEmpty(setFlagOnComplete))
                {
                    GameManager.EnsureInstance().SetFlag(setFlagOnComplete);
                }
                if (advanceObjectiveOnComplete != ChapterObjectiveId.None)
                {
                    MissionManager.EnsureInstance().SetObjective(advanceObjectiveOnComplete);
                }
                onInteracted?.Invoke();
                _customCallback?.Invoke();
            });
        }
    }
}
