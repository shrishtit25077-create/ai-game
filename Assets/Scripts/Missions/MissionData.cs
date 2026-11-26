using System;
using System.Collections.Generic;
using UnityEngine;
using ParadoxMarket.Core;

namespace ParadoxMarket.Missions
{
    [Serializable]
    public class MissionStep
    {
        public ChapterObjectiveId objectiveId;
        public string title;
        [TextArea(2, 4)]
        public string description;
        public string sceneName;
    }

    /// <summary>
    /// ScriptableObject defining ordered Chapter 1 mission steps.
    /// </summary>
    [CreateAssetMenu(fileName = "Chapter1Missions", menuName = "Paradox Market/Mission Data")]
    public class MissionData : ScriptableObject
    {
        public string chapterName = "CHAPTER I: THE LAST HARVEST";
        public List<MissionStep> steps = new List<MissionStep>();
    }
}
