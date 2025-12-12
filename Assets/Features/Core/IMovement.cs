using UnityEngine;

namespace JRPG.Features.Core
{
    public interface IMovement
    {
        /// <summary>
        /// Apply movement logic. Should be called from FixedUpdate
        /// </summary>
        void Tick(Vector2 direction, Rigidbody2D rb);
    }
}