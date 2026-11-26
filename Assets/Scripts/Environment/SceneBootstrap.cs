using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using ParadoxMarket.CameraSystem;
using ParadoxMarket.Cinematics;
using ParadoxMarket.Core;
using ParadoxMarket.Interaction;
using ParadoxMarket.Missions;
using ParadoxMarket.Puzzles;
using ParadoxMarket.UI;

namespace ParadoxMarket.Environment
{
    /// <summary>
    /// Builds and wires each playable scene's 3D environment, lighting, audio, interactables, and cinematics.
    /// </summary>
    public class SceneBootstrap : MonoBehaviour
    {
        [SerializeField] private GameSceneId sceneId = GameSceneId.Earth;

        private void Awake()
        {
            GameManager.EnsureInstance();
            CinematicManager.EnsureInstance();
            EnsureEventSystem();
        }

        private void Start()
        {
            switch (sceneId)
            {
                case GameSceneId.MainMenu:
                    BuildMainMenuScene();
                    break;
                case GameSceneId.Earth:
                    BuildEarthScene();
                    break;
                case GameSceneId.ResearchFacility:
                    BuildResearchFacilityScene();
                    break;
                case GameSceneId.Spacecraft:
                    BuildSpacecraftScene();
                    break;
                case GameSceneId.ParadoxMarket:
                    BuildParadoxMarketScene();
                    break;
            }
        }

        private static void EnsureEventSystem()
        {
            if (FindFirstObjectByType<EventSystem>() != null) return;
            var esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
            esGo.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
            esGo.AddComponent<StandaloneInputModule>();
#endif
        }

        private CameraController EnsureCamera()
        {
            var cam = UnityEngine.Camera.main;
            if (cam == null)
            {
                var camGo = new GameObject("Main Camera");
                camGo.tag = "MainCamera";
                cam = camGo.AddComponent<UnityEngine.Camera>();
                camGo.AddComponent<AudioListener>();
            }
            var ctrl = cam.GetComponent<CameraController>();
            if (ctrl == null) ctrl = cam.gameObject.AddComponent<CameraController>();
            return ctrl;
        }

        private void EnsureGameplayManagers(Transform playerTransform)
        {
            HUDController.EnsureInstance();
            var imGo = new GameObject("InteractionManager");
            var im = imGo.AddComponent<InteractionManager>();
            im.SetPlayer(playerTransform);
        }

        // ==================== SCENE 0: MAIN MENU ====================
        private void BuildMainMenuScene()
        {
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.03f, 0.04f, 0.08f);
            RenderSettings.fogDensity = 0.025f;

            var cam = EnsureCamera();
            Destroy(cam); // MainMenuController orbits camera directly
            UnityEngine.Camera.main.backgroundColor = new Color(0.02f, 0.025f, 0.05f);
            UnityEngine.Camera.main.clearFlags = CameraClearFlags.SolidColor;
            UnityEngine.Camera.main.transform.position = new Vector3(0f, 3.2f, -10.5f);

            var coreMat = EnvironmentMeshFactory.CreateLitMaterial(Color.black, 0.2f, 0.9f);
            var goldRing = EnvironmentMeshFactory.CreateLitMaterial(new Color(0.95f, 0.78f, 0.35f), 0.7f, 0.85f, new Color(1.2f, 0.85f, 0.28f));
            var blueRing = EnvironmentMeshFactory.CreateLitMaterial(new Color(0.24f, 0.70f, 1f), 0.6f, 0.85f, new Color(0.25f, 0.75f, 1.4f));

            var anchor = new GameObject("MenuAnomalyBackdrop").transform;
            var core = EnvironmentMeshFactory.CreateSphere("Core", anchor, new Vector3(0f, 1.5f, 0f), Vector3.one * 2.2f, coreMat);
            var r1 = EnvironmentMeshFactory.CreateTorusRing("Ring1", anchor, new Vector3(0f, 1.5f, 0f), 2.5f, 0.04f, goldRing, Quaternion.Euler(24f, 0f, 12f));
            var r2 = EnvironmentMeshFactory.CreateTorusRing("Ring2", anchor, new Vector3(0f, 1.5f, 0f), 3.1f, 0.035f, blueRing, Quaternion.Euler(-38f, 20f, 0f));
            var r3 = EnvironmentMeshFactory.CreateTorusRing("Ring3", anchor, new Vector3(0f, 1.5f, 0f), 3.8f, 0.025f, goldRing, Quaternion.Euler(65f, -15f, 30f));

            var av = anchor.gameObject.AddComponent<AnomalyVisualizer>();
            var lGo = new GameObject("MenuGlow");
            var l = lGo.AddComponent<Light>();
            l.type = LightType.Point;
            l.range = 18f;
            lGo.transform.position = new Vector3(0f, 1.5f, 0f);
            av.Configure(r1.transform, r2.transform, r3.transform, core.transform, l);
            av.SetResonance(0.65f, false);

            new GameObject("MainMenuController").AddComponent<MainMenuController>();
        }

