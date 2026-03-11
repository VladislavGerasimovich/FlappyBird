using UnityEngine.SceneManagement;
using Zenject;

namespace FlappyBird.CodeBase.Infrastructure.Transitions
{
    public class MenuLoopTransition : Transition, IInitializable, ITickable
    {
        private const string MENU = "Menu";

        [Inject]
        private LazyInject<MenuLoopState> _someState;
        
        public void Initialize()
        {
            _targetState = _someState.Value;
        }

        public void Tick()
        {
            if (SceneManager.GetActiveScene().name == MENU)
            {
                NeedTransit = true;
            }
        }
    }
}