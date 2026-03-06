using System;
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

        public PipesController(IPipeFactory pipeFactory, float delay = 3, float lowerBound = 2, float upperBound = 4)
        {
            _pipeFactory = pipeFactory;
            _delay = delay;
            _upperBound = upperBound;
            _lowerBound = lowerBound;
        }

        public void Initialize()
        {
            _pipeFactory.Initialize();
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
        }

        public void Dispose()
        {
            
        }

        private void CreatePipe()
        {
            _tempSpawnPositionY = Random.Range(_lowerBound, _upperBound);
            _tempSpawnPoint = new Vector3(0, _tempSpawnPositionY, 0);
            _pipeFactory.CreatePipe(_tempSpawnPoint);
        }
    }
}