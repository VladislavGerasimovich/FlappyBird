using UnityEngine;

namespace FlappyBird.CodeBase.Pipes
{
    [CreateAssetMenu(menuName = "FactoryConfig/GenericPipeFactoryConfig", fileName = "GenericPipeFactoryConfig")]
    public class GenericPipeFactoryConfig : ScriptableObject
    {
        public float Delay;
        public float UpperBound;
        public float LowerBound;
    }
}