using System;
using FlappyBird.CodeBase.Infrastructure.Signals;
using UnityEngine;
using Zenject;
using Random = UnityEngine.Random;

namespace FlappyBird.CodeBase.Pipes
{
    public class PipesController : IInitializable, ITickable, IDisposable
    {
        private IPipeFactory _pipeFactory;
        private float _delay;
        private float _currentTime;
        private float _upperBound;
        private float _lowerBound;
        private Vector3 _tempSpawnPoint;
        private float _tempSpawnPositionY;
        private Vector3 _spawnPoint;
        private SignalBus _signalBus;
        private Camera _camera;

        public PipesController(IPipeFactory pipeFactory, SignalBus signalBus, float delay, float lowerBound, float upperBound)
        {
            _pipeFactory = pipeFactory;
            _delay = delay;
            _upperBound = upperBound;
            _lowerBound = lowerBound;
            _signalBus = signalBus;
        }

        public void Initialize()
        {
            _camera = Camera.main;
            _spawnPoint = _camera.ViewportToWorldPoint(new Vector2(2f, 0));
            _pipeFactory.Initialize();
            _signalBus.Subscribe<RestartGameButtonClickedSignal>(ResetElements);
        }

        public void Tick()
        {
            if (_currentTime >= _delay)
            {
                CreatePipe();
                _currentTime = 0;
            }
            else
            {
                _currentTime += Time.deltaTime;
            }

            _pipeFactory.DisableObjectAbroadScreen();
        }

        public void Dispose()
        {
            _signalBus.Unsubscribe<RestartGameButtonClickedSignal>(ResetElements);
        }

        private void CreatePipe()
        {
            _tempSpawnPositionY = Random.Range(_lowerBound, _upperBound);
            _tempSpawnPoint = new Vector3(_spawnPoint.x, _tempSpawnPositionY, 0);
            _pipeFactory.CreatePipe(_tempSpawnPoint);
        }

        private void ResetElements()
        {
            _pipeFactory.ResetElements();
        }
    }
}