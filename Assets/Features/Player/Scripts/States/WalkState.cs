
using JRPG.Features.Core;
using JRPG.Features.Player.Movement;
using JRPG.Systems;
using UnityEngine;
using Zenject;

namespace JRPG.Features.Player.States
{
    public class WalkState : IState
    {
        [Inject]
        private InputManager _inputManager;

        [Inject]
        private MovementController _movementController;

        [Inject]
        private StateMachine _stateMachine;

        public void CheckTransition()
        {
            if (_inputManager.Movement == Vector2.zero)
            {
                _stateMachine.SetState<IdleState>();
            }
        }

        public void UpdateLogic()
        {
            Debug.Log("WalkState");
        }

        public void UpdatePhysics()
        {
            _movementController.Move();
        }
    }
}

