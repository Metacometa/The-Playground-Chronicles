using System.Collections.Generic;
using UnityEngine;

namespace JRPG.Features.Dialogue
{
    [CreateAssetMenu(fileName = "NewDialogue", menuName = "JRPG/Dialogue/Dialogue")]
    public class DialogueData : ScriptableObject
    {
        public List<DialogueNode> Nodes;
    }
}