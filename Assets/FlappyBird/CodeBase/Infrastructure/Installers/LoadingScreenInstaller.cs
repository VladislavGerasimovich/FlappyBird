using FlappyBird.CodeBase.UI;
using UnityEngine;
using Zenject;

namespace FlappyBird.CodeBase.Infrastructure.Installers
{
    public class LoadingScreenInstaller : MonoInstaller
    {
        [SerializeField] private LoadingScreenController loadingScreenController;

        public override void InstallBindings()
        {
            loadingScreenController.Hide();
            Container.Bind<LoadingScreenController>().FromComponentInNewPrefab(loadingScreenController).AsSingle();
        }
    }
}