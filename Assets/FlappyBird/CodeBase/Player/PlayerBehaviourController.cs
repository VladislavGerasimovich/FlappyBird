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
        
        public IPlayer Player { get; private set; }
        public bool IsDead { get; private set; }

        public PlayerBehaviourController(IPlayerFactory playerFactory, SignalBus signalBus)
        {
            _playerFactory = playerFactory;
            _signalBus = signalBus;
        }

        public void Initialize()
        {
            Player = _playerFactory.CreatePlayer();
            Player.OnDeathEvent += OnPlayerDied;
            Player.OnResetEvent += OnRevived;
            _signalBus.Subscribe<RestartGameButtonClickedSignal>(OnRestartGameButtonClicked);
        }

        public void Dispose()
        {
            Player.OnDeathEvent -= OnPlayerDied;
            Player.OnResetEvent -= OnRevived;
            _signalBus.Unsubscribe<RestartGameButtonClickedSignal>(OnRestartGameButtonClicked);
        }

        private void OnPlayerDied()
        {
            _signalBus.Fire<PlayerDiedSignal>();
            IsDead = true;
        }

        private void OnRevived()
        {
            _signalBus.Fire<PlayerRevivedSignal>();
            IsDead = false;
        }

        private void OnRestartGameButtonClicked()
        {
            Player.Revive();
        }
    }
}