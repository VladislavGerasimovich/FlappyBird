using System.Collections.Generic;
using FlappyBird.CodeBase.Infrastructure.Transitions;

namespace FlappyBird.CodeBase.Infrastructure
{
    public class BootstrapState : State
    {
        private const string INIT = "Init";

        private SceneLoader _sceneLoader;
        private LoadMenuTransition _loadMenuTransition;

        public BootstrapState(SceneLoader sceneLoader, LoadMenuTransition loadMenuTransition)
        {
            _sceneLoader = sceneLoader;
            _loadMenuTransition = loadMenuTransition;
            Transitions = new List<Transition>();
            Transitions.Add(_loadMenuTransition);
        }

        public override void Enter()
        {
            base.Enter();
            _sceneLoader.LoadScene(INIT);
        }
    }
}