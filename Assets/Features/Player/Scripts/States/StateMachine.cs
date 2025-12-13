
using System;
using System.Collections.Generic;
using System.Diagnostics;
using JRPG.Features.Core;
using Zenject;

namespace JRPG.Features.Player.States
{
    public class StateMachine
    {
        private IState _state;

        private readonly Dictionary<Type, IState> _states = new();

        [Inject]
        public void Construct(
            IdleState idleState, 
            WalkState walkState)
        {
            _states.Add(typeof(IdleState), idleState);
            _states.Add(typeof(WalkState), walkState);

            _state = idleState;
        }

        public void UpdateLogic()
        {
            _state.CheckTransition();
            _state.UpdateLogic();
        }
        public void UpdatePhysics() => _state.UpdatePhysics();
        
        public void SetState<T>() where T : IState
        {
            _state.Exit();

            if (_states.TryGetValue(typeof(T), out IState outState))
            {
                _state = outState;
                _state.Enter();   
            }
        }
    }
}

