using System.Collections;
using UnityEngine;
using ParadoxMarket.CameraSystem;
using ParadoxMarket.Core;
using ParadoxMarket.Missions;

namespace ParadoxMarket.Cinematics
{
    /// <summary>
    /// Sequence 4 dramatic launch sequence: control room dialogue, countdown, ignition, shake, and portal jump.
    /// </summary>
    public class SpacecraftLaunchSequence : MonoBehaviour
    {
        private Transform _spacecraftRoot;
        private ParticleSystem _thrusterPlume;
        private Light _thrusterLight;
        private Transform _cockpitCamPoint;
        private Transform _exteriorCamPoint;
        private Transform _spacePortal;
        private bool _launched;

        public void Configure(Transform spacecraftRoot, ParticleSystem plume, Light thrusterLight, Transform cockpitCam, Transform exteriorCam, Transform portal)
        {
            _spacecraftRoot = spacecraftRoot;
            _thrusterPlume = plume;
            _thrusterLight = thrusterLight;
            _cockpitCamPoint = cockpitCam;
            _exteriorCamPoint = exteriorCam;
            _spacePortal = portal;
        }

        public void BeginLaunchSequence()
        {
            if (_launched) return;
            _launched = true;
            StartCoroutine(LaunchRoutine());
        }

        private IEnumerator LaunchRoutine()
        {
            var gm = GameManager.EnsureInstance();
            gm.SetPhase(GamePhase.Cinematic);
            var cin = CinematicManager.EnsureInstance();
            var cam = CameraController.Instance;
            var audio = AudioManager.EnsureInstance();

            cin.SetLetterbox(true, 0.7f);

            // Cockpit POV
            if (cam != null && _cockpitCamPoint != null)
            {
                cam.SetCinematicShot(_cockpitCamPoint.position, _cockpitCamPoint.rotation, 4.0f);
            }

            audio.PlaySfx("radio_static", 0.7f);
            cin.ShowCinematicLine("Dr. Chen (Control)", "Aether-IV, umbilical disconnected. Anomaly corridor stable at 300 kilometers.");
            yield return new WaitForSeconds(3.4f);

            cin.ShowCinematicLine("Aris", "Copy, Control. Navigation locked. Tell Elena and Maya... I'm on my way.");
            yield return new WaitForSeconds(3.2f);

            audio.PlaySfx("radio_static", 0.6f);
            cin.ShowCinematicLine("Dr. Chen (Control)", "Godspeed, Aris. Main engine ignition sequence start.");
            yield return new WaitForSeconds(2.2f);

            // Countdown
            for (int c = 5; c >= 1; c--)
            {
                audio.PlaySfx("countdown_beep", 0.85f, 1.0f + (5 - c) * 0.05f);
                cin.ShowCinematicLine("LAUNCH COMPUTER", $"T-MINUS {c}...");
                if (c == 3 && cam != null && _exteriorCamPoint != null)
                {
                    cam.SetCinematicFocus(_exteriorCamPoint.position, _spacecraftRoot, 6.0f);
                }
                yield return new WaitForSeconds(0.95f);
            }

            // Ignition
            cin.ShowCinematicLine("LAUNCH COMPUTER", "MAIN ENGINE IGNITION — LIFTOFF!");
            audio.PlaySfx("engine_ignite", 1.0f);
            if (_thrusterPlume != null) _thrusterPlume.Play();
            if (_thrusterLight != null) _thrusterLight.intensity = 10f;
            if (cam != null) cam.TriggerShake(0.35f, 4.5f);

            float elapsed = 0f;
            Vector3 startPos = _spacecraftRoot != null ? _spacecraftRoot.position : Vector3.zero;
            while (elapsed < 5.5f)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / 5.5f;
                float accel = t * t * 65f;

                if (_spacecraftRoot != null)
                {
                    _spacecraftRoot.position = startPos + Vector3.up * accel;
                }

                if (cam != null && _spacecraftRoot != null)
                {
                    Vector3 camPos = _spacecraftRoot.position + new Vector3(11f - t * 4f, -4f + t * 2f, -15f);
                    cam.SetCinematicFocus(camPos, _spacecraftRoot, 9f);
                }

                // Transition sky from dusty amber atmosphere to deep orbital black
                RenderSettings.fogColor = Color.Lerp(new Color(0.45f, 0.30f, 0.18f), new Color(0.01f, 0.02f, 0.05f), Mathf.Clamp01(t * 1.4f));
                RenderSettings.fogDensity = Mathf.Lerp(0.018f, 0.002f, t);
                if (UnityEngine.Camera.main != null)
                {
                    UnityEngine.Camera.main.backgroundColor = Color.Lerp(new Color(0.32f, 0.22f, 0.14f), new Color(0.01f, 0.015f, 0.03f), Mathf.Clamp01(t * 1.3f));
                }

                if (elapsed > 2.8f && elapsed < 3.0f)
                {
                    cin.ShowCinematicLine("Aris", "Clearing the dust layer... entering upper orbit. The rift is right ahead.");
                }
                yield return null;
            }

            if (_spacePortal != null)
            {
                _spacePortal.gameObject.SetActive(true);
            }
            cin.ShowCinematicLine("Aris", "Everything goes silent on the other side...");
            yield return new WaitForSeconds(2.0f);

            cin.HideCinematicLine();
            cin.SetLetterbox(false, 0.5f);

            MissionManager.EnsureInstance().SetObjective(ChapterObjectiveId.ExploreParadoxMarket);
            SceneTransitionManager.EnsureInstance().TransitionToScene("ParadoxMarket", 1.3f, "ENTERING THE PARADOX MARKET");
        }
    }
}
