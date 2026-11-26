using System.Collections.Generic;
using UnityEngine;
using ParadoxMarket.Core;

namespace ParadoxMarket.Dialogue
{
    /// <summary>
    /// Reusable ScriptableObject holding a structured dialogue conversation.
    /// </summary>
    [CreateAssetMenu(fileName = "NewDialogue", menuName = "Paradox Market/Dialogue Data")]
    public class DialogueData : ScriptableObject
    {
        public string conversationId;
        public string completionFlag;
        public string grantItemId;
        public ChapterObjectiveId setObjectiveOnComplete = ChapterObjectiveId.None;
        public List<DialogueLine> lines = new List<DialogueLine>();
    }
}
