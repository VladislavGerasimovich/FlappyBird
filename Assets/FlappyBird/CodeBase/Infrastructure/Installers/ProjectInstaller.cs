using FlappyBird.CodeBase.App;
using FlappyBird.CodeBase.Infrastructure.Signals;
using FlappyBird.CodeBase.Infrastructure.Transitions;
using UnityEngine;
using Zenject;

namespace FlappyBird.CodeBase.Infrastructure.Installers
{
    [CreateAssetMenu(
        fileName = "ProjectInstaller",
        menuName = "Installers/New ProjectInstaller")]
    public class ProjectInstaller : ScriptableObjectInstaller
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<SceneLoader>().AsSingle();
            Container.BindInterfacesTo<ApplicationFinisher>().AsSingle();
            Container.Bind<YandexSDK>().AsSingle();
            Container.BindInterfacesTo<GameStateMachine>().AsSingle();
            
            Container.Bind<BootstrapState>().AsSingle();
            Container.Bind<LoadMenuState>().AsSingle();
            Container.Bind<MenuLoopState>().AsSingle();
            Container.Bind<LoadGameState>().AsSingle();
            Container.Bind<GameLoopState>().AsSingle();
            Container.BindInterfacesAndSelfTo<GameLoopTransition>().AsSingle();
            Container.BindInterfacesAndSelfTo<LoadGameTransition>().AsSingle();
            Container.BindInterfacesAndSelfTo<LoadMenuTransition>().AsSingle();
            Container.BindInterfacesAndSelfTo<MenuLoopTransition>().AsSingle();
            Container.BindInterfacesAndSelfTo<ReturnToMenuTransition>().AsSingle();
            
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