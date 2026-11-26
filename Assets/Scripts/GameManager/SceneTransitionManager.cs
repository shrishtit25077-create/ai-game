using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ParadoxMarket.Core
{
    /// <summary>
    /// Smoothly fades between scenes with optional centered cinematic caption cards.
    /// </summary>
    public class SceneTransitionManager : MonoBehaviour
    {
        public static SceneTransitionManager Instance { get; private set; }

        private CanvasGroup _fadeGroup;
        private Text _cardTitleText;
        private Text _cardSubtitleText;
        private bool _isTransitioning;

        public bool IsTransitioning => _isTransitioning;

        public static SceneTransitionManager EnsureInstance()
        {
            if (Instance != null) return Instance;
            var go = new GameObject("SceneTransitionManager");
            Instance = go.AddComponent<SceneTransitionManager>();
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
            BuildOverlayUI();
        }

        private void BuildOverlayUI()
        {
            if (_fadeGroup != null) return;

            var canvasGo = new GameObject("FadeOverlayCanvas");
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 999;

            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            var panelGo = new GameObject("BlackPanel");
            panelGo.transform.SetParent(canvasGo.transform, false);
            var rect = panelGo.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            var img = panelGo.AddComponent<Image>();
            img.color = Color.black;
            img.raycastTarget = false;

            _fadeGroup = panelGo.AddComponent<CanvasGroup>();
            _fadeGroup.alpha = 0f;
            _fadeGroup.blocksRaycasts = false;

            // Title card text (used for chapter cards and ending title)
            _cardTitleText = CreateCardText(panelGo.transform, "CardTitle", new Vector2(0f, 36f), 46, new Color(0.95f, 0.85f, 0.58f, 1f));
            _cardSubtitleText = CreateCardText(panelGo.transform, "CardSubtitle", new Vector2(0f, -24f), 22, new Color(0.84f, 0.88f, 0.94f, 0.9f));
            ClearCardText();
        }

        private Text CreateCardText(Transform parent, string name, Vector2 anchoredPos, int fontSize, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(1200f, 90f);
            rect.anchoredPosition = anchoredPos;

            var txt = go.AddComponent<Text>();
            txt.font = InputHelper.GetDefaultFont();
            txt.fontSize = fontSize;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.color = color;
            txt.raycastTarget = false;
            return txt;
        }

        public void SetCardText(string title, string subtitle = "")
        {
            BuildOverlayUI();
            _cardTitleText.text = title ?? "";
            _cardSubtitleText.text = subtitle ?? "";
        }

        public void ClearCardText()
        {
            if (_cardTitleText != null) _cardTitleText.text = "";
            if (_cardSubtitleText != null) _cardSubtitleText.text = "";
        }

        public void TransitionToScene(string sceneName, float fadeDuration = 1.0f, string transitionCaption = "")
        {
            if (_isTransitioning) return;
            StartCoroutine(TransitionRoutine(sceneName, fadeDuration, transitionCaption));
        }

        public IEnumerator FadeToBlack(float duration, string title = "", string subtitle = "")
        {
            BuildOverlayUI();
            SetCardText(title, subtitle);
            _fadeGroup.blocksRaycasts = true;
            yield return FadeRoutine(_fadeGroup.alpha, 1f, duration);
        }

        public IEnumerator FadeFromBlack(float duration)
        {
            BuildOverlayUI();
            yield return FadeRoutine(_fadeGroup.alpha, 0f, duration);
            ClearCardText();
            _fadeGroup.blocksRaycasts = false;
        }

        private IEnumerator TransitionRoutine(string sceneName, float duration, string caption)
        {
            _isTransitioning = true;
            BuildOverlayUI();
            _fadeGroup.blocksRaycasts = true;
            SetCardText(caption, "");

            yield return FadeRoutine(0f, 1f, duration);

            AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
            while (op != null && !op.isDone)
            {
                yield return null;
            }

            yield return new WaitForSecondsRealtime(0.25f);
            ClearCardText();
            yield return FadeRoutine(1f, 0f, duration);
            _fadeGroup.blocksRaycasts = false;
            _isTransitioning = false;
        }

        private IEnumerator FadeRoutine(float from, float to, float duration)
        {
            float elapsed = 0f;
            float safeDur = Mathf.Max(0.05f, duration);
            while (elapsed < safeDur)
            {
                elapsed += Time.unscaledDeltaTime;
                _fadeGroup.alpha = Mathf.Lerp(from, to, Mathf.Clamp01(elapsed / safeDur));
                yield return null;
            }
            _fadeGroup.alpha = to;
        }
    }
}
