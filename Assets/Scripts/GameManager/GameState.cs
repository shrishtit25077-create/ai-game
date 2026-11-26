using System;
using System.Collections.Generic;

namespace ParadoxMarket.Core
{
    /// <summary>
    /// Canonical scene identifiers matching EditorBuildSettings order.
    /// </summary>
    public enum GameSceneId
    {
        MainMenu = 0,
        Earth = 1,
        ResearchFacility = 2,
        Spacecraft = 3,
        ParadoxMarket = 4
    }

    /// <summary>
    /// High-level state of player control and UI focus.
    /// </summary>
    public enum GamePhase
    {
        MainMenu,
        Exploration,
        Dialogue,
        Puzzle,
        Cinematic,
        Paused,
        Ending
    }

    /// <summary>
    /// Deterministic chapter milestones for Chapter 1.
    /// </summary>
    public enum ChapterObjectiveId
    {
        None = 0,
        ExploreHomestead = 1,
        TalkToDaughter = 2,
        TravelToFacility = 3,
        InvestigateFacility = 4,
        SolveAnomalyPuzzle = 5,
        BoardSpacecraft = 6,
        InspectCockpitAndLaunch = 7,
        ExploreParadoxMarket = 8,
        MeetFormlessOne = 9,
        ChapterComplete = 10
    }

    /// <summary>
    /// Serializable user settings persisted in PlayerPrefs.
    /// </summary>
    [Serializable]
    public class GameSettingsData
    {
        public float masterVolume = 0.85f;
        public float musicVolume = 0.70f;
        public float sfxVolume = 0.85f;
        public float mouseSensitivity = 2.0f;
        public bool subtitlesEnabled = true;
        public bool optionalAiEnabled = false;
        public string optionalAiEndpoint = "http://localhost:11434/api/generate";
        public string optionalAiModel = "llama3.2";
    }

    /// <summary>
    /// Serializable save game payload managed by SaveSystem.
    /// </summary>
    [Serializable]
    public class SaveData
    {
        public string currentSceneName = "Earth";
        public int currentObjective = (int)ChapterObjectiveId.ExploreHomestead;
        public List<string> completedFlags = new List<string>();
        public List<string> inventoryItems = new List<string>();
        public List<string> memoryKeys = new List<string>();
        public List<string> memoryValues = new List<string>();
        public string lastSavedIsoTime = "";
    }
}
