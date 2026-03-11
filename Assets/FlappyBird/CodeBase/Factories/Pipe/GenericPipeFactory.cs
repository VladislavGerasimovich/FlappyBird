using UnityEngine;
using Zenject;

public class GenericPipeFactory : MonoBehaviour, IPipeFactory, IInitializable, ITickable
{
    [SerializeField] private int count;
    [SerializeField] private bool autoExpand;
    [SerializeField] private GenericPipe pipePrefab;

    private Vector3 _despawnPoint;
    private PoolMono<GenericPipe> _pool;
    private GenericPipe _tempPipe;
    private Camera _camera;

    public void Initialize()
    {
        GameObject genericPipeFactoryContainer = new GameObject("GenericPipeFactoryContainer");
        _pool = new PoolMono<GenericPipe>(pipePrefab, count, genericPipeFactoryContainer.transform);
        _pool.autoExpand = autoExpand;
        _camera = Camera.main;
        _despawnPoint = _camera.ViewportToWorldPoint(new Vector2(-1f, 0));
    }

    public void Tick()
    {
        DisableObjectAbroadScreen();
    }

    public void CreatePipe(Vector3 position)
    {
        _tempPipe = _pool.GetFreeElement();
        _tempPipe.transform.position = position;
        _tempPipe.gameObject.SetActive(true);
    }

    public void ResetElements()
    {
        _pool.ResetElements();
    }

    private void DisableObjectAbroadScreen()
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