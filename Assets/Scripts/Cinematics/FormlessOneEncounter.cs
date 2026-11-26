using System.Collections;
using UnityEngine;
using ParadoxMarket.AI;
using ParadoxMarket.CameraSystem;
using ParadoxMarket.Core;
using ParadoxMarket.Dialogue;
using ParadoxMarket.Missions;

namespace ParadoxMarket.Cinematics
{
    /// <summary>
    /// Sequence 5 culminating encounter with The Formless One and Chapter 1 ending card.
    /// </summary>
    public class FormlessOneEncounter : MonoBehaviour
    {
        private Transform _formlessCore;
        private Transform _player;
        private bool _triggered;

        public void Configure(Transform formlessCore, Transform player)
        {
            _formlessCore = formlessCore;
            _player = player;
        }

        public void BeginEncounter()
        {
            if (_triggered) return;
            _triggered = true;
            StartCoroutine(EncounterRoutine());
        }

        private IEnumerator EncounterRoutine()
        {
            var gm = GameManager.EnsureInstance();
            gm.SetPhase(GamePhase.Cinematic);
            var cin = CinematicManager.EnsureInstance();
            var cam = CameraController.Instance;

            cin.SetLetterbox(true, 0.8f);
            AudioManager.EnsureInstance().PlaySfx("formless_resonance", 0.9f);

            if (cam != null && _formlessCore != null && _player != null)
            {
                Vector3 sideCam = _player.position + new Vector3(-5.2f, 2.4f, -4.5f);
                cam.SetCinematicFocus(sideCam, _formlessCore, 2.5f);
            }

            yield return new WaitForSeconds(1.2f);
            cin.SetLetterbox(false, 0.4f);

            var data = BuildFormlessDialogue();
            bool done = false;
            DialogueManager.EnsureInstance().StartDialogue(data, () => done = true);
            while (!done)
            {
                yield return null;
            }

            gm.SetPhase(GamePhase.Ending);
            MissionManager.EnsureInstance().SetObjective(ChapterObjectiveId.ChapterComplete);
            gm.SetFlag("chapter_1_complete");
            gm.SaveCurrentProgress();

            // Display "FIRST EXCHANGE AVAILABLE" then fade to black and show final title card
            var trans = SceneTransitionManager.EnsureInstance();
            yield return trans.FadeToBlack(1.6f, "FIRST EXCHANGE AVAILABLE", "A habitable world awaits—at a price not yet spoken.");
            yield return new WaitForSecondsRealtime(3.2f);

            yield return trans.FadeToBlack(1.4f, "THE PARADOX MARKET", "Some prices cannot be measured.");
            yield return new WaitForSecondsRealtime(4.0f);

            if (cam != null) cam.ClearCinematicShot();
            yield return trans.FadeFromBlack(0.6f);
            gm.ReturnToMainMenu();
        }

        private static DialogueData BuildFormlessDialogue()
        {
            var data = ScriptableObject.CreateInstance<DialogueData>();
            data.conversationId = "formless_one_first_encounter";

            bool hasCompass = GameManager.EnsureInstance().HasItem("MayaCompass");
            string promise = CharacterMemoryStore.EnsureInstance().GetMemory("daughter_promise", "gentle");

            data.lines.Add(new DialogueLine
            {
                speakerName = "The Formless One",
                text = "You have travelled far to find something you cannot create.",
                audioCueKey = "formless_resonance"
            });
            data.lines.Add(new DialogueLine
            {
                speakerName = "Aris",
                text = "I need a future for my people."
            });
            data.lines.Add(new DialogueLine
            {
                speakerName = "The Formless One",
                text = "Every future requires something to be left behind."
            });

            if (hasCompass)
            {
                data.lines.Add(new DialogueLine
                {
                    speakerName = "The Formless One",
                    text = promise == "fierce"
                        ? "You hold a child's brass compass, and a vow spoken against the storm that no distance could hold you back."
                        : "You hold a child's brass compass, and a gentle promise whispered in a dying house.",
                    allowOptionalAiEnrichment = true
                });
            }

            data.lines.Add(new DialogueLine
            {
                speakerName = "Aris",
                text = "What do you want?"
            });

            var choiceLine = new DialogueLine
            {
                speakerName = "The Formless One",
                text = "That depends on what you believe is worth keeping.",
                choices =
                {
                    new DialogueChoice
                    {
                        choiceText = "Name your price. Earth is out of time.",
                        memoryKey = "formless_stance",
                        memoryValue = "pragmatic",
                        responseSpeaker = "Aris",
                        responseLine = "Name your price. Earth is out of time.",
                        followUpSpeaker = "The Formless One",
                        followUpLine = "Urgency is the heaviest currency of all."
                    },
                    new DialogueChoice
                    {
                        choiceText = "What have the other worlds given you?",
                        memoryKey = "formless_stance",
                        memoryValue = "curious",
                        responseSpeaker = "Aris",
                        responseLine = "What have the other civilizations given you?",
                        followUpSpeaker = "The Formless One",
                        followUpLine = "Gravity surrendered its stillness. Crystal surrendered its voice. Flesh surrendered its memory."
                    },
                    new DialogueChoice
                    {
                        choiceText = "I won't trade away who we are.",
                        memoryKey = "formless_stance",
                        memoryValue = "defiant",
                        responseSpeaker = "Aris",
                        responseLine = "Whatever the cost, I won't trade away who we are.",
                        followUpSpeaker = "The Formless One",
                        followUpLine = "Then you will discover what remains when survival demands an answer."
                    }
                }
            };
            data.lines.Add(choiceLine);

            data.lines.Add(new DialogueLine
            {
                speakerName = "The Formless One",
                text = "Beyond the seventh arch waits a world of clean rain and unbroken soil. Return when you are ready to weigh its price."
            });

            return data;
        }
    }
}
