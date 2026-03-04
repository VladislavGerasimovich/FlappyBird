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
            this.Container.BindInterfacesAndSelfTo<Game>().AsSingle();
            this.Container.BindInterfacesAndSelfTo<SceneLoader>().AsSingle();
            this.Container.Bind<GameStateMachine>().AsSingle();
        }
    }
}