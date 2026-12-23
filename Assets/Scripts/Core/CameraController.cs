using UnityEngine;

public class CameraController : MonoBehaviour
{
    /*CameraController:
    Контроллер отвечает за управление камерой
    Возможные действия: Приближение/отдаление(Zoom), передвижение(Pan), остоновить передвижение(StopPan)
    */

    private float zoomSpeed = 0.5f;
    private float minZoom = 3f;
    private float maxZoom = 10f;
    private Vector2? grabWorldPoint;
    private bool isPanning;
    private Camera cam;



    void Awake()
    {
        cam = GetComponent<Camera>(); if (cam == null) Debug.LogError($"CameraController: Компонент 'cam' не найден!");
    }


    public void Zoom(float amount)
    {
        if (cam == null || isPanning) return;
        cam.orthographicSize = Mathf.Clamp(cam.orthographicSize - amount * zoomSpeed, minZoom, maxZoom);
    }

    public void Pan(Vector2 currentPointerWorldPoint)
    {   
        isPanning = true;
        if (grabWorldPoint == null) grabWorldPoint = currentPointerWorldPoint;
        transform.position += (Vector3)(grabWorldPoint.Value - currentPointerWorldPoint);
    }

    public void StopPan()
    {
        if (grabWorldPoint == null) return;
        isPanning = false;
        grabWorldPoint = null;
    }
}
