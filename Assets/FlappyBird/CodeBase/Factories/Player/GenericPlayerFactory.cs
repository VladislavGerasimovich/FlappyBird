using UnityEngine;

namespace FlappyBird.CodeBase.Character
{
    [CreateAssetMenu(fileName = "GenericPlayerFactory", menuName = "Factories/GenericPlayerFactory")]
    public class GenericPlayerFactory : PlayerFactorySO
    {
        [SerializeField] protected GameObject _player;

        public override IPlayer CreatePlayer()
        {
            var instance = Instantiate(_player, Vector3.zero, Quaternion.identity);
            
            return instance.GetComponent<IPlayer>();
        }
    }
}