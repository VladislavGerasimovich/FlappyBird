namespace FlappyBird.CodeBase.Infrastructure
{
    public class MenuLoopState : IState
    {
        private SceneLoader _sceneLoader;
        private GameStateMachine _gameStateMachine;
        
        public MenuLoopState(GameStateMachine gameStateMachine, SceneLoader sceneLoader)
        {
            _gameStateMachine = gameStateMachine;
            _sceneLoader = sceneLoader;
        }
        
        public void Enter()
        { }

        public void Exit()
        { }
    }
}