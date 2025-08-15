using CodeBase.Infrastructure.States;

namespace CodeBase.Infrastructure.StateMachine
{
    public interface IStateWithGameStateMachine
    {
        void SetGameStateMachine(IGameStateMachine gameStateMachine);
    }
}
