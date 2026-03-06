using FlappyBird.CodeBase.Character;
using FlappyBird.CodeBase.InputSystem;
using UnityEngine;
using Zenject;

namespace FlappyBird.CodeBase.Infrastructure.Installers
{
    public class GameInstaller : MonoInstaller
    {
        [SerializeField] private ScriptableObject playerFactory;

        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<InputController>().AsSingle();
            Container.BindInterfacesTo<GameUIController>().AsSingle();
            Container.BindInterfacesAndSelfTo<PlayerBehaviourController>().AsSingle();
            Container.Bind<IPlayerFactory>().FromInstance(playerFactory as IPlayerFactory).AsSingle();
        }
    }
}