using JRPG.Features.Core;
using UnityEngine;
using Zenject;

namespace JRPG.Features.Player.Movement
{
    public class Movement : IMovement
    {
        [Inject]
        private PlayerMovementConfig _playerMovementConfig;

        public void Tick(Vector2 direction, Rigidbody2D rb)
        {
            rb.linearVelocity = direction * _playerMovementConfig.MoveSpeed;
        }
    }
}