        // ==================== SCENE 1 & 2: EARTH ====================
        private void BuildEarthScene()
        {
            AudioManager.EnsureInstance().PlayMusic("earth_melancholy", 1.5f);
            AudioManager.EnsureInstance().PlayAmbient("wind_dust", 0.55f);

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogColor = new Color(0.56f, 0.41f, 0.27f);
            RenderSettings.fogDensity = 0.024f;
            RenderSettings.ambientLight = new Color(0.42f, 0.33f, 0.24f);

            var camCtrl = EnsureCamera();
            UnityEngine.Camera.main.backgroundColor = new Color(0.58f, 0.43f, 0.28f);
            UnityEngine.Camera.main.clearFlags = CameraClearFlags.SolidColor;

            // Ground
            var soilMat = EnvironmentMeshFactory.CreateLitMaterial(new Color(0.42f, 0.30f, 0.19f), 0f, 0.12f);
            var dryCornMat = EnvironmentMeshFactory.CreateLitMaterial(new Color(0.62f, 0.50f, 0.24f), 0f, 0.18f);
            var woodMat = EnvironmentMeshFactory.CreateLitMaterial(new Color(0.36f, 0.26f, 0.19f), 0f, 0.15f);
            var rustMetalMat = EnvironmentMeshFactory.CreateLitMaterial(new Color(0.38f, 0.29f, 0.24f), 0.55f, 0.35f);
            var warmWindowMat = EnvironmentMeshFactory.CreateLitMaterial(new Color(1f, 0.78f, 0.42f), 0f, 0.5f, new Color(1.4f, 0.9f, 0.35f));

            var env = new GameObject("EarthEnvironment").transform;
            EnvironmentMeshFactory.CreateBox("TerrainFloor", env, new Vector3(0f, -0.5f, 0f), new Vector3(140f, 1f, 140f), soilMat, true);

            // Cornfields (hundreds of swaying stalks arranged in dry rows)
            var cornParent = new GameObject("CornfieldRows").transform;
            cornParent.SetParent(env, false);
            for (int row = -26; row <= 26; row += 3)
            {
                for (int col = -24; col <= 24; col += 3)
                {
                    // Leave clearing around farmhouse & path
                    if (Mathf.Abs(row) < 10 && col > -4 && col < 22) continue;
                    if (Mathf.Abs(row) < 4 && col <= -4) continue;

                    float jitterX = ((row * 17 + col * 31) % 7) * 0.12f;
                    float jitterZ = ((row * 13 + col * 19) % 5) * 0.12f;
                    float height = 1.65f + (((row + col) & 3) * 0.2f);
                    var stalk = EnvironmentMeshFactory.CreateCylinder("CornStalk", cornParent,
                        new Vector3(row + jitterX, height * 0.5f, col + jitterZ),
                        new Vector3(0.08f, height * 0.5f, 0.08f), dryCornMat, false);
                    stalk.AddComponent<CornSway>();
                }
            }

            // Protagonist's Farmhouse (open porch & cozy room at z = 14)
            var house = new GameObject("ProtagonistHome").transform;
            house.SetParent(env, false);
            house.position = new Vector3(0f, 0f, 14f);
            EnvironmentMeshFactory.CreateBox("PorchDeck", house, new Vector3(0f, 0.15f, -3.5f), new Vector3(10f, 0.3f, 3.2f), woodMat, true);
            EnvironmentMeshFactory.CreateBox("BackWall", house, new Vector3(0f, 2.1f, 3.5f), new Vector3(10f, 4.2f, 0.35f), woodMat, true);
            EnvironmentMeshFactory.CreateBox("LeftWall", house, new Vector3(-4.9f, 2.1f, 0.5f), new Vector3(0.35f, 4.2f, 6.2f), woodMat, true);
            EnvironmentMeshFactory.CreateBox("RightWall", house, new Vector3(4.9f, 2.1f, 0.5f), new Vector3(0.35f, 4.2f, 6.2f), woodMat, true);
            EnvironmentMeshFactory.CreateBox("FrontWallLeft", house, new Vector3(-3.1f, 2.1f, -2.4f), new Vector3(3.8f, 4.2f, 0.35f), woodMat, true);
            EnvironmentMeshFactory.CreateBox("FrontWallRight", house, new Vector3(3.1f, 2.1f, -2.4f), new Vector3(3.8f, 4.2f, 0.35f), woodMat, true);
            EnvironmentMeshFactory.CreateBox("Roof", house, new Vector3(0f, 4.35f, 0.2f), new Vector3(11.2f, 0.35f, 8.2f), rustMetalMat, true);
            EnvironmentMeshFactory.CreateBox("WindowGlow", house, new Vector3(3.0f, 2.0f, -2.2f), new Vector3(1.5f, 1.1f, 0.1f), warmWindowMat, false);

            var houseLampGo = new GameObject("HomeWarmLight");
            houseLampGo.transform.SetParent(house, false);
            houseLampGo.transform.localPosition = new Vector3(0f, 3.1f, 0.5f);
            var houseLight = houseLampGo.AddComponent<Light>();
            houseLight.type = LightType.Point;
            houseLight.color = new Color(1.0f, 0.74f, 0.38f);
            houseLight.range = 14f;
            houseLight.intensity = 3.2f;

            // Abandoned Grain Silo & Windmill
            EnvironmentMeshFactory.CreateCylinder("RustySilo", env, new Vector3(-14f, 4.5f, 18f), new Vector3(2.8f, 4.5f, 2.8f), rustMetalMat, true);
            EnvironmentMeshFactory.CreateCylinder("WindmillTower", env, new Vector3(15f, 4.0f, 12f), new Vector3(0.3f, 4.0f, 0.3f), rustMetalMat, true);

            // Spawn Player
            var player = EnvironmentMeshFactory.SpawnProtagonist(new Vector3(0f, 0.1f, -12f), 0f);
            camCtrl.SetTarget(player.transform, 4.4f);

            // Dust storm particles following player
            var dustGo = new GameObject("DustStormParticles");
            dustGo.AddComponent<DustStormController>().Initialize(player.transform, new Color(0.76f, 0.58f, 0.36f, 0.35f), 110f);

            // Interactables: Environmental storytelling
            var wiltedCorn = EnvironmentMeshFactory.CreateBox("WiltedCornPlot", env, new Vector3(-4.5f, 0.5f, -5.5f), new Vector3(1.2f, 1.0f, 1.2f), dryCornMat, true);
            wiltedCorn.AddComponent<InteractableObject>().ConfigureInspect(
                "Inspect Blighted Corn", "Aris",
                new[] { "Dry roots cracking in grey dust. Even the blight-resistant strain won't survive another harvest." },
                "inspected_corn");

            var waterTank = EnvironmentMeshFactory.CreateCylinder("AtmosphericWaterTrap", env, new Vector3(5.8f, 0.9f, -3.5f), new Vector3(0.9f, 0.9f, 0.9f), rustMetalMat, true);
            waterTank.AddComponent<InteractableObject>().ConfigureInspect(
                "Check Water Collector", "Aris",
                new[] { "Condensation gauge reads 2%. Not enough rain left in the sky to fill a glass." },
                "inspected_water");

            var missionCrate = EnvironmentMeshFactory.CreateBox("FlightGearCrate", env, new Vector3(-3.0f, 0.65f, 10.6f), new Vector3(0.9f, 0.55f, 0.65f), rustMetalMat, true);
            missionCrate.AddComponent<InteractableObject>().ConfigureInspect(
                "Inspect Flight Helmet Crate", "Aris",
                new[] { "Aether-IV orbital telemetry patches. Departure window opens tonight at the underground array." },
                "inspected_crate");

            // Daughter Maya & Wife Elena inside the farmhouse
            var maya = EnvironmentMeshFactory.SpawnHumanoidNPC("Maya", new Vector3(0.8f, 0.1f, 15.2f), 185f, 0.68f, new Color(0.68f, 0.44f, 0.28f), new Color(0.24f, 0.16f, 0.12f));
            var mayaInteract = maya.AddComponent<InteractableObject>();
            mayaInteract.ConfigureDialogue("Talk to Maya", ChapterDialoguesFactory.GetMayaOpeningDialogue(), () =>
            {
                MissionManager.EnsureInstance().SetObjective(ChapterObjectiveId.TravelToFacility);
            });

            var elena = EnvironmentMeshFactory.SpawnHumanoidNPC("Elena", new Vector3(-2.1f, 0.1f, 15.8f), 145f, 0.95f, new Color(0.35f, 0.40f, 0.44f), new Color(0.20f, 0.14f, 0.11f));
            elena.AddComponent<InteractableObject>().ConfigureInspect(
                "Talk to Elena", "Elena",
                new[]
                {
                    "Go talk to Maya before you leave, Aris. She's been watching the sky all afternoon.",
                    "Whatever waits on the other side of that signal... bring yourself back to us."
                });

            // Utility Rover to Research Facility
            var rover = EnvironmentMeshFactory.CreateBox("UtilityRover", env, new Vector3(12f, 0.8f, 2f), new Vector3(2.4f, 1.4f, 4.0f), rustMetalMat, true);
            rover.AddComponent<InteractableObject>().ConfigureTransition(
                "Drive Rover to Research Facility",
                "ResearchFacility",
                "SEQUENCE III — THE DISCOVERY",
                "talked_to_maya",
                "I can't leave without saying goodbye to Maya inside the house.");

            EnsureGameplayManagers(player.transform);

            // Trigger opening Earth cinematic once
            var intro = new GameObject("EarthOpeningCinematic").AddComponent<EarthOpeningCinematic>();
            intro.PlayIntro(player.transform);
        }

