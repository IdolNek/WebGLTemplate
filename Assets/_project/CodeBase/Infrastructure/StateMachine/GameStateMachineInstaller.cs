using CodeBase.Infrastructure.StateMachine.States;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace CodeBase.Infrastructure.States
{
    public class GameStateMachineInstaller : IInstaller
    {
        public void Install(IContainerBuilder builder)
        {
            builder.Register<BootstrapState>(Lifetime.Singleton);
            builder.Register<LoadPlayerProgressState>(Lifetime.Singleton);
            builder.Register<LoadLevelState>(Lifetime.Singleton);
            builder.Register<GameLoopState>(Lifetime.Singleton);

            builder.Register<IGameStateMachine, GameStateMachine>(Lifetime.Singleton);
        }
    }
}