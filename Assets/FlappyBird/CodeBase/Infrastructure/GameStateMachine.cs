using System;
using System.Collections.Generic;
using FlappyBird.CodeBase.App;
using FlappyBird.CodeBase.InputSystem;
using FlappyBird.CodeBase.UI;
using Zenject;

namespace FlappyBird.CodeBase.Infrastructure
{
    public class GameStateMachine
    {
        private Dictionary<Type, IState> _states;
        private IState _currentState;

        public GameStateMachine(SceneLoader sceneLoader, SignalBus signalBus, ApplicationFinisher applicationFinisher,
            LoadingScreenController loadingScreenController)
        {
            _states = new Dictionary<Type, IState>();
            _states[typeof(BootstrapState)] = new BootstrapState(this, sceneLoader);
            _states[typeof(LoadMenuState)] = new LoadMenuState(this, sceneLoader, loadingScreenController);
            _states[typeof(MenuLoopState)] = new MenuLoopState(this, signalBus, applicationFinisher);
            _states[typeof(LoadGameState)] = new LoadGameState(this, sceneLoader, loadingScreenController);
            _states[typeof(GameLoopState)] = new GameLoopState(this, signalBus, applicationFinisher);
        }

        public void Enter<TState>() where TState : IState
        {
            _currentState?.Exit();
            _currentState = _states[typeof(TState)];
            _currentState.Enter();
        }
    }
}