using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ParadoxMarket.Core;
using ParadoxMarket.Dialogue;
using ParadoxMarket.Interaction;
using ParadoxMarket.Missions;

namespace ParadoxMarket.UI
{
    /// <summary>
    /// Minimalist sci-fi HUD handling mission objectives, interaction markers, subtitles, dialogue, and pause menu.
    /// </summary>
    public class HUDController : MonoBehaviour
    {
        public static HUDController Instance { get; private set; }

        private GameObject _hudRoot;
        private Text _missionTitleText;
        private Text _missionDescText;

        private GameObject _promptPanel;
        private Text _promptText;
        private RectTransform _worldMarkerRect;

        private GameObject _dialoguePanel;
        private Text _speakerText;
        private Text _dialogueBodyText;
        private Text _continueHintText;
        private readonly List<Button> _choiceButtons = new List<Button>();
        private readonly List<Text> _choiceTexts = new List<Text>();

        private GameObject _pausePanel;

        public static HUDController EnsureInstance()
        {
            if (Instance != null) return Instance;
            var go = new GameObject("HUDController");
            Instance = go.AddComponent<HUDController>();
            return Instance;
        }

        private void Awake()
        {
            Instance = this;
            BuildHUD();
        }

        private void OnEnable()
        {
            var mm = MissionManager.EnsureInstance();
            mm.OnObjectiveUpdated += HandleObjectiveUpdated;

            var dm = DialogueManager.EnsureInstance();
            dm.OnLineDisplayed += HandleDialogueLine;
            dm.OnChoicesPresented += HandleDialogueChoices;
            dm.OnDialogueEnded += HandleDialogueEnded;

            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnPhaseChanged += HandlePhaseChanged;
            }
        }

        private void OnDisable()
        {
            if (MissionManager.Instance != null) MissionManager.Instance.OnObjectiveUpdated -= HandleObjectiveUpdated;
            if (DialogueManager.Instance != null)
            {
                DialogueManager.Instance.OnLineDisplayed -= HandleDialogueLine;
                DialogueManager.Instance.OnChoicesPresented -= HandleDialogueChoices;
                DialogueManager.Instance.OnDialogueEnded -= HandleDialogueEnded;
            }
            if (GameManager.Instance != null) GameManager.Instance.OnPhaseChanged -= HandlePhaseChanged;
        }

        private void Start()
        {
            var step = MissionManager.EnsureInstance().GetCurrentStep();
            if (step != null) HandleObjectiveUpdated(step);
        }