        // ==================== SCENE 3: RESEARCH FACILITY ====================
        private void BuildResearchFacilityScene()
        {
            AudioManager.EnsureInstance().PlayMusic("facility_tension", 1.5f);
            AudioManager.EnsureInstance().StopAmbient();

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogColor = new Color(0.05f, 0.08f, 0.11f);
            RenderSettings.fogDensity = 0.022f;
            RenderSettings.ambientLight = new Color(0.20f, 0.24f, 0.30f);

            var camCtrl = EnsureCamera();
            UnityEngine.Camera.main.backgroundColor = new Color(0.04f, 0.06f, 0.09f);
            UnityEngine.Camera.main.clearFlags = CameraClearFlags.SolidColor;

            var concreteMat = EnvironmentMeshFactory.CreateLitMaterial(new Color(0.25f, 0.27f, 0.30f), 0.1f, 0.2f);
            var darkSteelMat = EnvironmentMeshFactory.CreateLitMaterial(new Color(0.14f, 0.17f, 0.21f), 0.65f, 0.5f);
            var cyanGlowMat = EnvironmentMeshFactory.CreateLitMaterial(new Color(0.22f, 0.78f, 1f), 0.3f, 0.8f, new Color(0.2f, 0.9f, 1.3f));
            var goldGlowMat = EnvironmentMeshFactory.CreateLitMaterial(new Color(0.96f, 0.78f, 0.32f), 0.5f, 0.85f, new Color(1.2f, 0.82f, 0.25f));

            var env = new GameObject("ResearchFacilityEnv").transform;
            EnvironmentMeshFactory.CreateBox("Floor", env, new Vector3(0f, -0.5f, 4f), new Vector3(26f, 1f, 34f), concreteMat, true);
            EnvironmentMeshFactory.CreateBox("Ceiling", env, new Vector3(0f, 7.2f, 4f), new Vector3(26f, 0.6f, 34f), concreteMat, true);
            EnvironmentMeshFactory.CreateBox("WallLeft", env, new Vector3(-12.5f, 3.5f, 4f), new Vector3(1f, 7.5f, 34f), concreteMat, true);
            EnvironmentMeshFactory.CreateBox("WallRight", env, new Vector3(12.5f, 3.5f, 4f), new Vector3(1f, 7.5f, 34f), concreteMat, true);
            EnvironmentMeshFactory.CreateBox("WallBack", env, new Vector3(0f, 3.5f, -12.5f), new Vector3(26f, 7.5f, 1f), concreteMat, true);
            EnvironmentMeshFactory.CreateBox("WallFront", env, new Vector3(0f, 3.5f, 20.5f), new Vector3(26f, 7.5f, 1f), concreteMat, true);

            // Concrete bunker ribs & emergency lights
            for (int z = -8; z <= 16; z += 6)
            {
                EnvironmentMeshFactory.CreateBox("RibL", env, new Vector3(-11.5f, 3.5f, z), new Vector3(0.9f, 7f, 0.9f), darkSteelMat, true);
                EnvironmentMeshFactory.CreateBox("RibR", env, new Vector3(11.5f, 3.5f, z), new Vector3(0.9f, 7f, 0.9f), darkSteelMat, true);
                var strip = new GameObject("LightStrip");
                strip.transform.SetParent(env, false);
                strip.transform.localPosition = new Vector3(0f, 6.4f, z);
                var pl = strip.AddComponent<Light>();
                pl.type = LightType.Point;
                pl.color = new Color(0.58f, 0.78f, 0.96f);
                pl.range = 14f;
                pl.intensity = 2.2f;
            }

            // Containment Chamber Pedestal + Anomaly Core at (0, 2.8, 12)
            EnvironmentMeshFactory.CreateCylinder("ContainmentPedestal", env, new Vector3(0f, 0.4f, 12f), new Vector3(4.5f, 0.4f, 4.5f), darkSteelMat, true);
            var anomalyRoot = new GameObject("GravitationalAnomalyCore").transform;
            anomalyRoot.SetParent(env, false);
            anomalyRoot.localPosition = new Vector3(0f, 3.1f, 12f);

            var core = EnvironmentMeshFactory.CreateSphere("Core", anomalyRoot, Vector3.zero, Vector3.one * 0.9f, cyanGlowMat);
            var r1 = EnvironmentMeshFactory.CreateTorusRing("RingA", anomalyRoot, Vector3.zero, 1.6f, 0.045f, goldGlowMat);
            var r2 = EnvironmentMeshFactory.CreateTorusRing("RingB", anomalyRoot, Vector3.zero, 2.2f, 0.04f, cyanGlowMat, Quaternion.Euler(45f, 0f, 20f));
            var r3 = EnvironmentMeshFactory.CreateTorusRing("RingC", anomalyRoot, Vector3.zero, 2.8f, 0.03f, goldGlowMat, Quaternion.Euler(-55f, 30f, 0f));
            var anomLightGo = new GameObject("AnomalyLight");
            anomLightGo.transform.SetParent(anomalyRoot, false);
            var anomLight = anomLightGo.AddComponent<Light>();
            anomLight.type = LightType.Point;
            anomLight.range = 16f;
            anomLight.intensity = 3.2f;

            var visualizer = anomalyRoot.gameObject.AddComponent<AnomalyVisualizer>();
            visualizer.Configure(r1.transform, r2.transform, r3.transform, core.transform, anomLight);

            // Holographic Console facing chamber at (0, 0, 5.2)
            var console = EnvironmentMeshFactory.CreateBox("GravitationalConsole", env, new Vector3(0f, 0.65f, 5.2f), new Vector3(2.4f, 1.2f, 0.9f), darkSteelMat, true);
            EnvironmentMeshFactory.CreateBox("HoloScreen", console.transform, new Vector3(0f, 0.72f, 0f), new Vector3(0.8f, 0.08f, 0.55f), cyanGlowMat, false);

            var camAnchor = new GameObject("ConsoleCamAnchor").transform;
            camAnchor.SetParent(env, false);
            camAnchor.localPosition = new Vector3(0f, 2.1f, 3.6f);

            var puzzleCtrl = console.AddComponent<GravitationalPuzzleController>();
            var puzzleMgr = new GameObject("PuzzleManager").AddComponent<PuzzleManager>();
            puzzleMgr.Setup(puzzleCtrl, visualizer, camAnchor, anomalyRoot);

            console.AddComponent<InteractableObject>().ConfigureCustom(
                "Calibrate Gravitational Array",
                () => puzzleMgr.OpenPuzzle());

            // Research Log terminal
            var logDesk = EnvironmentMeshFactory.CreateBox("ResearchLogTerminal", env, new Vector3(-6.2f, 0.65f, 2.0f), new Vector3(1.6f, 1.2f, 0.9f), darkSteelMat, true);
            logDesk.AddComponent<InteractableObject>().ConfigureInspect(
                "Read Acoustic Signal Log #412", "Research Log",
                new[]
                {
                    "ENTRY 412: The gravitational ripples aren't background noise from a collapsing star.",
                    "They repeat in deliberate prime intervals—like an open market bell waiting for someone to answer."
                });

            // Launch Bay Airlock Door -> Spacecraft
            var airlock = EnvironmentMeshFactory.CreateBox("LaunchBayAirlock", env, new Vector3(9.5f, 1.8f, 14.5f), new Vector3(1.2f, 3.6f, 3.0f), darkSteelMat, true);
            EnvironmentMeshFactory.CreateBox("AirlockLight", airlock.transform, new Vector3(-0.55f, 0.4f, 0f), new Vector3(0.1f, 0.4f, 0.8f), goldGlowMat, false);
            airlock.AddComponent<InteractableObject>().ConfigureTransition(
                "Enter Launch Bay (Board Aether-IV)",
                "Spacecraft",
                "SEQUENCE IV — THE DEPARTURE",
                "anomaly_activated",
                "Dr. Chen needs the gravitational corridor locked before launch clearance. Use the main array console first.");

            var player = EnvironmentMeshFactory.SpawnProtagonist(new Vector3(0f, 0.1f, -6f), 0f);
            camCtrl.SetTarget(player.transform, 4.0f);
            EnsureGameplayManagers(player.transform);

            MissionManager.EnsureInstance().AdvanceIfAtLeast(ChapterObjectiveId.TravelToFacility, ChapterObjectiveId.InvestigateFacility);
        }

