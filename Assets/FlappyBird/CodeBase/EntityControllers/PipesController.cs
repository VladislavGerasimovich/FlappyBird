using System;
using FlappyBird.CodeBase.Infrastructure.Signals;
using UnityEngine;
using Zenject;
using Random = UnityEngine.Random;

namespace FlappyBird.CodeBase.Pipes
{
    public class PipesController : IInitializable, ITickable, IDisposable
    {
        private float _currentTime;
        private float _tempSpawnPositionY;
        private float _xPositionOffset;
        private Vector3 _tempSpawnPoint;
        private Vector3 _spawnPoint;
        private SignalBus _signalBus;
        private Camera _camera;
        private GenericPipeFactory _pipeFactory;
        private GenericPipeFactoryConfig _genericPipeFactoryConfig;

        public PipesController(GenericPipeFactory pipeFactory, SignalBus signalBus, GenericPipeFactoryConfig genericPipeFactoryConfig)
        {
            _pipeFactory = pipeFactory;
            _signalBus = signalBus;
            _xPositionOffset = 2f;
            _genericPipeFactoryConfig = genericPipeFactoryConfig;
        }

        public void Initialize()
        {
            _camera = Camera.main;
            _spawnPoint = _camera.ViewportToWorldPoint(new Vector2(_xPositionOffset, 0));
            _signalBus.Subscribe<RestartGameButtonClickedSignal>(ResetElements);
        }

        public void Tick()
        {
            if (_currentTime >= _genericPipeFactoryConfig.Delay)
            {
                CreatePipe();
                _currentTime = 0;
            }
            else
            {
                _currentTime += Time.deltaTime;
            }
        }

        public void Dispose()
        {
            _signalBus.Unsubscribe<RestartGameButtonClickedSignal>(ResetElements);
        }

        private void CreatePipe()
        {
            _tempSpawnPositionY = Random.Range(_genericPipeFactoryConfig.LowerBound, _genericPipeFactoryConfig.UpperBound);
            _tempSpawnPoint = new Vector3(_spawnPoint.x, _tempSpawnPositionY, 0);
            _pipeFactory.CreatePipe(_tempSpawnPoint);
        }

        private void ResetElements()
        {
            _pipeFactory.ResetElements();
        }
    }
}