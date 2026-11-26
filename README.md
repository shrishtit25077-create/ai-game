# THE PARADOX MARKET
### *Every universe has something to offer. Every opportunity has a price.*

Playable **Chapter I** 3D science-fiction adventure prototype built for **Unity 6** (C#).

---

## 1. Story & Playable Sequences

Year **2089**. Earth's ecosystems are collapsing under crop blight and relentless dust storms; corn is among the last viable crops. You play as **Dr. Aris Vance**, a gravitational physicist and spacecraft pilot joining an expedition across an unexplained dimensional bridge.

Chapter I includes all **5 connected playable sequences**:

1. **The Last Harvest** (`Earth.unity`): Cinematic sweep over the dying 2089 cornfields, third-person exploration of the blighted crops, empty atmospheric water traps, and flight crate.
2. **The Family** (`Earth.unity`): Emotional conversation inside the farmhouse with Aris's daughter **Maya** (and optional dialogue with **Elena**), player dialogue choices persisted into `CharacterMemoryStore`, and receiving Maya's **Brass Compass**.
3. **The Discovery** (`ResearchFacility.unity`): Underground gravitational laboratory housing a three-ring anomaly core. Inspect logs and solve the interactive **Gravitational Array Calibration** puzzle (matching Frequency `42.0 Hz`, Phase `135°`, and Gain `7.5 G` on a live dual-waveform display with pitch-reactive audio).
4. **The Departure** (`Spacecraft.unity`): Explore the interior of **Aether-IV**, inspect navigation & fusion systems, and take the pilot seat to trigger the cinematic launch sequence (control room radio dialogue, T-minus countdown, thruster ignition, camera shake, atmospheric ascent into orbital rift).
5. **The Paradox Market** (`ParadoxMarket.unity`): Explore an interdimensional obsidian-and-gold causeway lined with cosmic portals to three alien civilizations, culminating in the encounter with **The Formless One**—represented as a non-human void core surrounded by bent-light event horizon rings and orbiting shards—ending with **`FIRST EXCHANGE AVAILABLE`** and the **`THE PARADOX MARKET`** title card.

---

## 2. How to Open & Play in Unity 6

1. Open **Unity Hub** and click **Add -> Add project from disk**.
2. Select this project folder: `/Users/shrishtitiwari/Documents/game`.
3. Open with **Unity 6 (`6000.0.32f1` or any Unity 6 LTS release)**.
4. Wait for Unity to import `Packages/manifest.json` (`com.unity.inputsystem`, `com.unity.ugui`) and compile all C# scripts.
5. Open **`Assets/Scenes/MainMenu/MainMenu.unity`** (or use menu **`Paradox Market -> Play From Main Menu`**) and press **Play**.

> **Tip**: All 5 scenes are registered in `ProjectSettings/EditorBuildSettings.asset`, and each scene also includes a self-sufficient `SceneBootstrap` so you can press Play directly in any scene for testing.

---

## 3. Controls

| Action | Input |
| :--- | :--- |
| Move | `W A S D` or Arrow Keys |
| Run / Sprint | Hold `Left Shift` |
| Camera Orbit | `Mouse` |
| Interact / Inspect / Talk | `E` or `F` |
| Advance Dialogue | `Space`, `Enter`, `E`, or Left Click |
| Select Dialogue Choice | `1`, `2`, `3` or Click Choice Button |
| Pause / Resume | `Escape` |

---

## 4. Project Architecture

```text
Assets/
  Art/
    Materials/          # Lit & emissive .mat assets
    Textures/           # Procedural PNG textures (soil, corn, hull, hologram, portal)
  Audio/
    Music/              # earth_melancholy.wav, facility_tension.wav, paradox_cosmic.wav
    SFX/                # wind_dust, footsteps_dirt, anomaly_hum, countdown_beep, engine_ignite, etc.
    Voice/              # radio_static.wav, formless_resonance.wav
  Editor/               # ParadoxProjectBuilder.cs (Unity menu utilities)
  Prefabs/              # Characters & Environment prefabs
  Resources/Data/       # AudioRegistry.asset, Chapter1Missions.asset, MayaOpeningDialogue.asset
  Scenes/               # MainMenu, Earth, ResearchFacility, Spacecraft, ParadoxMarket
  Scripts/
    AI/                 # OptionalAIService, ScriptedFallbackAIProvider, LocalOrHttpLLMProvider, CharacterMemoryStore
    Camera/             # CameraController (3rd-person orbit, collision, cinematic cuts, shake)
    Cinematics/         # CinematicManager, EarthOpeningCinematic, SpacecraftLaunchSequence, FormlessOneEncounter
    Dialogue/           # DialogueData (ScriptableObject), DialogueNode, DialogueManager
    Environment/        # SceneBootstrap, EnvironmentMeshFactory, CornSway, DustStormController, AnomalyVisualizer, FormlessOneVisuals
    GameManager/        # GameManager, GameState, InputHelper, SaveSystem, AudioManager, AudioRegistry, SceneTransitionManager
    Interaction/        # IInteractable, InteractableObject, InteractionManager
    Missions/           # MissionData (ScriptableObject), MissionManager
    Player/             # PlayerController (CharacterController + procedural gait)
    Puzzles/            # GravitationalPuzzleController, PuzzleManager
    UI/                 # MainMenuController, HUDController, PuzzleUIController
```

---

## 5. Offline Play & Optional AI Architecture

- **100% Playable Offline**: No API keys or internet access are required. `ScriptedFallbackAIProvider` drives all dialogue reliably offline.
- **Deterministic Core**: Inventory, puzzle validation, mission progression, and save state are strictly controlled by deterministic C# classes (`GameManager`, `MissionManager`, `GravitationalPuzzleController`, `SaveSystem`).
- **Optional Local/HTTP LLM**: In the Main Menu **Settings**, you can toggle *Optional Local LLM Dialogue Enrichment* (defaults to `http://localhost:11434/api/generate` via `LocalOrHttpLLMProvider`). If unreachable, `OptionalAIService` falls back seamlessly to scripted dialogue with zero interruption.
