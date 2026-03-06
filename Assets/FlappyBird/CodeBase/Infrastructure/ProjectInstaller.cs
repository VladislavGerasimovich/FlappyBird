using FlappyBird.CodeBase.App;
using FlappyBird.CodeBase.Infrastructure.Signals;
using FlappyBird.CodeBase.InputSystem;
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
            Container.DeclareSignal<PlayerRevivedSignal>();
        }
    }
}