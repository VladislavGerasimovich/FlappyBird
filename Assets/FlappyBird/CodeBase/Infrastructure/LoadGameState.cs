using FlappyBird.CodeBase.UI;
using UnityEngine;

namespace FlappyBird.CodeBase.Infrastructure
{
    public class LoadGameState : IState
    {
        private const string GAME = "Game";

        private SceneLoader _sceneLoader;
        private GameStateMachine _gameStateMachine;
        private LoadingScreenController _loadingScreenController;

        public LoadGameState(GameStateMachine gameStateMachine, SceneLoader sceneLoader,
            LoadingScreenController loadingScreenController)
        {
            _gameStateMachine = gameStateMachine;
            _sceneLoader = sceneLoader;
            _loadingScreenController = loadingScreenController;
        }

        public void Enter()
        {
            Debug.Log("[LoadGameState]");
            _loadingScreenController.Show();
            _sceneLoader.LoadScene(GAME, EnterGame);
        }

        private void EnterGame()
        {
            _loadingScreenController.Hide();
            _gameStateMachine.Enter<GameLoopState>();
        }

        public void Exit()
        {
        }
    }
}