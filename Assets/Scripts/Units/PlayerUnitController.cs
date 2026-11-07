using System.Collections.Generic;
using UnityEngine;

public class PlayerUnitController : MonoBehaviour, IUnitControllable
{   
    /*PlayerUnitController:
    
    */

    [Header("Настройки передвижения:")]
    [Tooltip("Скорость бега")]
    [SerializeField] private float runningSpeed = 1.5f;
    [Tooltip("Скорость ходьбы")]
    [SerializeField] private float walkingSpeed = 1f;
    private Rigidbody2D rb2D;
    private bool isStoped;


    [Header("Настройки планирования пути:")]
    [Tooltip("Минимальная дистанция между точками")]
    [SerializeField] private float minPointDistance = 0.05f;
    [Tooltip("Минимальная дистанция от стены")]
    [SerializeField] private float minWallDistance = 0.125f;
    [Tooltip("Максимальное кол-во точек пути")]
    [SerializeField] private int maxPathPoints = 500;
    private List<Vector2> pathPoints = new List<Vector2>();
    private int currentPointIndex;
    private LayerMask pathBlockLayer;
    private Vector2? rotateDirection;
    private bool isPathSet;
    private bool isRotating;


    [Header("Настройки отображения:")]
    private LineRenderer bodyLineRenderer;
    private LineRenderer legsLineRenderer;
    private bool hovered = false;


    [Header("Настройки звука:")]
    [Tooltip("Звук бега")]
    [SerializeField] private AudioClip runningSound;
    [Tooltip("Звук ходьбы")]
    [SerializeField] private AudioClip walkingSound;
    private AudioSource legsAudioSource;



    void Start()
    {
        rb2D = GetComponent<Rigidbody2D>(); if (rb2D == null) Debug.LogError($"PlayerUnitController: Компонент 'rb2D' не найден!");
        bodyLineRenderer = GetComponent<LineRenderer>(); if (bodyLineRenderer == null) Debug.LogWarning($"PlayerUnitController: Компонент 'BodyLineRenderer' не найден!");
        legsLineRenderer = transform.Find("Legs").GetComponent<LineRenderer>(); if (legsLineRenderer == null) Debug.LogWarning("PlayerUnitController: Компонент 'LegsLineRenderer' не найден!");
        pathBlockLayer = LayerMask.GetMask("Wall", "Obstacle");
        legsAudioSource = transform.Find("Legs").GetComponent<AudioSource>(); if (legsAudioSource == null) Debug.LogWarning($"PlayerUnitController: Компонент 'LegsAudioSource' не найден!");
    }


    public void SetHovered(bool value)
    {   
        //To do: Насколько помню Hover именно как Game OBJ но он не должен поворачиваться 
        hovered = value;
        Debug.Log($"{name}/{hovered}: {(value ? "на меня навели" : "с меня отвели")}");
    }


    public void OnPrimaryDragStarted()
    {
        //To do: Стоит вынести обработку LegsLineRenderer в отдельный метод
        pathPoints.Clear();
        pathPoints.Add(transform.position);
        currentPointIndex = 0;
        ResumeMovement();
        legsLineRenderer.positionCount = 1;
        legsLineRenderer.SetPosition(0, transform.position);
    }

    public void OnPrimaryDragUpdated(Vector2 pointerPosition)
    {   
        Vector2 lastPoint = pathPoints.Count > 0 ? pathPoints[pathPoints.Count - 1] : rb2D.position;
        Vector2 dirToPointerPosition = (pointerPosition - lastPoint).normalized;
        float distToPointerPosition = Vector2.Distance(lastPoint, pointerPosition);
        RaycastHit2D wallBetween = Physics2D.Raycast(lastPoint, dirToPointerPosition, distToPointerPosition, pathBlockLayer);
        Collider2D nearWall = Physics2D.OverlapCircle(pointerPosition, minWallDistance, pathBlockLayer);

        if (wallBetween.collider == null && nearWall == null && pathPoints.Count < maxPathPoints)
        {
            if (Vector2.Distance(pathPoints[pathPoints.Count - 1], pointerPosition) > minPointDistance)
            {
                isPathSet = true;
                pathPoints.Add(pointerPosition);
                legsLineRenderer.positionCount++;
                legsLineRenderer.SetPosition(legsLineRenderer.positionCount - 1, pointerPosition);
            }
        }
    }

