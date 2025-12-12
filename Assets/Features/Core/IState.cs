namespace JRPG.Features.Core
{
    public interface IState
    {
        void Enter() {}
        void Exit() {}
        void UpdateLogic();
        void UpdatePhysics();
        void CheckTransition();
    }
}