using UnityEngine;
using UnityEngine.UI;
using ParadoxMarket.Core;

namespace ParadoxMarket.UI
{
    /// <summary>
    /// Minimalist Main Menu controller with New Game, Continue, Settings, and Exit.
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        private GameObject _mainPanel;
        private GameObject _settingsPanel;
        private Slider _masterSlider;
        private Slider _musicSlider;
        private Slider _sfxSlider;
        private Slider _sensSlider;
        private Toggle _aiToggle;

        private Transform _orbitCam;

        private void Start()
        {
            GameManager.EnsureInstance().SetPhase(GamePhase.MainMenu);
            AudioManager.EnsureInstance().PlayMusic("earth_melancholy", 1.5f);
            _orbitCam = UnityEngine.Camera.main != null ? UnityEngine.Camera.main.transform : null;
            BuildMenuUI();
        }

        private void Update()
        {
            if (_orbitCam != null)
            {
                _orbitCam.RotateAround(Vector3.zero, Vector3.up, 4.5f * Time.deltaTime);
                _orbitCam.LookAt(new Vector3(0f, 1.2f, 0f));
            }
        }

        private void BuildMenuUI()
        {
            var canvasGo = new GameObject("MainMenuCanvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            canvasGo.AddComponent<GraphicRaycaster>();

            _mainPanel = new GameObject("MainPanel");
            _mainPanel.transform.SetParent(canvasGo.transform, false);
            var mRect = _mainPanel.AddComponent<RectTransform>();
            mRect.anchorMin = Vector2.zero;
            mRect.anchorMax = Vector2.one;
            mRect.offsetMin = Vector2.zero;
            mRect.offsetMax = Vector2.zero;

            CreateText(_mainPanel.transform, "Title", "THE PARADOX MARKET", new Vector2(0f, 210f), new Vector2(1100f, 80f), 58, new Color(0.95f, 0.83f, 0.50f));
            CreateText(_mainPanel.transform, "Tagline", "Every universe has something to offer. Every opportunity has a price.", new Vector2(0f, 150f), new Vector2(1000f, 36f), 20, new Color(0.76f, 0.82f, 0.90f));

            CreateButton(_mainPanel.transform, "NEW GAME", new Vector2(0f, 40f), () =>
            {
                AudioManager.EnsureInstance().PlaySfx("ui_click");
                GameManager.EnsureInstance().StartNewGame();
            });

            var contBtn = CreateButton(_mainPanel.transform, "CONTINUE", new Vector2(0f, -26f), () =>
            {
                AudioManager.EnsureInstance().PlaySfx("ui_click");
                GameManager.EnsureInstance().ContinueSavedGame();
            });
            contBtn.interactable = SaveSystem.HasSaveFile();

            CreateButton(_mainPanel.transform, "SETTINGS", new Vector2(0f, -92f), () =>
            {
                AudioManager.EnsureInstance().PlaySfx("ui_click");
                _mainPanel.SetActive(false);
                _settingsPanel.SetActive(true);
            });

            CreateButton(_mainPanel.transform, "EXIT", new Vector2(0f, -158f), () =>
            {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
            });

            CreateText(_mainPanel.transform, "ChapterNote", "CHAPTER I PROTOTYPE  |  WASD Move  •  Shift Run  •  Mouse Look  •  E Interact", new Vector2(0f, -440f), new Vector2(1100f, 30f), 15, new Color(0.55f, 0.60f, 0.68f));

            BuildSettingsPanel(canvasGo.transform);
        }

        private void BuildSettingsPanel(Transform parent)
        {
            _settingsPanel = new GameObject("SettingsPanel");
            _settingsPanel.transform.SetParent(parent, false);
            var bg = _settingsPanel.AddComponent<Image>();
            bg.color = new Color(0.03f, 0.04f, 0.07f, 0.92f);
            var rect = _settingsPanel.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(680f, 520f);

            var s = GameManager.EnsureInstance().Settings;
            CreateText(_settingsPanel.transform, "Hdr", "SETTINGS", new Vector2(0f, 205f), new Vector2(400f, 44f), 32, new Color(0.95f, 0.83f, 0.50f));

            _masterSlider = CreateSlider(_settingsPanel.transform, "Master Volume", 0f, 1f, s.masterVolume, new Vector2(0f, 120f));
            _musicSlider = CreateSlider(_settingsPanel.transform, "Music Volume", 0f, 1f, s.musicVolume, new Vector2(0f, 55f));
            _sfxSlider = CreateSlider(_settingsPanel.transform, "SFX Volume", 0f, 1f, s.sfxVolume, new Vector2(0f, -10f));
            _sensSlider = CreateSlider(_settingsPanel.transform, "Camera Sensitivity", 0.5f, 6f, s.mouseSensitivity, new Vector2(0f, -75f));

            // Optional AI Toggle
            var togGo = new GameObject("AiToggle");
            togGo.transform.SetParent(_settingsPanel.transform, false);
            var tRect = togGo.AddComponent<RectTransform>();
            tRect.sizeDelta = new Vector2(420f, 32f);
            tRect.anchoredPosition = new Vector2(0f, -140f);
            var box = new GameObject("Box");
            box.transform.SetParent(togGo.transform, false);
            var bRect = box.AddComponent<RectTransform>();
            bRect.sizeDelta = new Vector2(24f, 24f);
            bRect.anchoredPosition = new Vector2(-180f, 0f);
            var bImg = box.AddComponent<Image>();
            bImg.color = new Color(0.20f, 0.28f, 0.38f);
            var check = new GameObject("Check");
            check.transform.SetParent(box.transform, false);
            var cRect = check.AddComponent<RectTransform>();
            cRect.sizeDelta = new Vector2(14f, 14f);
            var cImg = check.AddComponent<Image>();
            cImg.color = new Color(0.45f, 0.88f, 1f);
            _aiToggle = togGo.AddComponent<Toggle>();
            _aiToggle.targetGraphic = bImg;
            _aiToggle.graphic = cImg;
            _aiToggle.isOn = s.optionalAiEnabled;
            CreateText(togGo.transform, "Lbl", "Optional Local LLM Dialogue Enrichment", new Vector2(25f, 0f), new Vector2(360f, 30f), 16, Color.white);

            CreateButton(_settingsPanel.transform, "SAVE & BACK", new Vector2(0f, -210f), () =>
            {
                var updated = GameManager.EnsureInstance().Settings;
                updated.masterVolume = _masterSlider.value;
                updated.musicVolume = _musicSlider.value;
                updated.sfxVolume = _sfxSlider.value;
                updated.mouseSensitivity = _sensSlider.value;
                updated.optionalAiEnabled = _aiToggle.isOn;
                GameManager.EnsureInstance().UpdateSettings(updated);
                AudioManager.EnsureInstance().PlaySfx("ui_click");
                _settingsPanel.SetActive(false);
                _mainPanel.SetActive(true);
            });

            _settingsPanel.SetActive(false);
        }

        private static Text CreateText(Transform parent, string name, string content, Vector2 pos, Vector2 size, int fontSize, Color color)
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
            txt.alignment = TextAnchor.MiddleCenter;
            return txt;
        }

