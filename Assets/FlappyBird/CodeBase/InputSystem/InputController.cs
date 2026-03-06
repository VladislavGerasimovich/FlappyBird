using FlappyBird.CodeBase.Infrastructure;
using UnityEngine;
using Zenject;

namespace FlappyBird.CodeBase.InputSystem
{
    public class InputController : ITickable
    {
        private PlayerBehaviourController _playerBehaviourController;

        public InputController(PlayerBehaviourController playerBehaviourController)
        {
            _playerBehaviourController = playerBehaviourController;
        }

        public void Tick()
        {
            if (_playerBehaviourController.Player == null && _playerBehaviourController.IsDead == false)
                return;

            if (Input.GetKeyDown(KeyCode.Space))
            {
                _playerBehaviourController.Player.Jump();
            }
        }
    }
}