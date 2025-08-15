using CodeBase.Infrastructure.StateMachine.States;
using CodeBase.Infrastructure.States;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace CodeBase.Infrastructure
{
    public class GameBootstrapper : MonoBehaviour, IStartable
    {
        private IGameStateMachine gameStateMachine;

        [Inject]
        public void Construct(IGameStateMachine gameStateMachine)
        {
            this.gameStateMachine = gameStateMachine;
        }
        
        public void Start()
        {
            gameStateMachine.Enter<BootstrapState>();
            DontDestroyOnLoad(this);
        }


    }
}