        private static Button CreateButton(Transform parent, string label, Vector2 pos, UnityEngine.Events.UnityAction onClick)
        {
            var go = new GameObject(label);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(320f, 50f);
            rect.anchoredPosition = pos;
            var img = go.AddComponent<Image>();
            img.color = new Color(0.09f, 0.13f, 0.20f, 0.88f);
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(onClick);
            CreateText(go.transform, "Label", label, Vector2.zero, new Vector2(300f, 44f), 20, new Color(0.92f, 0.94f, 0.98f));
            return btn;
        }

        private static Slider CreateSlider(Transform parent, string label, float min, float max, float val, Vector2 pos)
        {
            var row = new GameObject(label);
            row.transform.SetParent(parent, false);
            var rect = row.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(540f, 36f);
            rect.anchoredPosition = pos;

            var lbl = CreateText(row.transform, "Lbl", label, new Vector2(-150f, 0f), new Vector2(210f, 30f), 17, Color.white);
            lbl.alignment = TextAnchor.MiddleLeft;

            var sGo = new GameObject("Slider");
            sGo.transform.SetParent(row.transform, false);
            var sRect = sGo.AddComponent<RectTransform>();
            sRect.sizeDelta = new Vector2(280f, 22f);
            sRect.anchoredPosition = new Vector2(110f, 0f);
            var bg = sGo.AddComponent<Image>();
            bg.color = new Color(0.16f, 0.20f, 0.28f);

            var handle = new GameObject("Handle");
            handle.transform.SetParent(sGo.transform, false);
            var hRect = handle.AddComponent<RectTransform>();
            hRect.sizeDelta = new Vector2(20f, 26f);
            var hImg = handle.AddComponent<Image>();
            hImg.color = new Color(0.95f, 0.83f, 0.50f);

            var slider = sGo.AddComponent<Slider>();
            slider.minValue = min;
            slider.maxValue = max;
            slider.value = val;
            slider.targetGraphic = hImg;
            slider.handleRect = hRect;
            return slider;
        }
    }
}
