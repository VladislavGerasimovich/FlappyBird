namespace FlappyBird.CodeBase.Infrastructure
{
    public class LoadMenuState : IState
    {
        private const string MENU = "Menu";

        private SceneLoader _sceneLoader;
        private GameStateMachine _gameStateMachine;

        public LoadMenuState(GameStateMachine gameStateMachine, SceneLoader sceneLoader)
        {
            _gameStateMachine = gameStateMachine;
            _sceneLoader = sceneLoader;
        }

        public void Enter()
        {
            _sceneLoader.LoadScene(MENU, EnterMenu);
        }

        private void EnterMenu()
        {
        }

        public void Exit()
        {
        }
    }
}