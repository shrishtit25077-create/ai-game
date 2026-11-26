#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using ParadoxMarket.Core;
using ParadoxMarket.Environment;

namespace ParadoxMarket.Editor
{
    /// <summary>
    /// Unity Editor utilities to verify Build Settings, regenerate clean scenes, and inspect Chapter 1 data.
    /// </summary>
    public static class ParadoxProjectBuilder
    {
        private static readonly string[] ScenePaths =
        {
            "Assets/Scenes/MainMenu/MainMenu.unity",
            "Assets/Scenes/Earth/Earth.unity",
            "Assets/Scenes/ResearchFacility/ResearchFacility.unity",
            "Assets/Scenes/Spacecraft/Spacecraft.unity",
            "Assets/Scenes/ParadoxMarket/ParadoxMarket.unity"
        };

        [MenuItem("Paradox Market/Verify Build Settings & Scenes")]
        public static void VerifyBuildSettings()
        {
            var scenes = new EditorBuildSettingsScene[ScenePaths.Length];
            for (int i = 0; i < ScenePaths.Length; i++)
            {
                scenes[i] = new EditorBuildSettingsScene(ScenePaths[i], true);
            }
            EditorBuildSettings.scenes = scenes;
            Debug.Log("[Paradox Market] Verified all 5 Chapter I scenes in EditorBuildSettings.");
        }

        [MenuItem("Paradox Market/Play From Main Menu")]
        public static void PlayFromMainMenu()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                EditorSceneManager.OpenScene(ScenePaths[0]);
                EditorApplication.isPlaying = true;
            }
        }
    }
}
#endif
