using System;
using FlappyBird.CodeBase.Infrastructure;
using FlappyBird.CodeBase.Infrastructure.Signals;
using UnityEngine;
using Zenject;

namespace FlappyBird.CodeBase
{
    public class TimeController : IInitializable, IDisposable
    {
        private SignalBus _signalBus;
        private GameUIController _gameUIController;

        public TimeController(GameUIController gameUIController, SignalBus signalBus)
        {
            _signalBus = signalBus;
            _gameUIController = gameUIController;
        }

        public void Initialize()
        {
            _gameUIController.OnPauseMenuButtonClickedEvent += Stop;
            _gameUIController.OnReturnToGameButtonClickedEvent += Perform;
            _signalBus.Subscribe<PlayerDiedSignal>(Stop);
            _signalBus.Subscribe<ReturnToMenuButtonClickedSignal>(Perform);
            _signalBus.Subscribe<ExitButtonClickedSignal>(Perform);
            _signalBus.Subscribe<RestartGameButtonClickedSignal>(Perform);
        }

        public void Dispose()
        {
            _gameUIController.OnPauseMenuButtonClickedEvent -= Stop;
            _gameUIController.OnReturnToGameButtonClickedEvent -= Perform;
            _signalBus.Unsubscribe<PlayerDiedSignal>(Stop);
            _signalBus.Unsubscribe<ReturnToMenuButtonClickedSignal>(Perform);
            _signalBus.Unsubscribe<ExitButtonClickedSignal>(Perform);
            _signalBus.Unsubscribe<RestartGameButtonClickedSignal>(Perform);
        }

        public void Perform()
        {
            Time.timeScale = 1;
        }

        public void Stop()
        {
            Time.timeScale = 0;
        }
    }
}