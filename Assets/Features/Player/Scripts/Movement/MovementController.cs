using JRPG.Features.Core;
using JRPG.Systems;
using UnityEngine;
using Zenject;

namespace JRPG.Features.Player.Movement
{
    public class MovementController
    {
        [Inject]
        private IMovement _movement;

        [Inject]
        private InputManager _inputManager;

        [Inject]
        private Rigidbody2D _rb;

        public void Move()
        {
            _movement.Tick(_inputManager.Movement, _rb);
        }
    }
}