        // ==================== SCENE 4: SPACECRAFT ====================
        private void BuildSpacecraftScene()
        {
            AudioManager.EnsureInstance().PlayMusic("facility_tension", 1.5f);
            AudioManager.EnsureInstance().StopAmbient();

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogColor = new Color(0.45f, 0.30f, 0.18f);
            RenderSettings.fogDensity = 0.015f;
            RenderSettings.ambientLight = new Color(0.25f, 0.25f, 0.32f);

            var camCtrl = EnsureCamera();
            UnityEngine.Camera.main.backgroundColor = new Color(0.32f, 0.22f, 0.14f);
            UnityEngine.Camera.main.clearFlags = CameraClearFlags.SolidColor;

            var hullMat = EnvironmentMeshFactory.CreateLitMaterial(new Color(0.68f, 0.71f, 0.76f), 0.75f, 0.65f);
            var interiorMat = EnvironmentMeshFactory.CreateLitMaterial(new Color(0.18f, 0.20f, 0.24f), 0.4f, 0.4f);
            var cyanConsoleMat = EnvironmentMeshFactory.CreateLitMaterial(new Color(0.20f, 0.75f, 1.0f), 0.2f, 0.8f, new Color(0.22f, 0.85f, 1.3f));
            var goldAccentMat = EnvironmentMeshFactory.CreateLitMaterial(new Color(0.95f, 0.76f, 0.30f), 0.6f, 0.85f, new Color(1.1f, 0.82f, 0.30f));

            // Launch Pad Ground (stationary world)
            EnvironmentMeshFactory.CreateBox("LaunchPad", null, new Vector3(0f, -0.5f, 0f), new Vector3(60f, 1f, 60f), interiorMat, true);
            EnvironmentMeshFactory.CreateBox("GantryTower", null, new Vector3(-6.5f, 9f, 2f), new Vector3(2.2f, 18f, 2.2f), interiorMat, true);

            // Movable Aether-IV Spacecraft Root
            var ship = new GameObject("Spacecraft_AetherIV").transform;
            ship.position = Vector3.zero;

            EnvironmentMeshFactory.CreateBox("CockpitFloor", ship, new Vector3(0f, 0.1f, 0f), new Vector3(6.2f, 0.3f, 9.6f), interiorMat, true);
            EnvironmentMeshFactory.CreateBox("HullLeft", ship, new Vector3(-3.1f, 1.8f, 0f), new Vector3(0.3f, 3.6f, 9.6f), hullMat, true);
            EnvironmentMeshFactory.CreateBox("HullRight", ship, new Vector3(3.1f, 1.8f, 0f), new Vector3(0.3f, 3.6f, 9.6f), hullMat, true);
            EnvironmentMeshFactory.CreateBox("BulkheadRear", ship, new Vector3(0f, 1.8f, -4.7f), new Vector3(6.2f, 3.6f, 0.3f), hullMat, true);
            EnvironmentMeshFactory.CreateBox("CeilingCanopy", ship, new Vector3(0f, 3.6f, -1.5f), new Vector3(6.2f, 0.25f, 6.2f), hullMat, true);
            EnvironmentMeshFactory.CreateBox("ForwardConsole", ship, new Vector3(0f, 1.0f, 3.8f), new Vector3(5.2f, 1.1f, 1.0f), interiorMat, true);
            EnvironmentMeshFactory.CreateBox("NavScreen", ship, new Vector3(0f, 1.45f, 3.6f), new Vector3(2.2f, 0.55f, 0.1f), cyanConsoleMat, false, Quaternion.Euler(-22f, 0f, 0f));

            // Cockpit interior light
            var cabinLightGo = new GameObject("CabinLight");
            cabinLightGo.transform.SetParent(ship, false);
            cabinLightGo.transform.localPosition = new Vector3(0f, 3.1f, 1.2f);
            var cabinLight = cabinLightGo.AddComponent<Light>();
            cabinLight.type = LightType.Point;
            cabinLight.color = new Color(0.65f, 0.85f, 1.0f);
            cabinLight.range = 10f;
            cabinLight.intensity = 2.6f;

            // Thruster Plume & Light under aft hull
            var plumeGo = new GameObject("ThrusterPlume");
            plumeGo.transform.SetParent(ship, false);
            plumeGo.transform.localPosition = new Vector3(0f, -0.5f, -3.5f);
            var plumePs = plumeGo.AddComponent<ParticleSystem>();
            var main = plumePs.main;
            main.playOnAwake = false;
            main.startSpeed = 14f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.8f, 1.8f);
            main.startLifetime = 1.1f;
            main.startColor = new Color(1.0f, 0.62f, 0.22f, 0.9f);
            var shape = plumePs.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 12f;
            shape.rotation = new Vector3(90f, 0f, 0f);
            plumeGo.GetComponent<ParticleSystemRenderer>().material = new Material(Shader.Find("Particles/Standard Unlit")) { color = new Color(1f, 0.65f, 0.25f) };

