using System;
using UnityEngine;
using UnityEngine.UI;
using ParadoxMarket.Core;
using ParadoxMarket.Puzzles;

namespace ParadoxMarket.UI
{
    /// <summary>
    /// Holographic calibration console UI with real-time waveform texture rendering.
    /// </summary>
    public class PuzzleUIController : MonoBehaviour
    {
        private GameObject _rootPanel;
        private RawImage _waveformImage;
        private Texture2D _waveTex;
        private Color32[] _pixels;
        private const int TexW = 512;
        private const int TexH = 180;

        private Slider _freqSlider;
        private Slider _phaseSlider;
        private Slider _gainSlider;
        private Text _freqValText;
        private Text _phaseValText;
        private Text _gainValText;
        private Text _resonanceText;
        private Image _resonanceFill;
        private Button _activateButton;
        private Text _activateBtnText;

        private GravitationalPuzzleController _controller;
        private Action _onClose;
        private float _animTime;

        private void BuildUI()
        {
            if (_rootPanel != null) return;

            var canvasGo = new GameObject("PuzzleCanvas");
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 50;

            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            canvasGo.AddComponent<GraphicRaycaster>();

            _rootPanel = CreatePanel(canvasGo.transform, "ConsolePanel", new Vector2(860f, 640f), new Color(0.03f, 0.06f, 0.11f, 0.88f));

            CreateLabel(_rootPanel.transform, "Title", "GRAVITATIONAL ARRAY CALIBRATION", new Vector2(0f, 275f), 26, new Color(0.55f, 0.88f, 1f));
            CreateLabel(_rootPanel.transform, "Subtitle", "Align the array waveform (Cyan) with the cosmic carrier wave (Gold)", new Vector2(0f, 240f), 16, new Color(0.75f, 0.82f, 0.90f));

            // Waveform display
            var waveGo = new GameObject("WaveformDisplay");
            waveGo.transform.SetParent(_rootPanel.transform, false);
            var waveRect = waveGo.AddComponent<RectTransform>();
            waveRect.sizeDelta = new Vector2(760f, 180f);
            waveRect.anchoredPosition = new Vector2(0f, 125f);
            _waveformImage = waveGo.AddComponent<RawImage>();

            _waveTex = new Texture2D(TexW, TexH, TextureFormat.RGBA32, false);
            _waveTex.wrapMode = TextureWrapMode.Clamp;
            _pixels = new Color32[TexW * TexH];
            _waveformImage.texture = _waveTex;

            // Sliders
            _freqSlider = CreateSliderRow(_rootPanel.transform, "Frequency (Hz)", 10f, 70f, -15f, out _freqValText);
            _phaseSlider = CreateSliderRow(_rootPanel.transform, "Phase Shift (deg)", 0f, 360f, -80f, out _phaseValText);
            _gainSlider = CreateSliderRow(_rootPanel.transform, "Gravitational Gain", 1f, 12f, -145f, out _gainValText);

            _freqSlider.onValueChanged.AddListener(v => { if (_controller != null) _controller.SetFrequency(v); });
            _phaseSlider.onValueChanged.AddListener(v => { if (_controller != null) _controller.SetPhase(v); });
            _gainSlider.onValueChanged.AddListener(v => { if (_controller != null) _controller.SetGain(v); });

            // Resonance Bar
            _resonanceText = CreateLabel(_rootPanel.transform, "ResonanceLabel", "HARMONIC RESONANCE: 0%", new Vector2(0f, -205f), 18, new Color(0.95f, 0.82f, 0.45f));
            var barBg = CreatePanel(_rootPanel.transform, "BarBg", new Vector2(760f, 16f), new Color(0.10f, 0.14f, 0.22f, 1f));
            barBg.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -230f);

