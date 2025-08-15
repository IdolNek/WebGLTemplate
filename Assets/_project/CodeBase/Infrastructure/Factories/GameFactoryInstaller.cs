using CodeBase.UI.HUD;
using VContainer;
using VContainer.Unity;

namespace CodeBase.Infrastructure.Factories
{
    public class GameFactoryInstaller : IInstaller
    {
        public void Install(IContainerBuilder builder)
        {
            builder.Register<IGameFactory, GameFactory>(Lifetime.Singleton);
        }
    }
}