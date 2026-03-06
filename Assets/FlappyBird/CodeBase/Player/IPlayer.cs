using System;

namespace FlappyBird.CodeBase.Character
{
    public interface IPlayer
    {
        event Action OnDeathEvent;
        event Action OnResetEvent;
        void Jump();
        void Revive();
        void Die();
    }
}