using System;
using FlappyBird.CodeBase.Infrastructure.Signals;
using UnityEditor;
using Zenject;

namespace FlappyBird.CodeBase.App
{
    public sealed class ApplicationFinisher : IInitializable, IDisposable
    {
        private SignalBus _signalBus;

        public ApplicationFinisher(SignalBus signalBus)
        {
            _signalBus = signalBus;
        }
        
        public void Initialize()
        {
            _signalBus.Subscribe<ExitButtonClickedSignal>(Finish);
        }

        public void Dispose()
        {
            _signalBus.Unsubscribe<ExitButtonClickedSignal>(Finish);
        }

        private void Finish()
        {
#if UNITY_EDITOR
            EditorApplication.isPlaying = false;
#elif !UNITY_WEBGL
            Application.Quit(0);
#endif
        }
    }
}