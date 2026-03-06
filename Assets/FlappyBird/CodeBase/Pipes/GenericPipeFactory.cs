using UnityEngine;
using Zenject;

[CreateAssetMenu(fileName = "GenericPipeFactory", menuName = "Factories/GenericPipeFactory")]
public class GenericPipeFactory : PipeFactorySO, IInitializable
{
    [SerializeField] private int count;
    [SerializeField] private bool autoExpand;
    [SerializeField] private GenericPipe pipePrefab;

    private PoolMono<GenericPipe> _pool;
    private GenericPipe _tempPipe;

    public override void Initialize()
    {
        GameObject genericPipeFactoryContainer = new GameObject("GenericPipeFactoryContainer");
        _pool = new PoolMono<GenericPipe>(pipePrefab, count, genericPipeFactoryContainer.transform);
        _pool.autoExpand = autoExpand;
    }
    
    public override IPipe CreatePipe(Vector3 position)
    {
        _tempPipe = _pool.GetFreeElement();
        _tempPipe.transform.position = position;
        
        return _tempPipe;
    }
}