using UnityEngine; 

namespace JRPG.Systems
{
    public class InputManager : MonoBehaviour
    {
        public Vector2 Movement { get; private set; }

        private InputSystem_Actions _inputSystem;

        private void Awake()
        {
            _inputSystem = new InputSystem_Actions();
            _inputSystem.Gameplay.Enable();

            Movement = Vector3.zero;
        }

        private void Update()
        {
            Movement = _inputSystem.Gameplay.Movement.ReadValue<Vector2>();
            
        }
    }
}
