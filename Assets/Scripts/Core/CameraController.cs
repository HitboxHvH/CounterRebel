using UnityEngine;

public class CameraController : MonoBehaviour
{
    /*CameraController:
    Контроллер отвечает за управление камерой
    Возможные действия: Приближение/отдаление(Zoom), передвижение(Pan)
    */

    private float zoomSpeed = 0.5f;
    private float minZoom = 3f;
    private float maxZoom = 10f;
    private Camera cam;



    void Awake()
    {
        cam = GetComponent<Camera>(); if (cam == null) Debug.LogError($"CameraController: Компонент 'cam' не найден!");
    }


    public void Zoom(float amount)
    {
        if (cam == null) return;
        cam.orthographicSize = Mathf.Clamp(cam.orthographicSize - amount * zoomSpeed, minZoom, maxZoom);
    }

    public void Pan(Vector2 offset)
    {
        if (cam == null) return;
        transform.position += (Vector3)offset;
    }
}
