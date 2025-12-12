using Zenject;
using UnityEngine;
using JRPG.Features.Core;
using JRPG.Features.Player.States;

namespace JRPG.Features.Player
{
    public class Player : MonoBehaviour
    {
        [Inject]
        private StateMachine _stateMachine;

        // [Inject]
        // public void Construct(StateMachine stateMachine)
        // {
        //     _stateMachine = stateMachine;
        //     // _stateMachine.SetState<IdleState>();
        // }

        private void Update()
        {
            _stateMachine.UpdateLogic();
        }

        private void FixedUpdate()
        {
            _stateMachine.UpdatePhysics();
        }
    }
}

