using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ParadoxMarket.Core
{
    /// <summary>
    /// Centralized audio controller for music crossfades, ambient loops, SFX, and synthesized fallbacks.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        private AudioSource _musicSourceA;
        private AudioSource _musicSourceB;
        private AudioSource _ambientSource;
        private AudioSource _sfxSource;
        private AudioSource _loopSfxSource;

        private bool _usingSourceA = true;
        private float _masterVolume = 0.85f;
        private float _musicVolume = 0.70f;
        private float _sfxVolume = 0.85f;

        private readonly Dictionary<string, AudioClip> _clipCache = new Dictionary<string, AudioClip>();

        public static AudioManager EnsureInstance()
        {
            if (Instance != null) return Instance;
            var go = new GameObject("AudioManager");
            Instance = go.AddComponent<AudioManager>();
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
            InitializeSources();
        }

        private void InitializeSources()
        {
            if (_musicSourceA != null) return;

            _musicSourceA = CreateChildSource("MusicA", true);
            _musicSourceB = CreateChildSource("MusicB", true);
            _ambientSource = CreateChildSource("Ambient", true);
            _sfxSource = CreateChildSource("SFX", false);
            _loopSfxSource = CreateChildSource("LoopSFX", true);

            var registry = Resources.Load<AudioRegistry>("Data/AudioRegistry");
            if (registry != null && registry.clips != null)
            {
                foreach (var entry in registry.clips)
                {
                    if (entry != null && !string.IsNullOrEmpty(entry.key) && entry.clip != null)
                    {
                        _clipCache[entry.key] = entry.clip;
                    }
                }
            }

            ApplySettings(SaveSystem.LoadSettings());
        }

        private AudioSource CreateChildSource(string childName, bool loop)
        {
            var child = new GameObject(childName);
            child.transform.SetParent(transform, false);
            var src = child.AddComponent<AudioSource>();
            src.loop = loop;
            src.playOnAwake = false;
            src.spatialBlend = 0f;
            return src;
        }

        public void ApplySettings(GameSettingsData settings)
        {
            if (settings == null) return;
            _masterVolume = Mathf.Clamp01(settings.masterVolume);
            _musicVolume = Mathf.Clamp01(settings.musicVolume);
            _sfxVolume = Mathf.Clamp01(settings.sfxVolume);

            AudioListener.volume = _masterVolume;
            if (_musicSourceA != null && _musicSourceA.isPlaying)
                _musicSourceA.volume = _musicVolume;
            if (_musicSourceB != null && _musicSourceB.isPlaying)
                _musicSourceB.volume = _musicVolume;
            if (_ambientSource != null)
                _ambientSource.volume = _sfxVolume * 0.45f;
            if (_sfxSource != null)
                _sfxSource.volume = _sfxVolume;
        }

        public void RegisterClip(string key, AudioClip clip)
        {
            if (!string.IsNullOrEmpty(key) && clip != null)
            {
                _clipCache[key] = clip;
            }
        }

        public void PlayMusic(string clipKey, float fadeDuration = 1.8f)
        {
            InitializeSources();
            AudioClip clip = ResolveOrSynthesizeClip(clipKey, isAmbientOrMusic: true);
            if (clip == null) return;

            AudioSource current = _usingSourceA ? _musicSourceA : _musicSourceB;
            if (current.isPlaying && current.clip == clip) return;

            StopAllCoroutines();
            StartCoroutine(CrossfadeMusicRoutine(clip, fadeDuration));
        }

        public void PlayAmbient(string clipKey, float volumeScale = 0.45f)
        {
            InitializeSources();
            AudioClip clip = ResolveOrSynthesizeClip(clipKey, isAmbientOrMusic: true);
            if (clip == null) return;

            if (_ambientSource.isPlaying && _ambientSource.clip == clip) return;
            _ambientSource.clip = clip;
            _ambientSource.volume = _sfxVolume * volumeScale;
            _ambientSource.Play();
        }

        public void StopAmbient()
        {
            if (_ambientSource != null) _ambientSource.Stop();
        }

        public void PlaySfx(string clipKey, float volumeScale = 1f, float pitch = 1f)
        {
            InitializeSources();
            AudioClip clip = ResolveOrSynthesizeClip(clipKey, isAmbientOrMusic: false);
            if (clip == null) return;

            _sfxSource.pitch = pitch;
            _sfxSource.PlayOneShot(clip, Mathf.Clamp01(_sfxVolume * volumeScale));
        }

        public void StartOrUpdateLoopSfx(string clipKey, float volumeScale, float pitch)
        {
            InitializeSources();
            AudioClip clip = ResolveOrSynthesizeClip(clipKey, isAmbientOrMusic: true);
            if (clip == null) return;

            if (_loopSfxSource.clip != clip)
            {
                _loopSfxSource.clip = clip;
            }
            _loopSfxSource.volume = Mathf.Clamp01(_sfxVolume * volumeScale);
            _loopSfxSource.pitch = Mathf.Clamp(pitch, 0.5f, 2.2f);
            if (!_loopSfxSource.isPlaying)
            {
                _loopSfxSource.Play();
            }
        }

        public void StopLoopSfx()
        {
            if (_loopSfxSource != null && _loopSfxSource.isPlaying)
            {
                _loopSfxSource.Stop();
            }
        }

        private IEnumerator CrossfadeMusicRoutine(AudioClip nextClip, float duration)
        {
            AudioSource from = _usingSourceA ? _musicSourceA : _musicSourceB;
            AudioSource to = _usingSourceA ? _musicSourceB : _musicSourceA;
            _usingSourceA = !_usingSourceA;

            to.clip = nextClip;
            to.volume = 0f;
            to.Play();

            float startFrom = from.isPlaying ? from.volume : 0f;
            float elapsed = 0f;
            float safeDuration = Mathf.Max(0.1f, duration);

            while (elapsed < safeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / safeDuration);
                from.volume = Mathf.Lerp(startFrom, 0f, t);
                to.volume = Mathf.Lerp(0f, _musicVolume, t);
                yield return null;
            }

            from.Stop();
            to.volume = _musicVolume;
        }

        private AudioClip ResolveOrSynthesizeClip(string key, bool isAmbientOrMusic)
        {
            if (string.IsNullOrEmpty(key)) return null;
            if (_clipCache.TryGetValue(key, out var cached) && cached != null) return cached;

            // Try Resources path if placed in Resources/Audio
            AudioClip resClip = Resources.Load<AudioClip>("Audio/" + key);
            if (resClip != null)
            {
                _clipCache[key] = resClip;
                return resClip;
            }

            // Deterministic procedural AudioClip fallback so audio never fails
            AudioClip synth = SynthesizeFallbackClip(key, isAmbientOrMusic);
            _clipCache[key] = synth;
            return synth;
        }

        private AudioClip SynthesizeFallbackClip(string key, bool isLoop)
        {
            int sr = 22050;
            float duration = isLoop ? 4.0f : 0.35f;
            float baseFreq = 220f;

            if (key.Contains("earth")) baseFreq = 146.83f;
            else if (key.Contains("facility")) baseFreq = 110f;
            else if (key.Contains("paradox") || key.Contains("formless")) baseFreq = 69.3f;
            else if (key.Contains("wind")) baseFreq = 0f; // noise
            else if (key.Contains("beep")) { baseFreq = 1046.5f; duration = 0.22f; }
            else if (key.Contains("click")) { baseFreq = 880f; duration = 0.12f; }
            else if (key.Contains("lock")) { baseFreq = 659.25f; duration = 0.8f; }
            else if (key.Contains("engine")) { baseFreq = 55f; duration = 3.0f; }
            else if (key.Contains("footstep")) { baseFreq = 95f; duration = 0.18f; }

            int sampleCount = Mathf.Max(256, Mathf.RoundToInt(sr * duration));
            float[] data = new float[sampleCount];
            System.Random rng = new System.Random(key.GetHashCode());
            float lp = 0f;

            for (int i = 0; i < sampleCount; i++)
            {
                float t = (float)i / sr;
                float val;
                if (baseFreq <= 1f || key.Contains("static") || key.Contains("wind"))
                {
                    float w = (float)(rng.NextDouble() * 2.0 - 1.0);
                    lp = lp * 0.92f + w * 0.08f;
                    val = lp * 0.65f;
                }
                else
                {
                    val = 0.3f * Mathf.Sin(2f * Mathf.PI * baseFreq * t)
                        + 0.14f * Mathf.Sin(2f * Mathf.PI * (baseFreq * 1.5f) * t);
                    if (!isLoop)
                    {
                        val *= Mathf.Exp(-t * (6f / duration));
                    }
                }

                if (isLoop)
                {
                    float edge = Mathf.Min(1f, Mathf.Min(i, sampleCount - 1 - i) / (sr * 0.15f));
                    val *= edge;
                }
                data[i] = Mathf.Clamp(val, -0.95f, 0.95f);
            }

            AudioClip clip = AudioClip.Create($"Synth_{key}", sampleCount, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