        private void BuildHUD()
        {
            if (_hudRoot != null) return;

            var canvasGo = new GameObject("GameHUDCanvas");
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 20;

            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            canvasGo.AddComponent<GraphicRaycaster>();
            _hudRoot = canvasGo;

            // Top-left minimal objective panel
            var objBox = CreatePanel(canvasGo.transform, "ObjectiveBox", new Vector2(440f, 88f), new Color(0.04f, 0.05f, 0.08f, 0.58f));
            var objRect = objBox.GetComponent<RectTransform>();
            objRect.anchorMin = new Vector2(0f, 1f);
            objRect.anchorMax = new Vector2(0f, 1f);
            objRect.pivot = new Vector2(0f, 1f);
            objRect.anchoredPosition = new Vector2(28f, -28f);

            _missionTitleText = CreateText(objBox.transform, "MissionTitle", "THE LAST HARVEST", new Vector2(16f, -10f), new Vector2(410f, 26f), 14, new Color(0.92f, 0.78f, 0.42f), TextAnchor.MiddleLeft);
            _missionDescText = CreateText(objBox.transform, "MissionDesc", "Explore the homestead.", new Vector2(16f, -38f), new Vector2(410f, 44f), 16, new Color(0.92f, 0.94f, 0.97f), TextAnchor.UpperLeft);

            // World-space interaction diamond marker
            var markerGo = CreatePanel(canvasGo.transform, "WorldMarker", new Vector2(14f, 14f), new Color(0.95f, 0.82f, 0.44f, 0.85f));
            _worldMarkerRect = markerGo.GetComponent<RectTransform>();
            _worldMarkerRect.localRotation = Quaternion.Euler(0f, 0f, 45f);
            markerGo.SetActive(false);

            // Interaction Prompt
            _promptPanel = CreatePanel(canvasGo.transform, "InteractPrompt", new Vector2(420f, 44f), new Color(0.04f, 0.05f, 0.08f, 0.78f));
            var pRect = _promptPanel.GetComponent<RectTransform>();
            pRect.anchorMin = new Vector2(0.5f, 0.16f);
            pRect.anchorMax = new Vector2(0.5f, 0.16f);
            pRect.anchoredPosition = Vector2.zero;
            _promptText = CreateText(_promptPanel.transform, "PromptTxt", "[E] Inspect", Vector2.zero, new Vector2(400f, 40f), 18, new Color(0.96f, 0.92f, 0.76f), TextAnchor.MiddleCenter);
            _promptPanel.SetActive(false);

            // Dialogue / Subtitle Box
            _dialoguePanel = CreatePanel(canvasGo.transform, "DialogueBox", new Vector2(1060f, 210f), new Color(0.02f, 0.03f, 0.05f, 0.84f));
            var dRect = _dialoguePanel.GetComponent<RectTransform>();
            dRect.anchorMin = new Vector2(0.5f, 0f);
            dRect.anchorMax = new Vector2(0.5f, 0f);
            dRect.pivot = new Vector2(0.5f, 0f);
            dRect.anchoredPosition = new Vector2(0f, 34f);

            _speakerText = CreateText(_dialoguePanel.transform, "Speaker", "ARIS", new Vector2(0f, 74f), new Vector2(980f, 30f), 18, new Color(0.94f, 0.79f, 0.42f), TextAnchor.MiddleLeft);
            _dialogueBodyText = CreateText(_dialoguePanel.transform, "Body", "", new Vector2(0f, 22f), new Vector2(980f, 76f), 22, Color.white, TextAnchor.UpperLeft);
            _continueHintText = CreateText(_dialoguePanel.transform, "Hint", "[SPACE / CLICK] Continue", new Vector2(0f, -82f), new Vector2(980f, 24f), 14, new Color(0.68f, 0.74f, 0.82f), TextAnchor.MiddleRight);

            for (int i = 0; i < 3; i++)
            {
                int idx = i;
                var btnGo = CreatePanel(_dialoguePanel.transform, $"Choice_{i}", new Vector2(980f, 34f), new Color(0.11f, 0.15f, 0.24f, 0.95f));
                btnGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -20f - i * 38f);
                var btn = btnGo.AddComponent<Button>();
                btn.targetGraphic = btnGo.GetComponent<Image>();
                btn.onClick.AddListener(() => DialogueManager.EnsureInstance().SelectChoice(idx));
                var txt = CreateText(btnGo.transform, "Text", "", Vector2.zero, new Vector2(950f, 30f), 17, new Color(0.86f, 0.94f, 1f), TextAnchor.MiddleLeft);
                btnGo.SetActive(false);
                _choiceButtons.Add(btn);
                _choiceTexts.Add(txt);
            }
            _dialoguePanel.SetActive(false);

