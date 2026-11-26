using System;
using UnityEngine;
using ParadoxMarket.Core;

namespace ParadoxMarket.Puzzles
{
    /// <summary>
    /// Deterministic state and resonance math for the Research Facility gravitational anomaly puzzle.
    /// </summary>
    public class GravitationalPuzzleController : MonoBehaviour
    {
        public float TargetFrequency { get; private set; } = 42.0f;
        public float TargetPhase { get; private set; } = 135.0f;
        public float TargetGain { get; private set; } = 7.5f;

        public float Frequency { get; private set; } = 24.0f;
        public float Phase { get; private set; } = 40.0f;
        public float Gain { get; private set; } = 3.2f;

        public float Resonance { get; private set; }
        public bool IsAligned => Resonance >= 0.94f;
        public bool IsActivated { get; private set; }

        public event Action<float> OnResonanceChanged;
        public event Action OnAnomalyActivated;

        private void Awake()
        {
            RecalculateResonance();
        }

        public void SetParameters(float frequency, float phase, float gain)
        {
            if (IsActivated) return;
            Frequency = Mathf.Clamp(frequency, 10f, 70f);
            Phase = Mathf.Clamp(phase, 0f, 360f);
            Gain = Mathf.Clamp(gain, 1f, 12f);
            RecalculateResonance();
        }

        public void SetFrequency(float value) => SetParameters(value, Phase, Gain);
        public void SetPhase(float value) => SetParameters(Frequency, value, Gain);
        public void SetGain(float value) => SetParameters(Frequency, Phase, value);

        private void RecalculateResonance()
        {
            float freqScore = 1f - Mathf.Clamp01(Mathf.Abs(Frequency - TargetFrequency) / 28f);
            float phaseDiff = Mathf.Abs(Mathf.DeltaAngle(Phase, TargetPhase));
            float phaseScore = 1f - Mathf.Clamp01(phaseDiff / 140f);
            float gainScore = 1f - Mathf.Clamp01(Mathf.Abs(Gain - TargetGain) / 6f);

            Resonance = Mathf.Clamp01(freqScore * 0.38f + phaseScore * 0.34f + gainScore * 0.28f);
            OnResonanceChanged?.Invoke(Resonance);
        }

        public bool TryActivateAnomaly()
        {
            if (IsActivated || !IsAligned) return false;
            IsActivated = true;
            AudioManager.EnsureInstance().StopLoopSfx();
            AudioManager.EnsureInstance().PlaySfx("signal_lock", 0.95f);
            OnAnomalyActivated?.Invoke();
            return true;
        }
    }
}
