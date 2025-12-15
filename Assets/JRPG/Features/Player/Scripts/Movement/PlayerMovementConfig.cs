using UnityEngine;

namespace JRPG.Features.Player.Movement
{
    [CreateAssetMenu(fileName = "NewPlayerMovement", menuName = "JRPG/Configs/Player Movement")]
    public class PlayerMovementConfig : ScriptableObject
    {
        public float MoveSpeed;
    }
}
