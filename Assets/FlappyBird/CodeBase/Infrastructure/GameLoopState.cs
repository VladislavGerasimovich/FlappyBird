using FlappyBird.CodeBase.App;

namespace FlappyBird.CodeBase.Infrastructure
{
    public class GameLoopState : IState
    {
        private GameStateMachine _gameStateMachine;

        private ApplicationFinisher _applicationFinisher;
        private GameUIHandler _gameUIHandler;

        public GameLoopState(GameStateMachine gameStateMachine,
            ApplicationFinisher applicationFinisher)
        {
            _gameStateMachine = gameStateMachine;
            _applicationFinisher = applicationFinisher;
        }

        public void Enter()
        {
            _gameUIHandler = new GameUIHandler();
            _gameUIHandler.Initialize();
            _gameUIHandler.OnExitButtonClickedEvent += OnExitButtonClicked;
            _gameUIHandler.OnReturnToMenuButtonClickedEvent += OnReturnToMenuButtonClicked;
        }

        public void Exit()
        {
            _gameUIHandler.Deinitialize();
            _gameUIHandler.OnExitButtonClickedEvent += OnExitButtonClicked;
            _gameUIHandler.OnReturnToMenuButtonClickedEvent += OnReturnToMenuButtonClicked;
        }

        private void OnReturnToMenuButtonClicked()
        {
            _gameStateMachine.Enter<LoadMenuState>();
        }

        private void OnExitButtonClicked()
        {
            _applicationFinisher.Finish();
        }
    }
}