            var thrusterLightGo = new GameObject("ThrusterLight");
            thrusterLightGo.transform.SetParent(ship, false);
            thrusterLightGo.transform.localPosition = new Vector3(0f, -1.2f, -3.5f);
            var tLight = thrusterLightGo.AddComponent<Light>();
            tLight.type = LightType.Point;
            tLight.color = new Color(1.0f, 0.58f, 0.20f);
            tLight.range = 35f;
            tLight.intensity = 0f;

            // Distant Interdimensional Rift in upper sky
            var rift = EnvironmentMeshFactory.CreateTorusRing("OrbitalRift", null, new Vector3(0f, 120f, 30f), 18f, 0.9f, goldAccentMat, Quaternion.Euler(90f, 0f, 0f));
            rift.SetActive(false);

            // Camera anchors
            var cockpitCam = new GameObject("CockpitCamAnchor").transform;
            cockpitCam.SetParent(ship, false);
            cockpitCam.localPosition = new Vector3(0f, 2.0f, 1.4f);
            cockpitCam.localRotation = Quaternion.Euler(6f, 0f, 0f);

            var exteriorCam = new GameObject("ExteriorCamAnchor").transform;
            exteriorCam.position = new Vector3(14f, 6f, -14f);

            var launchSeq = new GameObject("SpacecraftLaunchSequence").AddComponent<SpacecraftLaunchSequence>();
            launchSeq.Configure(ship, plumePs, tLight, cockpitCam, exteriorCam, rift.transform);

