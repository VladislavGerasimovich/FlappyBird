using UnityEngine;

namespace FlappyBird.CodeBase.Character
{
    public abstract class PlayerFactorySO : ScriptableObject, IPlayerFactory
    {
        public abstract IPlayer CreatePlayer();
    }
}