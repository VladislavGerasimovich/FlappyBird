using UnityEngine;

public interface IPipeFactory
{
    void Initialize();
    IPipe CreatePipe(Vector3 position);
}