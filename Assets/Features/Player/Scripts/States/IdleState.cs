using JRPG.Features.Core;
using JRPG.Features.Player.Movement;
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

        [Inject]
        private Animator _animator;

        public void CheckTransition()
        {
            if (_inputManager.Movement != Vector2.zero)
            {
                _stateMachine.SetState<WalkState>();
            }
        }

        public void UpdateLogic()
        {
            _animator.SetFloat("Speed", 0f);
        }

        public void UpdatePhysics()
        {
        }
    }
}