using UnityEngine.SceneManagement;
using Zenject;

namespace FlappyBird.CodeBase.Infrastructure.Transitions
{
    public class LoadMenuTransition : Transition, IInitializable, ITickable
    {
        private const string INIT = "Init";

        [Inject]
        private LazyInject<LoadMenuState> _someState;

        public void Initialize()
        {
            _targetState = _someState.Value;
        }

        public void Tick()
        {
            if (SceneManager.GetActiveScene().name == INIT)
            {
                NeedTransit = true;
            }
        }
    }
}