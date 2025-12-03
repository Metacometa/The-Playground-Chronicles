using UnityEngine;

namespace JRPG.Systems
{
    public class InputManager : MonoBehaviour
    {
        public static InputManager Instance { get; private set; }

        // private In

        private void Awake()
        {
            if (Instance == null) 
                Instance = this;
            else
                Destroy(gameObject);
        }

        private void Update()
        {
            
        }
    }
}
