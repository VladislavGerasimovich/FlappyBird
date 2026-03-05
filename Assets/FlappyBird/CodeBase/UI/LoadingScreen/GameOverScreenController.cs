using UnityEngine;
using UnityEngine.UI;

public class GameOverScreenController : MonoBehaviour
{
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private Button _restartButton;
    [SerializeField] private Button _returnToMenuButton;
    [SerializeField] private Button _exitGameButton;
        
    public Button RestartButton => _restartButton;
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
        _canvasGroup.alpha = 0;
        _canvasGroup.interactable = false;
        _canvasGroup.blocksRaycasts = false;
    }
}