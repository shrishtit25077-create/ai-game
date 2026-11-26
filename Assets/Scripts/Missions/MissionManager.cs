using System;
using System.Collections.Generic;
using UnityEngine;
using ParadoxMarket.Core;

namespace ParadoxMarket.Missions
{
    /// <summary>
    /// Deterministic mission progression controller across all 5 chapter sequences.
    /// </summary>
    public class MissionManager : MonoBehaviour
    {
        public static MissionManager Instance { get; private set; }

        [SerializeField] private MissionData missionData;
        private readonly Dictionary<ChapterObjectiveId, MissionStep> _stepLookup = new Dictionary<ChapterObjectiveId, MissionStep>();

        public ChapterObjectiveId CurrentObjective { get; private set; } = ChapterObjectiveId.ExploreHomestead;
        public event Action<MissionStep> OnObjectiveUpdated;

        public static MissionManager EnsureInstance()
        {
            if (Instance != null) return Instance;
            var go = new GameObject("MissionManager");
            Instance = go.AddComponent<MissionManager>();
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
            LoadOrBuildDefaultMissions();
        }

        private void LoadOrBuildDefaultMissions()
        {
            if (missionData == null)
            {
                missionData = Resources.Load<MissionData>("Data/Missions/Chapter1Missions");
            }

            if (missionData == null)
            {
                missionData = ScriptableObject.CreateInstance<MissionData>();
                missionData.steps = BuildDefaultSteps();
            }

            _stepLookup.Clear();
            foreach (var step in missionData.steps)
            {
                _stepLookup[step.objectiveId] = step;
            }
        }

        public MissionStep GetCurrentStep()
        {
            if (_stepLookup.Count == 0) LoadOrBuildDefaultMissions();
            return _stepLookup.TryGetValue(CurrentObjective, out var step) ? step : null;
        }

        public void SetObjective(ChapterObjectiveId objectiveId)
        {
            if (_stepLookup.Count == 0) LoadOrBuildDefaultMissions();
            CurrentObjective = objectiveId;
            if (_stepLookup.TryGetValue(objectiveId, out var step))
            {
                OnObjectiveUpdated?.Invoke(step);
            }
        }

        public void AdvanceIfAtLeast(ChapterObjectiveId completedObjective, ChapterObjectiveId nextObjective)
        {
            if ((int)CurrentObjective <= (int)completedObjective)
            {
                SetObjective(nextObjective);
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.SaveCurrentProgress();
                }
            }
        }

        private static List<MissionStep> BuildDefaultSteps()
        {
            return new List<MissionStep>
            {
                new MissionStep { objectiveId = ChapterObjectiveId.ExploreHomestead, title = "THE LAST HARVEST", description = "Inspect the dying cornfield, then speak with Maya inside the farmhouse.", sceneName = "Earth" },
                new MissionStep { objectiveId = ChapterObjectiveId.TalkToDaughter, title = "THE FAMILY", description = "Speak with your daughter Maya before departing.", sceneName = "Earth" },
                new MissionStep { objectiveId = ChapterObjectiveId.TravelToFacility, title = "EXPEDITION CALL", description = "Head to the rover gate to reach the Research Facility.", sceneName = "Earth" },
                new MissionStep { objectiveId = ChapterObjectiveId.InvestigateFacility, title = "THE DISCOVERY", description = "Inspect the gravitational containment chamber and array console.", sceneName = "ResearchFacility" },
                new MissionStep { objectiveId = ChapterObjectiveId.SolveAnomalyPuzzle, title = "HARMONIC ALIGNMENT", description = "Calibrate the gravitational frequency, phase, and gain to open the bridge.", sceneName = "ResearchFacility" },
                new MissionStep { objectiveId = ChapterObjectiveId.BoardSpacecraft, title = "THE DEPARTURE", description = "Proceed through the airlock hatch to board Aether-IV.", sceneName = "ResearchFacility" },
                new MissionStep { objectiveId = ChapterObjectiveId.InspectCockpitAndLaunch, title = "IGNITION WINDOW", description = "Inspect cockpit systems or take the pilot seat to launch.", sceneName = "Spacecraft" },
                new MissionStep { objectiveId = ChapterObjectiveId.ExploreParadoxMarket, title = "THE PARADOX MARKET", description = "Explore the interdimensional market portals along the causeway.", sceneName = "ParadoxMarket" },
                new MissionStep { objectiveId = ChapterObjectiveId.MeetFormlessOne, title = "THE FORMLESS ONE", description = "Approach the central dais and face the entity.", sceneName = "ParadoxMarket" },
                new MissionStep { objectiveId = ChapterObjectiveId.ChapterComplete, title = "FIRST EXCHANGE AVAILABLE", description = "Chapter I complete.", sceneName = "ParadoxMarket" }
            };
        }
    }
}
