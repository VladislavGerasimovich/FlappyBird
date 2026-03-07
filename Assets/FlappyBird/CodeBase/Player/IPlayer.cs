using System;

namespace FlappyBird.CodeBase.Character
{
    public interface IPlayer
    {
        event Action OnDeathEvent;
        void Jump();
        void Revive();
    }
}