using FlappyBird.CodeBase.App;
using FlappyBird.CodeBase.Infrastructure.Signals;
using UnityEngine;
using Zenject;

namespace FlappyBird.CodeBase.Infrastructure
{
    public class GameLoopState : IState
    {
        private GameStateMachine _gameStateMachine;
        private ApplicationFinisher _applicationFinisher;
        private SignalBus _signalBus;

        public GameLoopState(GameStateMachine gameStateMachine, SignalBus signalBus,
            ApplicationFinisher applicationFinisher)
        {
            _gameStateMachine = gameStateMachine;
            _applicationFinisher = applicationFinisher;
            _signalBus = signalBus;
        }

        public void Enter()
        {
            _signalBus.Subscribe<ExitButtonClickedSignal>(OnExitButtonClicked);
            _signalBus.Subscribe<RestartGameButtonClickedSignal>(OnRestartGameButtonClicked);
            _signalBus.Subscribe<ReturnToMenuButtonClickedSignal>(OnReturnToMenuButtonClicked);
        }

        public void Exit()
        {
            _signalBus.Unsubscribe<ExitButtonClickedSignal>(OnExitButtonClicked);
            _signalBus.Unsubscribe<RestartGameButtonClickedSignal>(OnRestartGameButtonClicked);
            _signalBus.Unsubscribe<ReturnToMenuButtonClickedSignal>(OnReturnToMenuButtonClicked);
        }

        private void OnReturnToMenuButtonClicked()
        {
            _gameStateMachine.Enter<LoadMenuState>();
        }

        private void OnRestartGameButtonClicked()
        {
        }

        private void OnExitButtonClicked()
        {
            _applicationFinisher.Finish();
        }

        private void OnPlayerDeath()
        {
            Time.timeScale = 0;
        }
    }
}