using System;
using FlappyBird.CodeBase.Infrastructure.Signals;
using FlappyBird.CodeBase.UI;
using Zenject;

namespace FlappyBird.CodeBase.Infrastructure
{
    public class GameUIController : IInitializable, IDisposable
    {
        private GameMenuScreenController _gameMenuScreenController;
        private PauseMenuScreenController _pauseMenuScreenController;
        private GameOverScreenController _gameOverScreenController;
        private SignalBus _signalBus;

        public event Action OnPauseMenuButtonClickedEvent;
        public event Action OnReturnToGameButtonClickedEvent;

        public GameUIController(SignalBus signalBus,
            GameMenuScreenController gameMenuScreenController,
            PauseMenuScreenController pauseMenuScreenController, GameOverScreenController gameOverScreenController)
        {
            _signalBus = signalBus;
            _gameMenuScreenController = gameMenuScreenController;
            _pauseMenuScreenController = pauseMenuScreenController;
            _gameOverScreenController = gameOverScreenController;
        }

        public void Initialize()
        {
            _signalBus.Subscribe<PlayerDiedSignal>(OnPlayerDied);

            _gameMenuScreenController.Show();
            _gameMenuScreenController.PauseButton.onClick.AddListener(OnPauseMenuButtonClicked);

            _pauseMenuScreenController.Hide();
            _pauseMenuScreenController.ReturnToGameButton.onClick.AddListener(OnReturnToGameButtonClicked);
            _pauseMenuScreenController.ReturnToMenuButton.onClick.AddListener(OnReturnToMenuButtonClicked);
            _pauseMenuScreenController.ExitGameButton.onClick.AddListener(OnExitButtonClicked);

            _gameOverScreenController.Hide();
            _gameOverScreenController.RestartButton.onClick.AddListener(OnRestartButtonClicked);
            _gameOverScreenController.ReturnToMenuButton.onClick.AddListener(OnReturnToMenuButtonClicked);
            _gameOverScreenController.ExitGameButton.onClick.AddListener(OnExitButtonClicked);
        }

        public void Dispose()
        {
            _signalBus.Unsubscribe<PlayerDiedSignal>(OnPlayerDied);

            _gameMenuScreenController.Hide();
            _pauseMenuScreenController.Hide();
            _gameMenuScreenController.PauseButton.onClick.RemoveListener(OnPauseMenuButtonClicked);

            _pauseMenuScreenController.ReturnToGameButton.onClick.RemoveListener(OnReturnToGameButtonClicked);
            _pauseMenuScreenController.ReturnToMenuButton.onClick.RemoveListener(OnReturnToMenuButtonClicked);
            _pauseMenuScreenController.ExitGameButton.onClick.RemoveListener(OnExitButtonClicked);

            _gameOverScreenController.RestartButton.onClick.RemoveListener(OnRestartButtonClicked);
            _gameOverScreenController.ReturnToMenuButton.onClick.RemoveListener(OnReturnToMenuButtonClicked);
            _gameOverScreenController.ExitGameButton.onClick.RemoveListener(OnExitButtonClicked);
        }

        private void OnPauseMenuButtonClicked()
        {
            _gameMenuScreenController.Hide();
            _pauseMenuScreenController.Show();
            OnPauseMenuButtonClickedEvent?.Invoke();
        }

        private void OnReturnToGameButtonClicked()
        {
            _gameMenuScreenController.Show();
            _pauseMenuScreenController.Hide();
            OnReturnToGameButtonClickedEvent?.Invoke();
        }

        private void OnReturnToMenuButtonClicked()
        {
            _gameMenuScreenController.Hide();
            _pauseMenuScreenController.Hide();
            _signalBus.Fire<ReturnToMenuButtonClickedSignal>();
        }

        private void OnExitButtonClicked()
        {
            _signalBus.Fire<ExitButtonClickedSignal>();
        }

        private void OnPlayerDied()
        {
            _gameMenuScreenController.Hide();
            _pauseMenuScreenController.Hide();
            _gameOverScreenController.Show();
        }

        private void OnRestartButtonClicked()
        {
            _signalBus.Fire<RestartGameButtonClickedSignal>();
            _gameMenuScreenController.Show();
            _pauseMenuScreenController.Hide();
            _gameOverScreenController.Hide();
        }
    }
}