using UnityEngine;

namespace FlappyBird.CodeBase.Character
{
    public class GenericPlayerFactory : MonoBehaviour, IPlayerFactory
    {
        [SerializeField] protected GameObject _player;

        public IPlayer CreatePlayer()
        {
            var instance = Instantiate(_player, Vector3.zero, Quaternion.identity);
            
            return instance.GetComponent<IPlayer>();
        }
    }
}