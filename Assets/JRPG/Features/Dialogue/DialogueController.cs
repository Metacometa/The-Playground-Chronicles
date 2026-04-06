using JRPG.Core.Events;
using UnityEngine;
using Zenject;

namespace JRPG.Features.Dialogue
{
    public class DialogueController : MonoBehaviour
    {
        [Inject]
        private DialogueView _view;

        [Inject]
        private EventBus _eventBus;

        private void Awake()
        {
            _eventBus.Subscribe<OnDialogueStarted>(StartDialogue);
        }

        private void StartDialogue(OnDialogueStarted dialogueEvent)
        {
            
        }
    }
}