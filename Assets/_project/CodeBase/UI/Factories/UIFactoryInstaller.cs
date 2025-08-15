using VContainer;
using VContainer.Unity;

namespace CodeBase.UI.Factories
{
    public class UIFactoryInstaller : IInstaller
    {
        public void Install(IContainerBuilder builder)
        {
            builder.Register<IUIFactory, UIFactory>(Lifetime.Singleton);
        }
    }
}