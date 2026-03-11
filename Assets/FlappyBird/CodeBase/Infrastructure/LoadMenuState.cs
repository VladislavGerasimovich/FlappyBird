using System.Collections.Generic;
using FlappyBird.CodeBase.Infrastructure.Transitions;
using FlappyBird.CodeBase.UI;

namespace FlappyBird.CodeBase.Infrastructure
{
    public class LoadMenuState : State
    {
        private const string MENU = "Menu";

        private SceneLoader _sceneLoader;
        private LoadingScreenController _loadingScreenController;

        public LoadMenuState(SceneLoader sceneLoader,
            LoadingScreenController loadingScreenController, MenuLoopTransition menuLoopTransition)
        {
            _sceneLoader = sceneLoader;
            _loadingScreenController = loadingScreenController;
            Transitions = new List<Transition>();
            Transitions.Add(menuLoopTransition);
        }

        public override void Enter()
        {
            base.Enter();
            _loadingScreenController.Show();
            _sceneLoader.LoadScene(MENU);
        }

        public override void Exit()
        {
            base.Exit();
            _loadingScreenController.Hide();
        }
    }
}