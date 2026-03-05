using System;
using FlappyBird.CodeBase.Infrastructure.Signals;
using UnityEngine.UI;
using Zenject;

namespace FlappyBird.CodeBase.App
{
    public sealed class StartGameButton : IInitializable, IDisposable
    {
        private readonly Button _button;
        private readonly SignalBus _signalBus;

        public StartGameButton(Button button, SignalBus signalBus)
        {
            _button = button;
            _signalBus = signalBus;
        }

        void IInitializable.Initialize()
        {
            _button.onClick.AddListener(this.OnButtonClicked);
        }

        void IDisposable.Dispose()
        {
            _button.onClick.RemoveListener(this.OnButtonClicked);
        }

        private void OnButtonClicked()
        {
            _signalBus.Fire<PlayButtonClickedSignal>();
        }
    }
}