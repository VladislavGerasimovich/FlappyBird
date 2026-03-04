using FlappyBird.CodeBase.UI;
using UnityEngine;

namespace FlappyBird.CodeBase.Infrastructure
{
    public class LoadMenuState : IState
    {
        private const string MENU = "Menu";

        private SceneLoader _sceneLoader;
        private GameStateMachine _gameStateMachine;
        private LoadingScreenController _loadingScreenController;

        public LoadMenuState(GameStateMachine gameStateMachine, SceneLoader sceneLoader,
            LoadingScreenController loadingScreenController)
        {
            _gameStateMachine = gameStateMachine;
            _sceneLoader = sceneLoader;
            _loadingScreenController = loadingScreenController;
        }

        public void Enter()
        {
            Debug.Log("[LoadMenuState.Enter]");
            _loadingScreenController.Show();
            _sceneLoader.LoadScene(MENU, EnterMenu);
        }

        private void EnterMenu()
        {
            _loadingScreenController.Hide();
            _gameStateMachine.Enter<MenuLoopState>();
        }

        public void Exit()
        {
        }
    }
}