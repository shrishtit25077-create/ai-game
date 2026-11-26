using UnityEngine;

namespace ParadoxMarket.Environment
{
    /// <summary>
    /// Animates the concentric containment rings and core glow of the gravitational anomaly in ResearchFacility.
    /// </summary>
    public class AnomalyVisualizer : MonoBehaviour
    {
        private Transform _ringA;
        private Transform _ringB;
        private Transform _ringC;
        private Transform _core;
        private Light _coreLight;

        private float _resonance;
        private bool _activated;

        public void Configure(Transform ringA, Transform ringB, Transform ringC, Transform core, Light coreLight)
        {
            _ringA = ringA;
            _ringB = ringB;
            _ringC = ringC;
            _core = core;
            _coreLight = coreLight;
        }

        public void SetResonance(float resonance, bool activated)
        {
            _resonance = Mathf.Clamp01(resonance);
            _activated = activated;
        }

        private void Update()
        {
            float speedScale = _activated ? 4.2f : (0.6f + _resonance * 2.5f);
            if (_ringA != null) _ringA.Rotate(Vector3.up, 38f * speedScale * Time.deltaTime, Space.Self);
            if (_ringB != null) _ringB.Rotate(new Vector3(1f, 0.4f, 0f), -52f * speedScale * Time.deltaTime, Space.Self);
            if (_ringC != null) _ringC.Rotate(new Vector3(0f, 0.6f, 1f), 64f * speedScale * Time.deltaTime, Space.Self);

            if (_core != null)
            {
                float pulse = 1f + Mathf.Sin(Time.time * (2.5f + _resonance * 6f)) * (0.06f + _resonance * 0.08f);
                float baseScale = _activated ? 1.45f : (0.75f + _resonance * 0.4f);
                _core.localScale = Vector3.one * (baseScale * pulse);
            }

            if (_coreLight != null)
            {
                _coreLight.intensity = _activated ? 9.5f : (2.2f + _resonance * 5.0f);
                _coreLight.color = Color.Lerp(new Color(0.20f, 0.68f, 1.0f), new Color(1.0f, 0.82f, 0.36f), _activated ? 0.65f : _resonance * 0.4f);
            }
        }
    }
}
