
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

        [Inject]
        private Animator _animator;

        public void CheckTransition()
        {
            if (_inputManager.Movement == Vector2.zero)
            {
                _stateMachine.SetState<IdleState>();
            }
        }

        public void Exit()
        {
            _movementController.Move();
        }

        public void UpdateLogic()
        {
            _animator.SetFloat("Speed", _inputManager.Movement.magnitude);
        }

        public void UpdatePhysics()
        {
            _movementController.Move();
        }
    }
}