            var fillGo = new GameObject("Fill");
            fillGo.transform.SetParent(barBg.transform, false);
            var fillRect = fillGo.AddComponent<RectTransform>();
            fillRect.anchorMin = new Vector2(0f, 0f);
            fillRect.anchorMax = new Vector2(1f, 1f);
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
            _resonanceFill = fillGo.AddComponent<Image>();
            _resonanceFill.color = new Color(0.28f, 0.78f, 0.98f);

            // Buttons
            _activateButton = CreateButton(_rootPanel.transform, "ACTIVATE ANOMALY BRIDGE", new Vector2(-120f, -278f), new Vector2(360f, 46f), new Color(0.15f, 0.45f, 0.60f), out _activateBtnText);
            _activateButton.onClick.AddListener(() => { if (_controller != null) _controller.TryActivateAnomaly(); });

            var closeBtn = CreateButton(_rootPanel.transform, "STEP BACK [ESC]", new Vector2(210f, -278f), new Vector2(220f, 46f), new Color(0.18f, 0.20f, 0.26f), out _);
            closeBtn.onClick.AddListener(() => _onClose?.Invoke());

            _rootPanel.SetActive(false);
        }

        public void Show(GravitationalPuzzleController controller, Action onClose)
        {
            BuildUI();
            _controller = controller;
            _onClose = onClose;

            _freqSlider.SetValueWithoutNotify(controller.Frequency);
            _phaseSlider.SetValueWithoutNotify(controller.Phase);
            _gainSlider.SetValueWithoutNotify(controller.Gain);

            _rootPanel.SetActive(true);
            RefreshLabelsAndButton();
        }

        public void Hide()
        {
            if (_rootPanel != null) _rootPanel.SetActive(false);
        }

        private void Update()
        {
            if (_rootPanel == null || !_rootPanel.activeSelf || _controller == null) return;

            if (InputHelper.WasPausePressed())
            {
                _onClose?.Invoke();
                return;
            }

            _animTime += Time.deltaTime * 2.5f;
            RefreshLabelsAndButton();
            RedrawWaveform();
        }

        private void RefreshLabelsAndButton()
        {
            _freqValText.text = $"{_controller.Frequency:F1} Hz";
            _phaseValText.text = $"{_controller.Phase:F0}°";
            _gainValText.text = $"{_controller.Gain:F1} G";

            int pct = Mathf.RoundToInt(_controller.Resonance * 100f);
            _resonanceText.text = _controller.IsAligned
                ? $"HARMONIC RESONANCE: {pct}% — SIGNAL LOCK READY"
                : $"HARMONIC RESONANCE: {pct}%";

            _resonanceFill.rectTransform.anchorMax = new Vector2(_controller.Resonance, 1f);
            _resonanceFill.color = _controller.IsAligned ? new Color(0.95f, 0.80f, 0.35f) : new Color(0.28f, 0.78f, 0.98f);

            _activateButton.interactable = _controller.IsAligned;
            _activateBtnText.color = _controller.IsAligned ? Color.white : new Color(0.55f, 0.6f, 0.66f);
        }

        private void RedrawWaveform()
        {
            Color32 bg = new Color32(8, 16, 28, 245);
            Color32 grid = new Color32(22, 42, 64, 255);
            Color32 gold = new Color32(245, 198, 92, 255);
            Color32 cyan = new Color32(78, 218, 255, 255);

            for (int y = 0; y < TexH; y++)
            {
                bool hGrid = (y % 30 == 0);
                for (int x = 0; x < TexW; x++)
                {
                    bool vGrid = (x % 32 == 0);
                    _pixels[y * TexW + x] = (hGrid || vGrid) ? grid : bg;
                }
            }

            float targetFreq = _controller.TargetFrequency * 0.14f;
            float targetPhase = _controller.TargetPhase * Mathf.Deg2Rad;
            float targetAmp = (_controller.TargetGain / 12f) * (TexH * 0.40f);

            float curFreq = _controller.Frequency * 0.14f;
            float curPhase = _controller.Phase * Mathf.Deg2Rad;
            float curAmp = (_controller.Gain / 12f) * (TexH * 0.40f);

            for (int x = 0; x < TexW; x++)
            {
                float u = (float)x / TexW * Mathf.PI * 2f;
                int ty = Mathf.RoundToInt(TexH * 0.5f + Mathf.Sin(u * targetFreq + targetPhase + _animTime) * targetAmp);
                int py = Mathf.RoundToInt(TexH * 0.5f + Mathf.Sin(u * curFreq + curPhase + _animTime) * curAmp);

                DrawThickPixel(x, ty, gold);
                DrawThickPixel(x, py, cyan);
            }

            _waveTex.SetPixels32(_pixels);
            _waveTex.Apply(false);
        }

