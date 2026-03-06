using System;
using FlappyBird.CodeBase.Character;
using Zenject;

namespace FlappyBird.CodeBase.Infrastructure
{
    public class PlayerBehaviourController : IInitializable, IDisposable
    {
        private IPlayerFactory _playerFactory;

        public event Action OnPlayerDeathEvent;
        public IPlayer Player { get; private set; }

        public PlayerBehaviourController(IPlayerFactory playerFactory)
        {
            _playerFactory = playerFactory;
        }

        public void Initialize()
        {
            Player = _playerFactory.CreatePlayer();
            Player.OnDeathEvent += OnDeath;
        }

        public void Dispose()
        {
            Player.OnDeathEvent -= OnDeath;
        }

        private void OnDeath()
        {
            OnPlayerDeathEvent?.Invoke();
        }
    }
}