using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FlappyBird.CodeBase.Infrastructure
{
    public class SceneLoader
    {
        public void LoadScene(string sceneName, Action onLoaded = null)
        {
            if (SceneManager.GetActiveScene().name == sceneName)
            {
                onLoaded?.Invoke();
                
                return;
            }
            
            AsyncOperation asyncOperation = SceneManager.LoadSceneAsync(sceneName);
            asyncOperation.completed += _ => onLoaded?.Invoke();
        }
    }
}