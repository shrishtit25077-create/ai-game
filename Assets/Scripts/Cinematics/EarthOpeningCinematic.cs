using System.Collections;
using UnityEngine;
using ParadoxMarket.CameraSystem;
using ParadoxMarket.Core;
using ParadoxMarket.Missions;

namespace ParadoxMarket.Cinematics
{
    /// <summary>
    /// Sequence 1 opening reveal across the dying 2089 cornfields before unlocking player control.
    /// </summary>
    public class EarthOpeningCinematic : MonoBehaviour
    {
        private Transform _player;

        public void PlayIntro(Transform playerTransform)
        {
            _player = playerTransform;
            if (GameManager.EnsureInstance().HasFlag("earth_intro_played"))
            {
                return;
            }
            StartCoroutine(IntroRoutine());
        }

        private IEnumerator IntroRoutine()
        {
            var gm = GameManager.EnsureInstance();
            gm.SetPhase(GamePhase.Cinematic);
            var cin = CinematicManager.EnsureInstance();
            cin.SetLetterbox(true, 0.4f);

            var cam = CameraController.Instance;
            if (cam != null)
            {
                cam.SetCinematicShot(new Vector3(-18f, 6.5f, -24f), Quaternion.Euler(11f, 32f, 0f), 10f);
            }

            cin.ShowCinematicLine("", "2089. The blight took the wheat first. Then the rivers turned to dust.");
            yield return new WaitForSeconds(3.6f);

            if (cam != null && _player != null)
            {
                cam.SetCinematicFocus(new Vector3(0f, 3.2f, -12f), _player, 1.3f);
            }
            cin.ShowCinematicLine("", "Corn is the last crop standing. And the sky is taking that too.");
            yield return new WaitForSeconds(3.4f);

            cin.HideCinematicLine();
            cin.SetLetterbox(false, 0.8f);
            if (cam != null) cam.ClearCinematicShot();

            gm.SetFlag("earth_intro_played");
            gm.SetPhase(GamePhase.Exploration);
            MissionManager.EnsureInstance().AdvanceIfAtLeast(ChapterObjectiveId.None, ChapterObjectiveId.ExploreHomestead);
        }
    }
}
