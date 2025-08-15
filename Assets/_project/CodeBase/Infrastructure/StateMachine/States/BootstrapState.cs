using CodeBase.Infrastructure.States;
using CodeBase.Infrastructure.StateMachine;
using CodeBase.Services.AdsService;
using CodeBase.Services.StaticDataService;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace CodeBase.Infrastructure.StateMachine.States
{
    public class BootstrapState : IState, IStateWithGameStateMachine
    {
        private IGameStateMachine gameStateMachine;
        private readonly IAdsService adsService;
        private readonly IStaticDataService staticDataService;

        public BootstrapState(
            IAdsService adsService,
            IStaticDataService staticDataService)
        {
            this.adsService = adsService;
            this.staticDataService = staticDataService;
        }

        public void SetGameStateMachine(IGameStateMachine gameStateMachine)
        {
            this.gameStateMachine = gameStateMachine;
        }

        public void Enter()
        {
            InitServices();
            gameStateMachine.Enter<LoadPlayerProgressState>();
        }

        private async void InitServices()
        {
            staticDataService.Initialize();
            adsService.Initialize();
        }

        public void Exit()
        {
        }


    }
}