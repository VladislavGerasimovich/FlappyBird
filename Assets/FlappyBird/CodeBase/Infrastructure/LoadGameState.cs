using System.Collections.Generic;
using FlappyBird.CodeBase.Infrastructure.Transitions;
using FlappyBird.CodeBase.UI;

namespace FlappyBird.CodeBase.Infrastructure
{
    public class LoadGameState : State
    {
        private const string GAME = "Game";

        private SceneLoader _sceneLoader;
        private LoadingScreenController _loadingScreenController;

        public LoadGameState(SceneLoader sceneLoader,
            LoadingScreenController loadingScreenController, GameLoopTransition gameLoopTransition)
        {
            _sceneLoader = sceneLoader;
            _loadingScreenController = loadingScreenController;
            Transitions = new List<Transition>();
            Transitions.Add(gameLoopTransition);
        }

        public override void Enter()
        {
            base.Enter();
            _loadingScreenController.Show();
            _sceneLoader.LoadScene(GAME);
        }

        public override void Exit()
        {
            base.Exit();
            _loadingScreenController.Hide();
        }
    }
}