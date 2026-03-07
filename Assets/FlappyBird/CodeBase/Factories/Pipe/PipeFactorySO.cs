using UnityEngine;

public abstract class PipeFactorySO : ScriptableObject, IPipeFactory
{
    public abstract void Initialize();
    public abstract IPipe CreatePipe(Vector3 position);
    public abstract void ResetElements();
    public abstract void DisableObjectAbroadScreen();
}