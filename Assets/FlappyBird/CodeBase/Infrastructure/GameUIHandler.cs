using System;
using FlappyBird.CodeBase.UI;
using UnityEngine;

namespace FlappyBird.CodeBase.Infrastructure
{
    public class GameUIHandler
    {
        private GameMenuScreenController _gameMenuScreenController;
        private PauseMenuScreenController _pauseMenuScreenController;

        public event Action OnReturnToMenuButtonClickedEvent;
        public event Action OnExitButtonClickedEvent;

        public void Initialize()
        {
            _gameMenuScreenController = GameObject.FindObjectOfType<GameMenuScreenController>();
            _gameMenuScreenController.Show();
            _pauseMenuScreenController = GameObject.FindObjectOfType<PauseMenuScreenController>();
            _pauseMenuScreenController.Hide();
            _gameMenuScreenController.PauseButton.onClick.AddListener(OnPauseMenuButtonClicked);
            _pauseMenuScreenController.ReturnToGameButton.onClick.AddListener(OnReturnToGameButtonClicked);
            _pauseMenuScreenController.ReturnToMenuButton.onClick.AddListener(OnReturnToMenuButtonClicked);
            _pauseMenuScreenController.ExitGameButton.onClick.AddListener(OnExitButtonClicked);
        }

        public void Deinitialize()
        {
            _gameMenuScreenController.Hide();
            _pauseMenuScreenController.Hide();
            _gameMenuScreenController.PauseButton.onClick.RemoveListener(OnPauseMenuButtonClicked);
            _pauseMenuScreenController.ReturnToGameButton.onClick.RemoveListener(OnReturnToGameButtonClicked);
            _pauseMenuScreenController.ReturnToMenuButton.onClick.RemoveListener(OnReturnToMenuButtonClicked);
            _pauseMenuScreenController.ExitGameButton.onClick.RemoveListener(OnExitButtonClicked);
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
            OnReturnToMenuButtonClickedEvent?.Invoke();
        }
        
        private void OnExitButtonClicked()
        {
            OnExitButtonClickedEvent?.Invoke();
        }
    }
}