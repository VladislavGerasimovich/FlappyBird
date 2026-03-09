using System;
using FlappyBird.CodeBase.Character;
using FlappyBird.CodeBase.Infrastructure.Signals;
using Zenject;

namespace FlappyBird.CodeBase.Infrastructure
{
    public class PlayerBehaviourController : IInitializable, IDisposable
    {
        private IPlayerFactory _playerFactory;
        private SignalBus _signalBus;
        private YandexSDK _yandexSDK;

        public IPlayer Player { get; private set; }
        public bool IsDead { get; private set; }

        public PlayerBehaviourController(IPlayerFactory playerFactory, SignalBus signalBus, YandexSDK yandexSDK)
        {
            _playerFactory = playerFactory;
            _signalBus = signalBus;
            _yandexSDK = yandexSDK;
        }

        public void Initialize()
        {
            Player = _playerFactory.CreatePlayer();
            Player.OnDeathEvent += OnPlayerDied;
            _signalBus.Subscribe<RestartGameButtonClickedSignal>(OnRestartGameButtonClicked);
        }

        public void Dispose()
        {
            Player.OnDeathEvent -= OnPlayerDied;
            _signalBus.Unsubscribe<RestartGameButtonClickedSignal>(OnRestartGameButtonClicked);
        }

        private void OnPlayerDied()
        {
            _yandexSDK.ShowInterstitalAd();
            _signalBus.Fire<PlayerDiedSignal>();
            IsDead = true;
        }

        private void OnRestartGameButtonClicked()
        {
            Player.Revive();
            IsDead = false;
        }
    }
}