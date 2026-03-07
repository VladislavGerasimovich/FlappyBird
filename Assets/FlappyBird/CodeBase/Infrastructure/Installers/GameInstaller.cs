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
        [SerializeField] private ScriptableObject playerFactory;
        [SerializeField] private ScriptableObject pipeFactory;
        
        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<InputController>().AsSingle();
            Container.BindInterfacesAndSelfTo<GameUIController>().AsSingle();
            Container.BindInterfacesAndSelfTo<PlayerBehaviourController>().AsSingle();
            Container.BindInterfacesTo<TimeController>().AsSingle();
            Container.Bind<GameMenuScreenController>().FromComponentInHierarchy().AsSingle();
            Container.Bind<PauseMenuScreenController>().FromComponentInHierarchy().AsSingle();
            Container.Bind<GameOverScreenController>().FromComponentInHierarchy().AsSingle();
            Container.Bind<IPlayerFactory>().FromInstance(playerFactory as IPlayerFactory).AsSingle();
            Container.BindInterfacesAndSelfTo<IPipeFactory>().FromInstance(pipeFactory as IPipeFactory).AsSingle();
            Container.BindInterfacesTo<PipesController>().AsSingle().WithArguments(3f, 4f, 7f);
        }
    }
}