            // Interactables inside Cockpit
            var navPanel = EnvironmentMeshFactory.CreateBox("NavStarMap", ship, new Vector3(-2.1f, 1.2f, 1.5f), new Vector3(0.7f, 1.1f, 1.4f), interiorMat, true);
            navPanel.AddComponent<InteractableObject>().ConfigureInspect(
                "Inspect Navigation Star Map", "Aris",
                new[] { "Telemetry locked on the orbital rift. Once we pass the threshold, Earth's radio won't reach us." });

            var enginePanel = EnvironmentMeshFactory.CreateBox("EnginePanel", ship, new Vector3(2.1f, 1.2f, 1.5f), new Vector3(0.7f, 1.1f, 1.4f), interiorMat, true);
            enginePanel.AddComponent<InteractableObject>().ConfigureInspect(
                "Check Fusion Thrusters", "Aris",
                new[] { "Propellant nominal. Thermal shields pressurized. Aether-IV is ready for ignition." });

            var pilotSeat = EnvironmentMeshFactory.CreateBox("PilotChair", ship, new Vector3(0f, 0.7f, 2.3f), new Vector3(0.95f, 1.1f, 0.95f), goldAccentMat, true);
            pilotSeat.AddComponent<InteractableObject>().ConfigureCustom(
                "Strap Into Pilot Seat & Launch",
                () => launchSeq.BeginLaunchSequence());

