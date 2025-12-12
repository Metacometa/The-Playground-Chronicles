using JRPG.Features.Core;

namespace JRPG.Features.Player
{
    public class Context
    {
        // public Movement Movement { get; set; }
        public IState State { get; set; }

        // public Context SetMovement(Movement movement)
        // {
        //     Movement = movement;
        //     return this;
        // }

        public Context SetState(IState state)
        {
            State = state;
            return this;
        }


// сделать паттерн строитель, сделать единую точку входа в игру, который будет менеджментить
        // private void Awake()
        // {
        //     // if (Instance == null) 
        //     //     Instance = this;
        //     // else
        //     //     Destroy(gameObject);
        // }
    }
}