        private void DrawThickPixel(int x, int y, Color32 c)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                int py = y + dy;
                if (py >= 0 && py < TexH)
                {
                    _pixels[py * TexW + x] = c;
                }
            }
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

        private static Text CreateLabel(Transform parent, string name, string text, Vector2 pos, int size, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(780f, 38f);
            rect.anchoredPosition = pos;
            var txt = go.AddComponent<Text>();
            txt.font = InputHelper.GetDefaultFont();
            txt.text = text;
            txt.fontSize = size;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.color = color;
            return txt;
        }

        private static Slider CreateSliderRow(Transform parent, string label, float min, float max, float yPos, out Text valText)
        {
            var lbl = CreateLabel(parent, label + "_Lbl", label, new Vector2(-240f, yPos), 18, new Color(0.86f, 0.90f, 0.96f));
            lbl.alignment = TextAnchor.MiddleLeft;
            lbl.GetComponent<RectTransform>().sizeDelta = new Vector2(260f, 34f);

            valText = CreateLabel(parent, label + "_Val", "", new Vector2(310f, yPos), 18, new Color(0.55f, 0.88f, 1f));
            valText.alignment = TextAnchor.MiddleRight;
            valText.GetComponent<RectTransform>().sizeDelta = new Vector2(130f, 34f);

            var sliderGo = new GameObject(label + "_Slider");
            sliderGo.transform.SetParent(parent, false);
            var sRect = sliderGo.AddComponent<RectTransform>();
            sRect.sizeDelta = new Vector2(380f, 24f);
            sRect.anchoredPosition = new Vector2(45f, yPos);

            var bg = CreatePanel(sliderGo.transform, "Background", new Vector2(380f, 10f), new Color(0.14f, 0.18f, 0.28f));
            var handleArea = new GameObject("HandleArea");
            handleArea.transform.SetParent(sliderGo.transform, false);
            var haRect = handleArea.AddComponent<RectTransform>();
            haRect.anchorMin = Vector2.zero;
            haRect.anchorMax = Vector2.one;
            haRect.offsetMin = Vector2.zero;
            haRect.offsetMax = Vector2.zero;

            var handle = CreatePanel(handleArea.transform, "Handle", new Vector2(22f, 26f), new Color(0.45f, 0.85f, 1f));
            var slider = sliderGo.AddComponent<Slider>();
            slider.minValue = min;
            slider.maxValue = max;
            slider.targetGraphic = handle.GetComponent<Image>();
            slider.handleRect = handle.GetComponent<RectTransform>();
            return slider;
        }

        private static Button CreateButton(Transform parent, string label, Vector2 pos, Vector2 size, Color bgColor, out Text btnText)
        {
            var go = CreatePanel(parent, label + "_Btn", size, bgColor);
            go.GetComponent<RectTransform>().anchoredPosition = pos;
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = go.GetComponent<Image>();

            var txtGo = new GameObject("Text");
            txtGo.transform.SetParent(go.transform, false);
            var rect = txtGo.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            btnText = txtGo.AddComponent<Text>();
            btnText.font = InputHelper.GetDefaultFont();
            btnText.text = label;
            btnText.fontSize = 18;
            btnText.alignment = TextAnchor.MiddleCenter;
            btnText.color = Color.white;
            return btn;
        }
    }
}
