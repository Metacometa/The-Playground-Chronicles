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

        [Inject]
        private SpriteRenderer _sprite;

        public void Move()
        {
            var movement = _inputManager.Movement;

            if (movement.x < 0f) _sprite.flipX = true;
            else if (movement.x > 0f) _sprite.flipX = false;

            _movement.Tick(movement, _rb);
        }
    }
}

