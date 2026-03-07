using UnityEngine;

[CreateAssetMenu(fileName = "GenericPipeFactory", menuName = "Factories/GenericPipeFactory")]
public class GenericPipeFactory : PipeFactorySO
{
    [SerializeField] private int count;
    [SerializeField] private bool autoExpand;
    [SerializeField] private GenericPipe pipePrefab;

    private PoolMono<GenericPipe> _pool;
    private GenericPipe _tempPipe;

    private Camera _camera;
    private Vector3 _despawnPoint;

    public override void Initialize()
    {
        GameObject genericPipeFactoryContainer = new GameObject("GenericPipeFactoryContainer");
        _pool = new PoolMono<GenericPipe>(pipePrefab, count, genericPipeFactoryContainer.transform);
        _pool.autoExpand = autoExpand;
        _camera = Camera.main;
        _despawnPoint = _camera.ViewportToWorldPoint(new Vector2(-1f, 0));
    }

    public override IPipe CreatePipe(Vector3 position)
    {
        _tempPipe = _pool.GetFreeElement();
        _tempPipe.transform.position = position;
        _tempPipe.gameObject.SetActive(true);

        return _tempPipe;
    }

    public override void ResetElements()
    {
        _pool.ResetElements();
    }

    public override void DisableObjectAbroadScreen()
    {
        foreach (GenericPipe pipe in _pool.Pool)
        {
            if (pipe.gameObject.activeSelf == true)
            {
                if (pipe.gameObject.transform.position.x < _despawnPoint.x)
                {
                    pipe.gameObject.SetActive(false);
                }
            }
        }
    }
}