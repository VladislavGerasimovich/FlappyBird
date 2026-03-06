using System;
using FlappyBird.CodeBase.Infrastructure.Signals;
using FlappyBird.CodeBase.UI;
using UnityEngine;
using Zenject;

namespace FlappyBird.CodeBase.Infrastructure
{
    public class GameUIController : IInitializable, IDisposable
    {
        private GameMenuScreenController _gameMenuScreenController;
        private PauseMenuScreenController _pauseMenuScreenController;
        private PlayerBehaviourController _playerBehaviourController;
        private GameOverScreenController _gameOverScreenController;
        private SignalBus _signalBus;

        public GameUIController(PlayerBehaviourController playerBehaviourController, SignalBus signalBus)
        {
            _playerBehaviourController = playerBehaviourController;
            _signalBus = signalBus;
        }

        public void Initialize()
        {
            _gameMenuScreenController = GameObject.FindObjectOfType<GameMenuScreenController>();
            _gameMenuScreenController.Show();
            _gameMenuScreenController.PauseButton.onClick.AddListener(OnPauseMenuButtonClicked);

            _pauseMenuScreenController = GameObject.FindObjectOfType<PauseMenuScreenController>();
            _pauseMenuScreenController.Hide();
            _pauseMenuScreenController.ReturnToGameButton.onClick.AddListener(OnReturnToGameButtonClicked);
            _pauseMenuScreenController.ReturnToMenuButton.onClick.AddListener(OnReturnToMenuButtonClicked);
            _pauseMenuScreenController.ExitGameButton.onClick.AddListener(OnExitButtonClicked);

            _gameOverScreenController = GameObject.FindObjectOfType<GameOverScreenController>();
            _gameOverScreenController.Hide();
            _gameOverScreenController.RestartButton.onClick.AddListener(OnRestartButtonClicked);
            _gameOverScreenController.ReturnToMenuButton.onClick.AddListener(OnReturnToMenuButtonClicked);
            _gameOverScreenController.ExitGameButton.onClick.AddListener(OnExitButtonClicked);

            _playerBehaviourController.OnPlayerDeathEvent += OnPlayerDeathEvent;
        }

        public void Dispose()
        {
            _gameMenuScreenController.Hide();
            _pauseMenuScreenController.Hide();
            _gameMenuScreenController.PauseButton.onClick.RemoveListener(OnPauseMenuButtonClicked);

            _pauseMenuScreenController.ReturnToGameButton.onClick.RemoveListener(OnReturnToGameButtonClicked);
            _pauseMenuScreenController.ReturnToMenuButton.onClick.RemoveListener(OnReturnToMenuButtonClicked);
            _pauseMenuScreenController.ExitGameButton.onClick.RemoveListener(OnExitButtonClicked);

            _gameOverScreenController.RestartButton.onClick.RemoveListener(OnRestartButtonClicked);
            _gameOverScreenController.ReturnToMenuButton.onClick.RemoveListener(OnReturnToMenuButtonClicked);
            _gameOverScreenController.ExitGameButton.onClick.RemoveListener(OnExitButtonClicked);
            _playerBehaviourController.OnPlayerDeathEvent -= OnPlayerDeathEvent;
        }

        private void OnPauseMenuButtonClicked()
        {
            _gameMenuScreenController.Hide();
            _pauseMenuScreenController.Show();
            Time.timeScale = 0;
        }

        private void OnReturnToGameButtonClicked()
        {
            Time.timeScale = 1;
            _gameMenuScreenController.Show();
            _pauseMenuScreenController.Hide();
        }

        private void OnReturnToMenuButtonClicked()
        {
            Time.timeScale = 1;
            _gameMenuScreenController.Hide();
            _pauseMenuScreenController.Hide();
            _signalBus.Fire<ReturnToMenuButtonClickedSignal>();
        }

        private void OnExitButtonClicked()
        {
            _signalBus.Fire<ExitButtonClickedSignal>();
        }

        private void OnPlayerDeathEvent()
        {
            _gameMenuScreenController.Hide();
            _pauseMenuScreenController.Hide();
            _gameOverScreenController.Show();
        }

        private void OnRestartButtonClicked()
        {
            _signalBus.Fire<RestartGameButtonClickedSignal>();
        }
    }
}