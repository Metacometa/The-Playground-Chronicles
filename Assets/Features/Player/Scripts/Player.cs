using Zenject;
using UnityEngine;
using JRPG.Systems;

namespace JRPG.Features.Player
{
    public class Player : MonoBehaviour
    {
        [Inject] 
        private Movement _movement;

        [Inject]
        private InputManager _inputManager;

        private void Awake()
        {
            
        }

        private void Update()
        {
            // Context.State?.UpdateLogic();
            // state?.UpdateLogic();
        }

        private void FixedUpdate()
        {
            // Context.State?.UpdatePhysics();
            // state?.UpdatePhysics();
        }
    }
}

