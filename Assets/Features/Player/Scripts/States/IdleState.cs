using JRPG.Features.Core;
using JRPG.Systems;
using UnityEngine;
using Zenject;

namespace JRPG.Features.Player.States
{
    public class IdleState : IState
    {
        [Inject]
        private InputManager _inputManager;

        [Inject]
        private StateMachine _stateMachine;

        public void CheckTransition()
        {
            if (_inputManager.Movement != Vector2.zero)
            {
                _stateMachine.SetState<WalkState>();
            }
        }

        public void UpdateLogic()
        {
            Debug.Log("IdleState");
        }

        public void UpdatePhysics()
        {

        }
    }
}