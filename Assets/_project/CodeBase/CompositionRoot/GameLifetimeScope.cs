using CodeBase.Infrastructure;
using CodeBase.Infrastructure.Factories;
using CodeBase.Infrastructure.States;
using CodeBase.Services.AdsService;
using CodeBase.Services.InputService;
using CodeBase.Services.PlayerProgressService;
using CodeBase.Services.RandomizerService;
using CodeBase.Services.SaveLoadService;
using CodeBase.Services.StaticDataService;
using CodeBase.UI.Factories;
using UnityEngine;
using VContainer;
using VContainer.Unity;
using System;

namespace CodeBase.CompositionRoot
{
    public class GameLifetimeScope : LifetimeScope
    {
        protected override void Awake()
        {
            DontDestroyOnLoad(this);
            base.Awake();
        }

        protected override void Configure(IContainerBuilder builder)
        {
            BindGameBootstraperFactory(builder);

            BindCoroutineRunner(builder);

            BindSceneLoader(builder);

            BindLoadingCurtain(builder);

            BindGameStateMachine(builder);

            BindStaticDataService(builder);

            BindGameFactory(builder);
        
            BindUIFactory(builder);

            BindRandomizeService(builder);

            BindPlayerProgressService(builder);

            BindSaveLoadService(builder);

            BindAdsService(builder);

            BindInputService(builder);
        }



        private void BindStaticDataService(IContainerBuilder builder) => 
            builder.Register<IStaticDataService, StaticDataService>(Lifetime.Singleton);

        private void BindGameBootstraperFactory(IContainerBuilder builder)
        {
            builder.Register<GameBootstrapper>(resolver => 
            {
                var prefab = Resources.Load<GameBootstrapper>(InfrastructureAssetPath.GameBootstraper);
                return UnityEngine.Object.Instantiate(prefab);
            }, Lifetime.Singleton);
            
            builder.RegisterEntryPoint<GameBootstrapper>();
        }

        private void BindInputService(IContainerBuilder builder) => 
            builder.Register<IInputService, InputService>(Lifetime.Singleton);

        private void BindAdsService(IContainerBuilder builder) => 
            builder.Register<IAdsService, AdsService>(Lifetime.Singleton);

        private void BindSaveLoadService(IContainerBuilder builder)
        {
            builder.Register<ISaveLoadService, SaveLoadService>(Lifetime.Singleton);
        }

        private void BindPlayerProgressService(IContainerBuilder builder)
        {
            builder.Register<IPlayerProgressService, PlayerProgressService>(Lifetime.Singleton);
        }

        private void BindRandomizeService(IContainerBuilder builder) => 
            builder.Register<IRandomizerService, RandomizerService>(Lifetime.Singleton);

        private void BindGameFactory(IContainerBuilder builder)
        {
            var installer = new GameFactoryInstaller();
            installer.Install(builder);
        }

        private void BindUIFactory(IContainerBuilder builder)
        {
            var installer = new UIFactoryInstaller();
            installer.Install(builder);
        }

        private void BindCoroutineRunner(IContainerBuilder builder)
        {
            builder.Register<ICoroutineRunner>(resolver => 
            {
                var prefab = Resources.Load<CoroutineRunner>(InfrastructureAssetPath.CoroutineRunnerPath);
                return UnityEngine.Object.Instantiate(prefab);
            }, Lifetime.Singleton);
        }

        private void BindSceneLoader(IContainerBuilder builder) => 
            builder.Register<ISceneLoader, SceneLoader>(Lifetime.Singleton);

        private void BindLoadingCurtain(IContainerBuilder builder) => 
            builder.Register<ILoadingCurtain>(resolver => 
            {
                var prefab = Resources.Load<LoadingCurtain>(InfrastructureAssetPath.CurtainPath);
                return UnityEngine.Object.Instantiate(prefab);
            }, Lifetime.Singleton);

        private void BindGameStateMachine(IContainerBuilder builder)
        {
            var installer = new GameStateMachineInstaller();
            installer.Install(builder);
        }
    }
}
