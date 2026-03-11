using UnityEngine.SceneManagement;
using Zenject;

namespace FlappyBird.CodeBase.Infrastructure.Transitions
{
    public class GameLoopTransition : Transition, IInitializable, ITickable
    {
        private const string GAME = "Game";
        
        [Inject]
        private LazyInject<GameLoopState> _someState;
        
        public void Initialize()
        {
            _targetState = _someState.Value;
        }

        public void Tick()
        {
            if (SceneManager.GetActiveScene().name == GAME)
            {
                NeedTransit = true;
            }
        }
    }
}