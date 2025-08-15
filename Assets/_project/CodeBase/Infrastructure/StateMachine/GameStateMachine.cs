using System;
using System.Collections.Generic;
using CodeBase.Infrastructure.StateMachine.States;
using CodeBase.Infrastructure.StateMachine;

namespace CodeBase.Infrastructure.States
{
    public class GameStateMachine : IGameStateMachine
    {
        private Dictionary<Type, IExitableState> registeredStates;
        private IExitableState currentState;

        public GameStateMachine(
            BootstrapState bootstrapState,
            LoadPlayerProgressState loadPlayerProgressState,
            LoadLevelState loadLevelState,
            GameLoopState gameLoopState)
        {
            registeredStates = new Dictionary<Type, IExitableState>();
            
            RegisterState(bootstrapState);
            RegisterState(loadPlayerProgressState);
            RegisterState(loadLevelState);
            RegisterState(gameLoopState);
        }

        private void RegisterState<TState>(TState state) where TState : IExitableState
        {
            registeredStates.Add(typeof(TState), state);
            
            if (state is IStateWithGameStateMachine stateWithGameStateMachine)
                stateWithGameStateMachine.SetGameStateMachine(this);
        }

        public void Enter<TState>() where TState : class, IState
        {
            TState newState = ChangeState<TState>();
            newState.Enter();
        }

        public void Enter<TState, TPayload>(TPayload payload) where TState : class, IPaylodedState<TPayload>
        {
            TState newState = ChangeState<TState>();
            newState.Enter(payload);
        }

        private TState ChangeState<TState>() where TState : class, IExitableState
        {
            currentState?.Exit();
      
            TState state = GetState<TState>();
            currentState = state;
      
            return state;
        }
    
        private TState GetState<TState>() where TState : class, IExitableState => 
            registeredStates[typeof(TState)] as TState;
    }
}