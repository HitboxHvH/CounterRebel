using UnityEngine;

public interface IExternalRotationTarget
{
    void SetExternalRotation(Vector2 externalRotate);
    void ClearExternalRotation();
}