            // Pause Panel
            _pausePanel = CreatePanel(canvasGo.transform, "PausePanel", new Vector2(420f, 300f), new Color(0.03f, 0.04f, 0.07f, 0.94f));
            CreateText(_pausePanel.transform, "PauseTitle", "PAUSED", new Vector2(0f, 95f), new Vector2(360f, 40f), 28, new Color(0.94f, 0.82f, 0.48f), TextAnchor.MiddleCenter);
            var resumeBtn = CreateMenuButton(_pausePanel.transform, "RESUME", new Vector2(0f, 15f), () => GameManager.EnsureInstance().SetPhase(GamePhase.Exploration));
            var menuBtn = CreateMenuButton(_pausePanel.transform, "SAVE & MAIN MENU", new Vector2(0f, -55f), () =>
            {
                GameManager.EnsureInstance().SaveCurrentProgress();
                GameManager.EnsureInstance().ReturnToMainMenu();
            });
            _pausePanel.SetActive(false);
        }

        private void Update()
        {
            UpdateInteractionPrompt();
        }

        private void UpdateInteractionPrompt()
        {
            if (_promptPanel == null) return;

            var im = InteractionManager.Instance;
            bool show = im != null && im.CurrentTarget != null && GameManager.Instance != null && GameManager.Instance.CurrentPhase == GamePhase.Exploration;

            _promptPanel.SetActive(show);
            if (show)
            {
                _promptText.text = $"[E] {im.CurrentTarget.PromptText}";
                if (UnityEngine.Camera.main != null && _worldMarkerRect != null)
                {
                    Vector3 screenPos = UnityEngine.Camera.main.WorldToScreenPoint(im.CurrentTarget.MarkerPosition);
                    if (screenPos.z > 0f)
                    {
                        _worldMarkerRect.gameObject.SetActive(true);
                        _worldMarkerRect.position = screenPos;
                    }
                    else
                    {
                        _worldMarkerRect.gameObject.SetActive(false);
                    }
                }
            }
            else if (_worldMarkerRect != null)
            {
                _worldMarkerRect.gameObject.SetActive(false);
            }
        }

        private void HandleObjectiveUpdated(MissionStep step)
        {
            if (step == null || _missionTitleText == null) return;
            _missionTitleText.text = step.title;
            _missionDescText.text = step.description;
        }

        private void HandleDialogueLine(DialogueLine line, string text)
        {
            if (_dialoguePanel == null || line == null) return;
            _dialoguePanel.SetActive(true);
            _speakerText.text = string.IsNullOrEmpty(line.speakerName) ? "NARRATION" : line.speakerName.ToUpperInvariant();
            _dialogueBodyText.text = text;
            _continueHintText.gameObject.SetActive(line.choices == null || line.choices.Count == 0);
        }

        private void HandleDialogueChoices(List<DialogueChoice> choices)
        {
            for (int i = 0; i < _choiceButtons.Count; i++)
            {
                if (choices != null && i < choices.Count)
                {
                    _choiceButtons[i].gameObject.SetActive(true);
                    _choiceTexts[i].text = $"[{i + 1}] {choices[i].choiceText}";
                }
                else
                {
                    _choiceButtons[i].gameObject.SetActive(false);
                }
            }
        }

        private void HandleDialogueEnded()
        {
            if (_dialoguePanel != null) _dialoguePanel.SetActive(false);
        }

        private void HandlePhaseChanged(GamePhase phase)
        {
            if (_pausePanel != null) _pausePanel.SetActive(phase == GamePhase.Paused);
            if (_hudRoot != null) _hudRoot.SetActive(phase != GamePhase.MainMenu);
        }

        private static GameObject CreatePanel(Transform parent, string name, Vector2 size, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.sizeDelta = size;
            var img = go.AddComponent<Image>();
            img.color = color;
            return go;
        }

        private static Text CreateText(Transform parent, string name, string content, Vector2 pos, Vector2 size, int fontSize, Color color, TextAnchor align)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.sizeDelta = size;
            rect.anchoredPosition = pos;
            var txt = go.AddComponent<Text>();
            txt.font = InputHelper.GetDefaultFont();
            txt.text = content;
            txt.fontSize = fontSize;
            txt.color = color;
            txt.alignment = align;
            txt.horizontalOverflow = HorizontalWrapMode.Wrap;
            txt.verticalOverflow = VerticalWrapMode.Overflow;
            return txt;
        }

        private static Button CreateMenuButton(Transform parent, string label, Vector2 pos, UnityEngine.Events.UnityAction onClick)
        {
            var panel = CreatePanel(parent, label, new Vector2(300f, 48f), new Color(0.14f, 0.19f, 0.28f));
            panel.GetComponent<RectTransform>().anchoredPosition = pos;
            var btn = panel.AddComponent<Button>();
            btn.targetGraphic = panel.GetComponent<Image>();
            btn.onClick.AddListener(onClick);
            CreateText(panel.transform, "Txt", label, Vector2.zero, new Vector2(280f, 44f), 18, Color.white, TextAnchor.MiddleCenter);
            return btn;
        }
    }
}
