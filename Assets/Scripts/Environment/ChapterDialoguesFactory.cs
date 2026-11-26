using UnityEngine;
using ParadoxMarket.Core;
using ParadoxMarket.Dialogue;

namespace ParadoxMarket.Environment
{
    /// <summary>
    /// Loads ScriptableObject DialogueData from Resources or builds deterministic chapter conversations cleanly.
    /// </summary>
    public static class ChapterDialoguesFactory
    {
        public static DialogueData GetMayaOpeningDialogue()
        {
            var loaded = Resources.Load<DialogueData>("Data/Dialogues/MayaOpeningDialogue");
            if (loaded != null && loaded.lines != null && loaded.lines.Count > 0) return loaded;

            var data = ScriptableObject.CreateInstance<DialogueData>();
            data.conversationId = "maya_opening";
            data.completionFlag = "talked_to_maya";
            data.grantItemId = "MayaCompass";
            data.setObjectiveOnComplete = ChapterObjectiveId.TravelToFacility;

            data.lines.Add(new DialogueLine
            {
                speakerName = "Maya",
                text = "Papa, are you really going to space?"
            });
            data.lines.Add(new DialogueLine
            {
                speakerName = "Aris",
                text = "I have to find something."
            });
            data.lines.Add(new DialogueLine
            {
                speakerName = "Maya",
                text = "What?"
            });
            data.lines.Add(new DialogueLine
            {
                speakerName = "Aris",
                text = "A place where we can all live without being afraid.",
                choices =
                {
                    new DialogueChoice
                    {
                        choiceText = "\"Somewhere green, where the sky is blue again.\"",
                        memoryKey = "future_vision",
                        memoryValue = "blue_sky",
                        responseSpeaker = "Aris",
                        responseLine = "Somewhere green, where the sky is blue again—and no dust storms ever reach your window.",
                        followUpSpeaker = "Maya",
                        followUpLine = "I've only ever seen blue skies in your old photographs."
                    },
                    new DialogueChoice
                    {
                        choiceText = "\"A world where you won't need a dust mask outside.\"",
                        memoryKey = "future_vision",
                        memoryValue = "clean_air",
                        responseSpeaker = "Aris",
                        responseLine = "A world where you can breathe clean air and run through tall grass without coughing.",
                        followUpSpeaker = "Maya",
                        followUpLine = "That sounds like a story from before the blight."
                    }
                }
            });
            data.lines.Add(new DialogueLine
            {
                speakerName = "Maya",
                text = "Papa, will there be a place where I can grow old without worrying about tomorrow?"
            });
            data.lines.Add(new DialogueLine
            {
                speakerName = "Aris",
                text = "I'll search every star until I find it."
            });
            data.lines.Add(new DialogueLine
            {
                speakerName = "Maya",
                text = "Will you come back?",
                choices =
                {
                    new DialogueChoice
                    {
                        choiceText = "\"I promise.\"",
                        memoryKey = "daughter_promise",
                        memoryValue = "gentle",
                        responseSpeaker = "Aris",
                        responseLine = "I promise.",
                        followUpSpeaker = "Maya",
                        followUpLine = "Take my brass compass. Even if the needle spins in space... remember where home is."
                    },
                    new DialogueChoice
                    {
                        choiceText = "\"No matter how far it is, I'm coming home to you.\"",
                        memoryKey = "daughter_promise",
                        memoryValue = "fierce",
                        responseSpeaker = "Aris",
                        responseLine = "No matter how far I have to fly, nothing will keep me from coming home to you.",
                        followUpSpeaker = "Maya",
                        followUpLine = "Then keep my compass in your flight pocket. It'll point you back to me."
                    }
                }
            });

            return data;
        }
    }
}