    public void OnPrimaryDragEnded()
    {
        isPathSet = pathPoints.Count > 0;
    }

    public void OnPrimaryClicked()
    {   
        if (isStoped == false)
        {
            StopMovement();
        }
        else
        {
            ResumeMovement();
        }
    }


    public void OnSecondaryDragStarted(Vector2 pointerPosition)
    {
        isRotating = true;
        bodyLineRenderer.positionCount = 2;
        bodyLineRenderer.SetPosition(0, transform.position);
        bodyLineRenderer.SetPosition(1, pointerPosition);
    }

    public void OnSecondaryDragUpdated(Vector2 pointerPosition)
    {
        rotateDirection = pointerPosition - (Vector2)transform.position;
        bodyLineRenderer.SetPosition(0, transform.position);
        bodyLineRenderer.SetPosition(1, pointerPosition);
    }

    public void OnSecondaryDragEnded()
    {
        isRotating = false;
        if (rotateDirection == null) 
        bodyLineRenderer.positionCount = 0;
    }

    public void OnSecondaryClicked()
    {
        //To do: Добавить обработку метода вызова UI 
    }


    void LateUpdate()
    {
        if (isPathSet && !isStoped && pathPoints.Count > 0 && currentPointIndex < pathPoints.Count)
        {
            int pointsToDraw = pathPoints.Count - currentPointIndex + 1;
            legsLineRenderer.positionCount = pointsToDraw;
            legsLineRenderer.SetPosition(0, transform.position);

            for (int i = 1; i < pointsToDraw; i++)
            {
                legsLineRenderer.SetPosition(i, pathPoints[currentPointIndex + i - 1]);
            }
        }
    }


    private void StopMovement()
    {
        isStoped = true;
        rb2D.linearVelocity = Vector2.zero;
    }

    private void ResumeMovement()
    {
        isStoped = false;
    }
    

    void FixedUpdate()
    {   
        //Test new code
        //To do: Необходимо будет продумать выбор скорости если будет механика перебежки
        if (isPathSet&& !isStoped && currentPointIndex < pathPoints.Count)
        {
            Vector2 currentPoint = pathPoints[currentPointIndex];
            Vector2 directionToPoint = (currentPoint - rb2D.position).normalized;
            rb2D.linearVelocity = directionToPoint * walkingSpeed;

            if (!isRotating && directionToPoint != Vector2.zero) //To do: Потом добавить проверку вижн системы
            {
                float angleToPoint = Mathf.Atan2(directionToPoint.y, directionToPoint.x) * Mathf.Rad2Deg;
                Quaternion pointRotation = Quaternion.Euler(0, 0, angleToPoint + 90f);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, pointRotation, 360f * Time.fixedDeltaTime); // 360f * коэф реакции
            }

            if (Vector2.Distance(rb2D.position, currentPoint) < 0.1f)
            {
                currentPointIndex++;
                if (currentPointIndex >= pathPoints.Count)
                {
                    isPathSet = false;
                    rb2D.linearVelocity = Vector2.zero;
                    pathPoints.Clear();
                    currentPointIndex = 0;
                    legsLineRenderer.positionCount = 0;
                }
            }
        }
        else
        {
            rb2D.linearVelocity = Vector2.zero;
        }

        if (rotateDirection is Vector2 rotateDir)
        {
            float angleRotation = Mathf.Atan2(rotateDir.y, rotateDir.x) * Mathf.Rad2Deg;
            Quaternion rotation = Quaternion.Euler(0, 0, angleRotation + 90f);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, rotation, 360f * Time.fixedDeltaTime); //360f - Коэф реакции 

            if (Quaternion.Angle(transform.rotation, rotation) < 1f) //To do: Потом добавить проверку вижн системы
            {
                rotateDirection = null;
                if (isRotating == false) 
                bodyLineRenderer.positionCount = 0;
            }
        }
    }
}
