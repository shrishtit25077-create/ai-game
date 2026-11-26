using UnityEngine;
using ParadoxMarket.CameraSystem;
using ParadoxMarket.Core;
using ParadoxMarket.Environment;
using ParadoxMarket.Missions;
using ParadoxMarket.UI;

namespace ParadoxMarket.Puzzles
{
    /// <summary>
    /// Coordinates entering/exiting the anomaly calibration console and updating world visuals.
    /// </summary>
    public class PuzzleManager : MonoBehaviour
    {
        public static PuzzleManager Instance { get; private set; }

        [SerializeField] private GravitationalPuzzleController puzzleController;
        [SerializeField] private AnomalyVisualizer anomalyVisualizer;
        [SerializeField] private Transform consoleCameraAnchor;
        [SerializeField] private Transform anomalyLookTarget;

        private PuzzleUIController _puzzleUI;

        private void Awake()
        {
            Instance = this;
        }

        public void Setup(GravitationalPuzzleController controller, AnomalyVisualizer visualizer, Transform camAnchor, Transform lookTarget)
        {
            puzzleController = controller;
            anomalyVisualizer = visualizer;
            consoleCameraAnchor = camAnchor;
            anomalyLookTarget = lookTarget;

            if (puzzleController != null)
            {
                puzzleController.OnResonanceChanged += HandleResonanceChanged;
                puzzleController.OnAnomalyActivated += HandleAnomalyActivated;
            }
        }

        private void OnDestroy()
        {
            if (puzzleController != null)
            {
                puzzleController.OnResonanceChanged -= HandleResonanceChanged;
                puzzleController.OnAnomalyActivated -= HandleAnomalyActivated;
            }
        }

        public void OpenPuzzle()
        {
            if (puzzleController == null) return;
            if (puzzleController.IsActivated) return;

            GameManager.EnsureInstance().SetPhase(GamePhase.Puzzle);
            MissionManager.EnsureInstance().AdvanceIfAtLeast(ChapterObjectiveId.InvestigateFacility, ChapterObjectiveId.SolveAnomalyPuzzle);

            if (CameraController.Instance != null && consoleCameraAnchor != null && anomalyLookTarget != null)
            {
                CameraController.Instance.SetCinematicFocus(consoleCameraAnchor.position, anomalyLookTarget, 4.5f);
            }

            if (_puzzleUI == null)
            {
                _puzzleUI = FindFirstObjectByType<PuzzleUIController>();
                if (_puzzleUI == null)
                {
                    var uiGo = new GameObject("PuzzleUIController");
                    _puzzleUI = uiGo.AddComponent<PuzzleUIController>();
                }
            }

            _puzzleUI.Show(puzzleController, ClosePuzzle);
            HandleResonanceChanged(puzzleController.Resonance);
        }

        public void ClosePuzzle()
        {
            AudioManager.EnsureInstance().StopLoopSfx();
            if (_puzzleUI != null) _puzzleUI.Hide();
            if (CameraController.Instance != null) CameraController.Instance.ClearCinematicShot();

            if (GameManager.Instance != null && GameManager.Instance.CurrentPhase == GamePhase.Puzzle)
            {
                GameManager.Instance.SetPhase(GamePhase.Exploration);
            }
        }

        private void HandleResonanceChanged(float resonance)
        {
            if (anomalyVisualizer != null)
            {
                anomalyVisualizer.SetResonance(resonance, puzzleController != null && puzzleController.IsActivated);
            }

            if (GameManager.Instance != null && GameManager.Instance.CurrentPhase == GamePhase.Puzzle)
            {
                AudioManager.EnsureInstance().StartOrUpdateLoopSfx("anomaly_hum", 0.25f + resonance * 0.4f, 0.75f + resonance * 0.55f);
            }
        }

        private void HandleAnomalyActivated()
        {
            if (anomalyVisualizer != null)
            {
                anomalyVisualizer.SetResonance(1f, true);
            }

            if (CameraController.Instance != null)
            {
                CameraController.Instance.TriggerShake(0.18f, 1.1f);
            }

            GameManager.EnsureInstance().SetFlag("anomaly_activated");
            MissionManager.EnsureInstance().SetObjective(ChapterObjectiveId.BoardSpacecraft);

            if (_puzzleUI != null) _puzzleUI.Hide();
            if (CameraController.Instance != null) CameraController.Instance.ClearCinematicShot();
            GameManager.EnsureInstance().SetPhase(GamePhase.Exploration);

            // Brief celebratory control room line
            var data = ScriptableObject.CreateInstance<Dialogue.DialogueData>();
            data.lines.Add(new Dialogue.DialogueLine
            {
                speakerName = "Dr. Chen (Control)",
                text = "Resonance locked at 100%! The corridor is stable, Aris. Proceed to the Launch Airlock immediately.",
                audioCueKey = "radio_static"
            });
            Dialogue.DialogueManager.EnsureInstance().StartDialogue(data);
        }
    }
}
