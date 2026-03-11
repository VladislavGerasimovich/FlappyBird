using System;
using FlappyBird.CodeBase.Infrastructure.Signals;
using Zenject;

namespace FlappyBird.CodeBase.Infrastructure.Transitions
{
    public class ReturnToMenuTransition : Transition, IInitializable, IDisposable
    {
        private SignalBus _signalBus;
        
        [Inject]
        private LazyInject<LoadMenuState> _someState;

        public ReturnToMenuTransition(SignalBus signalBus)
        {
            _signalBus = signalBus;
        }

        public void Initialize()
        {
            _signalBus.Subscribe<ReturnToMenuButtonClickedSignal>(OnReturnToMenuButtonClicked);
            _targetState = _someState.Value;
        }

        public void Dispose()
        {
            _signalBus.Unsubscribe<ReturnToMenuButtonClickedSignal>(OnReturnToMenuButtonClicked);
        }

        private void OnReturnToMenuButtonClicked()
        {
            NeedTransit = true;
        }
    }
}