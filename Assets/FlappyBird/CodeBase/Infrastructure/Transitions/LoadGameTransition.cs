using System;
using FlappyBird.CodeBase.Infrastructure.Signals;
using Zenject;

namespace FlappyBird.CodeBase.Infrastructure.Transitions
{
    public class LoadGameTransition : Transition, IInitializable, IDisposable
    {
        private SignalBus _signalBus;
        
        [Inject]
        private LazyInject<LoadGameState> _someState;

        public LoadGameTransition(SignalBus signalBus)
        {
            _signalBus = signalBus;
        }

        public void Initialize()
        {
            _signalBus.Subscribe<PlayButtonClickedSignal>(OnPlayButtonClicked);
            _targetState = _someState.Value;
        }

        public void Dispose()
        {
            _signalBus.Unsubscribe<PlayButtonClickedSignal>(OnPlayButtonClicked);
        }

        private void OnPlayButtonClicked()
        {
            NeedTransit = true;
        }
    }
}