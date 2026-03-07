using UnityEngine;
using UnityEngine.UI;

namespace FlappyBird.CodeBase.UI
{
    public class PauseMenuScreenController : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private Button _returnToGameButton;
        [SerializeField] private Button _returnToMenuButton;
        [SerializeField] private Button _exitGameButton;
        
        public Button ReturnToGameButton => _returnToGameButton;
        public Button ReturnToMenuButton => _returnToMenuButton;
        public Button ExitGameButton => _exitGameButton;
        
        public void Show()
        {
            _canvasGroup.alpha = 1;
            _canvasGroup.interactable = true;
            _canvasGroup.blocksRaycasts = true;
        }

        public void Hide()
        {
            if (_canvasGroup == null)
                return;
            
            _canvasGroup.alpha = 0;
            _canvasGroup.interactable = false;
            _canvasGroup.blocksRaycasts = false;
        }
    }
}