using UnityEngine;

public class CameraController : MonoBehaviour
{
    /*CameraController:
    Контроллер отвечает за управление камерой
    Возможные действия: Приближение(ZoomIn), Отдаление(ZoomOut) и передвижение(Pan)
    */

    private float zoomSpeed = 0.05f;
    private float minZoom = 3f;
    private float maxZoom = 10f;
    private Camera cam;



    void Awake()
    {
        cam = GetComponent<Camera>(); if (cam == null) Debug.LogError($"CameraController: Компонент 'cam' не найден!");
    }


    public void ZoomIn(float amount)
    {   
        if (cam == null) return;
        cam.orthographicSize = Mathf.Clamp(cam.orthographicSize - amount * zoomSpeed, minZoom, maxZoom);

        Debug.Log($"CameraController: Приближение");
    }

    public void ZoomOut(float amount)
    {   
        if (cam == null) return;
        cam.orthographicSize = Mathf.Clamp(cam.orthographicSize + amount * zoomSpeed, minZoom, maxZoom);
        Debug.Log($"CameraController: Отдаление");
    }   

    public void Pan(Vector2 offset)
    {
        if (cam == null) return;
        transform.position += (Vector3)offset;
    }
}
