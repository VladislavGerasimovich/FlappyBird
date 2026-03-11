using FlappyBird.CodeBase.Character;
using FlappyBird.CodeBase.InputSystem;
using FlappyBird.CodeBase.Pipes;
using FlappyBird.CodeBase.UI;
using UnityEngine;
using Zenject;

namespace FlappyBird.CodeBase.Infrastructure.Installers
{
    public class GameInstaller : MonoInstaller
    {
        [SerializeField] private GenericPlayerFactory _genericPlayerFactory;
        [SerializeField] private GenericPipeFactory _genericPipeFactory;
        [SerializeField] private GenericPipeFactoryConfig _genericPipeFactoryConfig;
        
        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<InputController>().AsSingle();
            Container.BindInterfacesAndSelfTo<GameUIController>().AsSingle();
            Container.BindInterfacesAndSelfTo<PlayerBehaviourController>().AsSingle();
            Container.BindInterfacesTo<TimeController>().AsSingle();
            Container.Bind<GameMenuScreenController>().FromComponentInHierarchy().AsSingle();
            Container.Bind<PauseMenuScreenController>().FromComponentInHierarchy().AsSingle();
            Container.Bind<GameOverScreenController>().FromComponentInHierarchy().AsSingle();
            Container.Bind<IPlayerFactory>().FromInstance(_genericPlayerFactory).AsSingle();
            Container.Bind<GenericPipeFactoryConfig>().FromInstance(_genericPipeFactoryConfig).AsSingle();
            Container.BindInterfacesAndSelfTo<GenericPipeFactory>().FromInstance(_genericPipeFactory).AsSingle();
            Container.BindInterfacesTo<PipesController>().AsSingle();
        }
    }
}