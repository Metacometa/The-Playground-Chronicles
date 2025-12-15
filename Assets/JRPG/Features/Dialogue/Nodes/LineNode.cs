using TMPro;
using UnityEngine;

namespace JRPG.Features.Dialogue
{
    [CreateAssetMenu(fileName = "NewLineNode", menuName = "JRPG/Dialogue/LineNode")]
    public class LineNode : DialogueNode
    {
        public string SpeakerId;
        public string Text;
    }
}