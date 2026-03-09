using FlappyBird.CodeBase.App;
using FlappyBird.CodeBase.Infrastructure.Signals;
using UnityEngine;
using Zenject;

namespace FlappyBird.CodeBase.Infrastructure
{
    [CreateAssetMenu(
        fileName = "ProjectInstaller",
        menuName = "Installers/New ProjectInstaller")]
    public class ProjectInstaller : ScriptableObjectInstaller
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<Game>().AsSingle();
            Container.BindInterfacesAndSelfTo<SceneLoader>().AsSingle();
            Container.Bind<ApplicationFinisher>().AsSingle();
            Container.Bind<GameStateMachine>().AsSingle();
            Container.Bind<YandexSDK>().AsSingle();
            
            SignalBusInstaller.Install(Container);
            DeclareSignals();
        }

        private void DeclareSignals()
        {
            Container.DeclareSignal<PlayButtonClickedSignal>();
            Container.DeclareSignal<ExitButtonClickedSignal>();
            Container.DeclareSignal<RestartGameButtonClickedSignal>();
            Container.DeclareSignal<ReturnToMenuButtonClickedSignal>();
            Container.DeclareSignal<PlayerDiedSignal>();
        }
    }
}