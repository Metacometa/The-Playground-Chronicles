using UnityEngine;

namespace JRPG.Features.Player.Movement
{
    [CreateAssetMenu(fileName = "PlayerMovement", menuName = "Configs/Player Movement")]
    public class PlayerMovementConfig : ScriptableObject
    {
        public float MoveSpeed;
    }
}
