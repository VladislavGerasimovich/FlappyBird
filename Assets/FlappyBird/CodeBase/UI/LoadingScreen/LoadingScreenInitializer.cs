using UnityEngine;
using Zenject;

namespace FlappyBird.CodeBase.UI
{
    public class LoadingScreenInitializer : MonoInstaller
    {
        [SerializeField] private LoadingScreenController loadingScreenController;

        public override void InstallBindings()
        {
            this.Container.Bind<LoadingScreenController>().FromComponentInNewPrefab(loadingScreenController).AsSingle();
        }
    }
}