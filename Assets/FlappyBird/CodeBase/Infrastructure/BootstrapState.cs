using UnityEngine;

namespace FlappyBird.CodeBase.Infrastructure
{
    public class BootstrapState : IState
    {
        private const string INIT = "Init";

        private SceneLoader _sceneLoader;
        private GameStateMachine _gameStateMachine;

        public BootstrapState(GameStateMachine gameStateMachine, SceneLoader sceneLoader)
        {
            _gameStateMachine = gameStateMachine;
            _sceneLoader = sceneLoader;
        }

        public void Enter()
        {
            _sceneLoader.LoadScene(INIT, EnterLoadMenuLoader);
        }

        private void EnterLoadMenuLoader()
        {
            Debug.Log("[BootstrapState.EnterLoadMenuLoader]");
            _gameStateMachine.Enter<LoadMenuState>();
        }

        public void Exit()
        { }
    }
}