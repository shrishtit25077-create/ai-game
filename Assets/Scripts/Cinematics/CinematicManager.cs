using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using ParadoxMarket.Core;

namespace ParadoxMarket.Cinematics
{
    /// <summary>
    /// Manages cinematic widescreen letterbox bars and subtitle banners during scripted sequences.
    /// </summary>
    public class CinematicManager : MonoBehaviour
    {
        public static CinematicManager Instance { get; private set; }

        private RectTransform _topBar;
        private RectTransform _bottomBar;
        private Text _cinematicSubtitle;
        private GameObject _subtitleBg;

        public static CinematicManager EnsureInstance()
        {
            if (Instance != null) return Instance;
            var go = new GameObject("CinematicManager");
            Instance = go.AddComponent<CinematicManager>();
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
            BuildLetterboxUI();
        }

        private void BuildLetterboxUI()
        {
            if (_topBar != null) return;

            var canvasGo = new GameObject("CinematicCanvas");
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 15;

            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            _topBar = CreateBar(canvasGo.transform, "TopBar", true);
            _bottomBar = CreateBar(canvasGo.transform, "BottomBar", false);

            _subtitleBg = new GameObject("CinematicSubtitleBg");
            _subtitleBg.transform.SetParent(canvasGo.transform, false);
            var bgRect = _subtitleBg.AddComponent<RectTransform>();
            bgRect.anchorMin = new Vector2(0.5f, 0f);
            bgRect.anchorMax = new Vector2(0.5f, 0f);
            bgRect.sizeDelta = new Vector2(1180f, 70f);
            bgRect.anchoredPosition = new Vector2(0f, 118f);
            var img = _subtitleBg.AddComponent<Image>();
            img.color = new Color(0f, 0f, 0f, 0.55f);

            var txtGo = new GameObject("SubtitleText");
            txtGo.transform.SetParent(_subtitleBg.transform, false);
            var txtRect = txtGo.AddComponent<RectTransform>();
            txtRect.anchorMin = Vector2.zero;
            txtRect.anchorMax = Vector2.one;
            txtRect.offsetMin = new Vector2(20f, 4f);
            txtRect.offsetMax = new Vector2(-20f, -4f);

            _cinematicSubtitle = txtGo.AddComponent<Text>();
            _cinematicSubtitle.font = InputHelper.GetDefaultFont();
            _cinematicSubtitle.fontSize = 24;
            _cinematicSubtitle.alignment = TextAnchor.MiddleCenter;
            _cinematicSubtitle.color = new Color(0.96f, 0.94f, 0.88f);
            _subtitleBg.SetActive(false);
        }

        private static RectTransform CreateBar(Transform parent, string name, bool isTop)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, isTop ? 1f : 0f);
            rect.anchorMax = new Vector2(1f, isTop ? 1f : 0f);
            rect.pivot = new Vector2(0.5f, isTop ? 1f : 0f);
            rect.sizeDelta = new Vector2(0f, 0f);
            var img = go.AddComponent<Image>();
            img.color = Color.black;
            img.raycastTarget = false;
            return rect;
        }

        public void SetLetterbox(bool active, float duration = 0.6f)
        {
            BuildLetterboxUI();
            StopAllCoroutines();
            StartCoroutine(AnimateBars(active ? 92f : 0f, duration));
        }

        public void ShowCinematicLine(string speaker, string text)
        {
            BuildLetterboxUI();
            if (string.IsNullOrEmpty(text))
            {
                _subtitleBg.SetActive(false);
                return;
            }
            _subtitleBg.SetActive(true);
            _cinematicSubtitle.text = string.IsNullOrEmpty(speaker)
                ? text
                : $"<color=#F2CA74>{speaker.ToUpperInvariant()}:</color> {text}";
        }

        public void HideCinematicLine()
        {
            if (_subtitleBg != null) _subtitleBg.SetActive(false);
        }

        private IEnumerator AnimateBars(float targetHeight, float duration)
        {
            float startHeight = _topBar.sizeDelta.y;
            float elapsed = 0f;
            float safe = Mathf.Max(0.05f, duration);
            while (elapsed < safe)
            {
                elapsed += Time.unscaledDeltaTime;
                float h = Mathf.Lerp(startHeight, targetHeight, Mathf.Clamp01(elapsed / safe));
                _topBar.sizeDelta = new Vector2(0f, h);
                _bottomBar.sizeDelta = new Vector2(0f, h);
                yield return null;
            }
            _topBar.sizeDelta = new Vector2(0f, targetHeight);
            _bottomBar.sizeDelta = new Vector2(0f, targetHeight);
        }
    }
}