            var player = EnvironmentMeshFactory.SpawnProtagonist(new Vector3(0f, 0.3f, -2.5f), 0f);
            camCtrl.SetTarget(player.transform, 3.2f);
            EnsureGameplayManagers(player.transform);

            MissionManager.EnsureInstance().SetObjective(ChapterObjectiveId.InspectCockpitAndLaunch);
        }

        // ==================== SCENE 5: PARADOX MARKET ====================
        private void BuildParadoxMarketScene()
        {
            AudioManager.EnsureInstance().PlayMusic("paradox_cosmic", 1.8f);
            AudioManager.EnsureInstance().StopAmbient();

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogColor = new Color(0.015f, 0.02f, 0.045f);
            RenderSettings.fogDensity = 0.010f;
            RenderSettings.ambientLight = new Color(0.14f, 0.17f, 0.26f);

            var camCtrl = EnsureCamera();
            UnityEngine.Camera.main.backgroundColor = new Color(0.01f, 0.012f, 0.025f);
            UnityEngine.Camera.main.clearFlags = CameraClearFlags.SolidColor;

            var obsidianMat = EnvironmentMeshFactory.CreateLitMaterial(new Color(0.08f, 0.09f, 0.14f), 0.7f, 0.75f);
            var goldMat = EnvironmentMeshFactory.CreateLitMaterial(new Color(0.96f, 0.78f, 0.34f), 0.75f, 0.9f, new Color(1.1f, 0.82f, 0.28f));
            var blueMat = EnvironmentMeshFactory.CreateLitMaterial(new Color(0.24f, 0.72f, 1.0f), 0.65f, 0.9f, new Color(0.25f, 0.78f, 1.35f));
            var voidBlackMat = EnvironmentMeshFactory.CreateLitMaterial(Color.black, 0f, 0f, Color.black);

            var env = new GameObject("ParadoxMarketEnv").transform;

            // Luminous Floating Causeway & Central Amphitheater Dais
            EnvironmentMeshFactory.CreateBox("Causeway", env, new Vector3(0f, -0.5f, 18f), new Vector3(8.5f, 1f, 52f), obsidianMat, true);
            EnvironmentMeshFactory.CreateBox("CausewayTrimL", env, new Vector3(-4.2f, 0.05f, 18f), new Vector3(0.25f, 0.15f, 52f), goldMat, false);
            EnvironmentMeshFactory.CreateBox("CausewayTrimR", env, new Vector3(4.2f, 0.05f, 18f), new Vector3(0.25f, 0.15f, 52f), blueMat, false);
            EnvironmentMeshFactory.CreateCylinder("CentralDais", env, new Vector3(0f, -0.45f, 48f), new Vector3(13f, 0.5f, 13f), obsidianMat, true);

            // Massive Floating Impossible Monoliths & Cosmic Structures
            Vector3[] monolithPositions =
            {
                new Vector3(-18f, 9f, 14f), new Vector3(20f, 12f, 22f),
                new Vector3(-24f, 16f, 38f), new Vector3(24f, 14f, 46f),
                new Vector3(-14f, 22f, 62f), new Vector3(16f, 20f, 64f)
            };
            for (int i = 0; i < monolithPositions.Length; i++)
            {
                var mono = EnvironmentMeshFactory.CreateBox($"FloatingMonolith_{i}", env, monolithPositions[i],
                    new Vector3(3.2f + (i % 2) * 1.4f, 14f + i * 2f, 3.2f), (i % 2 == 0) ? obsidianMat : goldMat, false,
                    Quaternion.Euler(8f * i, 22f * i, 12f));
                mono.AddComponent<ParadoxFloatingObject>().Configure(0.75f, 0.45f + i * 0.06f, new Vector3(0f, 4f - i * 0.5f, 0f));
            }

            // Three Explorable Cosmic Portals representing other civilizations
            CreateMarketPortal(env, "Portal_Gravity", new Vector3(-6.2f, 0f, 12f), "Examine Gravitational Universe Portal",
                "Civilization I — Architects of Mass",
                new[]
                {
                    "Through the blue shimmer float cities without foundations, suspended over starlit oceans.",
                    "Inscription: 'They mastered gravity itself—and paid by surrendering the warmth of physical weight.'"
                },
                blueMat, obsidianMat);

            CreateMarketPortal(env, "Portal_Crystal", new Vector3(6.2f, 0f, 22f), "Examine Crystalline Universe Portal",
                "Civilization II — The Silent Lattice",
                new[]
                {
                    "Towers of unbreakable golden crystal rise into a violet sky.",
                    "Inscription: 'Unshattered hulls forged from living quartz—purchased with a century of silence.'"
                },
                goldMat, obsidianMat);

            CreateMarketPortal(env, "Portal_Bio", new Vector3(-6.2f, 0f, 32f), "Examine Biological Universe Portal",
                "Civilization III — The Adaptive Canopy",
                new[]
                {
                    "Bioluminescent forests breathe gently in toxic storms without harm.",
                    "Inscription: 'Bodies that thrive on any world—bought by forgetting the faces of their ancestors.'"
                },
                blueMat, obsidianMat);

            // THE FORMLESS ONE at (0, 5.2, 54)
            var formlessRoot = new GameObject("TheFormlessOne").transform;
            formlessRoot.SetParent(env, false);
            formlessRoot.localPosition = new Vector3(0f, 5.2f, 54f);

            var voidCore = EnvironmentMeshFactory.CreateSphere("VoidCore", formlessRoot, Vector3.zero, Vector3.one * 3.2f, voidBlackMat);
            var rings = new List<Transform>
            {
                EnvironmentMeshFactory.CreateTorusRing("EventHorizon_0", formlessRoot, Vector3.zero, 3.6f, 0.07f, goldMat).transform,
                EnvironmentMeshFactory.CreateTorusRing("EventHorizon_1", formlessRoot, Vector3.zero, 4.4f, 0.06f, blueMat, Quaternion.Euler(48f, 15f, 0f)).transform,
                EnvironmentMeshFactory.CreateTorusRing("EventHorizon_2", formlessRoot, Vector3.zero, 5.3f, 0.05f, goldMat, Quaternion.Euler(-38f, 40f, 22f)).transform
            };

            var shards = new List<Transform>();
            for (int s = 0; s < 10; s++)
            {
                var shard = EnvironmentMeshFactory.CreateBox($"OrbitShard_{s}", formlessRoot, Vector3.zero,
                    new Vector3(0.28f, 0.72f, 0.28f), (s % 2 == 0) ? goldMat : blueMat, false);
                shards.Add(shard.transform);
            }

            var auraLightGo = new GameObject("FormlessAuraLight");
            auraLightGo.transform.SetParent(formlessRoot, false);
            var auraLight = auraLightGo.AddComponent<Light>();
            auraLight.type = LightType.Point;
            auraLight.color = new Color(0.45f, 0.72f, 1.0f);
            auraLight.range = 34f;
            auraLight.intensity = 4.5f;

            formlessRoot.gameObject.AddComponent<FormlessOneVisuals>().Configure(voidCore.transform, rings, shards, auraLight);

            // Player spawn at start of causeway
            var player = EnvironmentMeshFactory.SpawnProtagonist(new Vector3(0f, 0.1f, -3f), 0f);
            camCtrl.SetTarget(player.transform, 4.8f);

            // Formless One Encounter trigger at dais
            var encounter = new GameObject("FormlessOneEncounter").AddComponent<FormlessOneEncounter>();
            encounter.Configure(formlessRoot, player.transform);

            var daisInteract = EnvironmentMeshFactory.CreateBox("FormlessAltarFocus", env, new Vector3(0f, 0.6f, 47f), new Vector3(3.2f, 1.2f, 2.0f), goldMat, true);
            daisInteract.AddComponent<InteractableObject>().ConfigureCustom(
                "Address The Formless One",
                () => encounter.BeginEncounter());

            EnsureGameplayManagers(player.transform);
            MissionManager.EnsureInstance().SetObjective(ChapterObjectiveId.ExploreParadoxMarket);
        }

        private static void CreateMarketPortal(Transform parent, string name, Vector3 pos, string prompt, string speaker, string[] lines, Material ringMat, Material baseMat)
        {
            var p = new GameObject(name).transform;
            p.SetParent(parent, false);
            p.localPosition = pos;

            EnvironmentMeshFactory.CreateCylinder("Base", p, new Vector3(0f, 0.2f, 0f), new Vector3(2.8f, 0.2f, 2.8f), baseMat, true);
            var ring = EnvironmentMeshFactory.CreateTorusRing("PortalArch", p, new Vector3(0f, 2.6f, 0f), 2.1f, 0.11f, ringMat, Quaternion.Euler(90f, 0f, 0f));
            ring.AddComponent<ParadoxFloatingObject>().Configure(0.18f, 1.1f, new Vector3(0f, 0f, 12f));

            var lightGo = new GameObject("PortalLight");
            lightGo.transform.SetParent(p, false);
            lightGo.transform.localPosition = new Vector3(0f, 2.5f, 0f);
            var l = lightGo.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = ringMat.color;
            l.range = 10f;
            l.intensity = 2.5f;

            p.gameObject.AddComponent<InteractableObject>().ConfigureInspect(prompt, speaker, lines, "", ChapterObjectiveId.MeetFormlessOne);
        }
    }
}
