using JRPG.Features.Core;
using UnityEngine;
using Zenject;

namespace JRPG.Features.Player.Movement
{
    public class Movement : IMovement
    {
        public void Tick(Vector2 direction, Rigidbody2D rb)
        {
            rb.linearVelocity = direction * Time.deltaTime * 100f;
        }
    }
}

