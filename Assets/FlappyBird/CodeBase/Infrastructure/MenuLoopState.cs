using FlappyBird.CodeBase.App;
using FlappyBird.CodeBase.Infrastructure.Signals;
using UnityEngine;
using Zenject;

namespace FlappyBird.CodeBase.Infrastructure
{
    public class MenuLoopState : IState
    {
        private GameStateMachine _gameStateMachine;
        private SignalBus _signalBus;
        private ApplicationFinisher _applicationFinisher;

        public MenuLoopState(GameStateMachine gameStateMachine, SignalBus signalBus,
            ApplicationFinisher applicationFinisher)
        {
            _gameStateMachine = gameStateMachine;
            _signalBus = signalBus;
            _applicationFinisher = applicationFinisher;
        }

        public void Enter()
        {
            _signalBus.Subscribe<PlayButtonClickedSignal>(OnPlayButtonClicked);
            _signalBus.Subscribe<ExitButtonClickedSignal>(OnExitButtonClicked);
        }

        public void Exit()
        {
            _signalBus.Unsubscribe<PlayButtonClickedSignal>(OnPlayButtonClicked);
            _signalBus.Unsubscribe<ExitButtonClickedSignal>(OnExitButtonClicked);
        }

        private void OnPlayButtonClicked()
        {
            Debug.Log("[MenuLoopState.OnPlayButtonClicked]");
            _gameStateMachine.Enter<LoadGameState>();
        }

        private void OnExitButtonClicked()
        {
            _applicationFinisher.Finish();
        }
    }
}