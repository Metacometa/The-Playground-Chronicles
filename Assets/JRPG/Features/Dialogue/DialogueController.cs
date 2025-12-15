using UnityEngine;
using Zenject;

namespace JRPG.Features.Dialogue
{
    public class DialogueController : MonoBehaviour
    {
        [Inject]
        private DialogueView _view;

        
    }
}