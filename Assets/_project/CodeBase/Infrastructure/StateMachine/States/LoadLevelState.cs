using CodeBase.Infrastructure.Factories;
using CodeBase.Infrastructure.States;
using CodeBase.Infrastructure.StateMachine;
using CodeBase.UI.HUD;
using VContainer;
using VContainer.Unity;

namespace CodeBase.Infrastructure.StateMachine.States
{
    public class LoadLevelState : IPaylodedState<string>, IStateWithGameStateMachine
    {
        private IGameStateMachine _gameStateMachine;
        private readonly ISceneLoader _sceneLoader;
        private readonly ILoadingCurtain _loadingCurtain;
        private readonly IGameFactory _gameFactory;
        
        private IHUDRoot _hUDRoot;

        public LoadLevelState(ISceneLoader sceneLoader, ILoadingCurtain loadingCurtain, IGameFactory gameFactory)
        {
            _sceneLoader = sceneLoader;
            _loadingCurtain = loadingCurtain;
            _gameFactory = gameFactory;
        }

        public void Enter(string sceneName)
        {
            _loadingCurtain.Show();
            _sceneLoader.Load(sceneName, OnLoaded);
        }

        public void Exit()
        {
            _loadingCurtain.Hide();
        }

        public void SetGameStateMachine(IGameStateMachine gameStateMachine)
        {
            _gameStateMachine = gameStateMachine;
        }

        private void OnLoaded()
        {
            _gameStateMachine.Enter<GameLoopState>();
        }
    }
}