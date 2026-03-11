using Zenject;

namespace FlappyBird.CodeBase.Infrastructure
{
    public class GameStateMachine : IInitializable, ITickable
    {
        private State _firstState;
        private State _currentState;
        private State _nextState;

        public GameStateMachine(BootstrapState bootstrapState)
        {
            _firstState = bootstrapState;
        }

        public void Initialize()
        {
            Reset(_firstState);
        }

        public void Tick()
        {
            if (_currentState == null)
                return;

            _nextState = _currentState.GetNextState();

            if (_nextState != null)
                Transit(_nextState);
        }
        
        private void Transit(State newState)
        {
            if (_currentState != null)
                _currentState.Exit();

            _currentState = newState;

            if (_currentState != null)
                _currentState.Enter();
        }

        private void Reset(State startState)
        {
            _currentState = startState;

            if (_currentState != null)
                _currentState.Enter();
        }
    }
}