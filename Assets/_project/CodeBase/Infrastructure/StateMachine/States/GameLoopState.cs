using CodeBase.Infrastructure.States;
using CodeBase.Infrastructure.StateMachine;
using VContainer;
using VContainer.Unity;

namespace CodeBase.Infrastructure.StateMachine.States
{
    public class GameLoopState: IState, IStateWithGameStateMachine
    {
        private IGameStateMachine _gameStateMachine;

        public GameLoopState()
        {
        }

        public void SetGameStateMachine(IGameStateMachine gameStateMachine)
        {
            _gameStateMachine = gameStateMachine;
        } 
        public void Exit()
        {
        }

        public void Enter()
        {
        }
        

    }
}