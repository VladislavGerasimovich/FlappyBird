using UnityEngine;

namespace FlappyBird.CodeBase.Infrastructure
{
    public class GameLoopState : IState
    {
        private SceneLoader _sceneLoader;
        private GameStateMachine _gameStateMachine;
        
        public GameLoopState(GameStateMachine gameStateMachine, SceneLoader sceneLoader)
        {
            _gameStateMachine = gameStateMachine;
            _sceneLoader = sceneLoader;
        }

        public void Enter()
        {
            Debug.Log("[GameLoopState]");
        }

        public void Exit()
        { }
    }
}