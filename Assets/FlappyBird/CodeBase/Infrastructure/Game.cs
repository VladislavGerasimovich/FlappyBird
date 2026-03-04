using Zenject;

namespace FlappyBird.CodeBase.Infrastructure
{
    public class Game : IInitializable
    {
        private GameStateMachine _gameStateMachine;
        
        public Game(GameStateMachine gameStateMachine)
        {
            _gameStateMachine = gameStateMachine;
        }

        public void Initialize()
        {
            _gameStateMachine.Enter<BootstrapState>();
        }
    }
}