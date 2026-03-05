using FlappyBird.CodeBase.App;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace FlappyBird.CodeBase.Infrastructure.Installers
{
    public sealed class MenuSceneInstaller : MonoInstaller
    {
        [SerializeField]
        private Button playButton;

        [SerializeField]
        private Button exitButton;

        public override void InstallBindings()
        {
            Container.BindInterfacesTo<StartGameButton>().AsSingle().WithArguments(playButton).NonLazy();
            Container.BindInterfacesTo<ExitGameButton>().AsSingle().WithArguments(exitButton).NonLazy();
        }
    }
}