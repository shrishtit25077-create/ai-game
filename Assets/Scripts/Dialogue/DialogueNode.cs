using System;
using System.Collections.Generic;
using ParadoxMarket.Core;

namespace ParadoxMarket.Dialogue
{
    [Serializable]
    public class DialogueChoice
    {
        public string choiceText;
        public string memoryKey;
        public string memoryValue;
        public string responseSpeaker = "Aris";
        public string responseLine;
        public string followUpSpeaker;
        public string followUpLine;
        public int jumpToLineIndex = -1;
    }

    [Serializable]
    public class DialogueLine
    {
        public string speakerName;
        public string text;
        public string audioCueKey;
        public string focusTargetName;
        public bool allowOptionalAiEnrichment;
        public List<DialogueChoice> choices = new List<DialogueChoice>();
    }
}
