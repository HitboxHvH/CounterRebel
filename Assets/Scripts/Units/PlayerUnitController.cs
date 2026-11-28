using System.Collections.Generic;
using UnityEngine.Animations;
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
    private Rigidbody2D rb2D; //To do: мб сделать рекваер компонент чтобы он по дефолту был
    private bool isStopped;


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
    private Vector2? rotateDirection; //To do: Стоит сделать публичный метод SetRotating для возможности задать поворот из вне
    private bool isPathSet;
    private bool isRotating;


    [Header("Настройки отображения:")]
    private LineRenderer legsLineRenderer;
    private LineRenderer bodyLineRenderer;
    private Animator legsAnimator;
    private SpriteRenderer hoverRenderer;
    private RotationConstraint hoverConstraint;
    private int lastPathPointsCount;
    private int lastDrawnPointIndex;


    [Header("Настройки звука:")]
    [Tooltip("Звук бега")]
    [SerializeField] private AudioClip runningSound;
    [Tooltip("Звук ходьбы")]
    [SerializeField] private AudioClip walkingSound;
    private AudioSource legsAudioSource;



    void Start()
    {
        rb2D = GetComponent<Rigidbody2D>(); if (rb2D == null) Debug.LogError($"PlayerUnitController: Обьект {name}, компонент 'rb2D' не найден!");
        pathBlockLayer = LayerMask.GetMask("Wall", "Obstacle");
        bodyLineRenderer = GetComponent<LineRenderer>(); if (bodyLineRenderer == null) Debug.LogWarning($"PlayerUnitController: Обьект {name}, компонент 'BodyLineRenderer' не найден!");
        
        Transform legs = transform.Find("Legs");
        if (legs == null)
        {
            Debug.LogWarning($"PlayerUnitController: Обьект {name}, дочерний обьект 'Legs' не найден!");
        }
        else
        {
            legsLineRenderer = legs.GetComponent<LineRenderer>(); if (legsLineRenderer == null) Debug.LogWarning($"PlayerUnitController: Обьект {name}, компонент 'LegsLineRenderer' не найден!");
            legsAnimator = legs.GetComponent<Animator>(); if (legsAnimator == null) Debug.LogError($"PlayerUnitController: Обьект {name}, компонент 'LegsAnimator' не найден!"); 
            legsAudioSource = legs.GetComponent<AudioSource>();
            if (legsAudioSource == null)
            {
                Debug.LogWarning($"PlayerUnitController: Обьект {name}, компонент 'LegsAudioSource' не найден!");
            }
            else
            {
                legsAudioSource.clip = walkingSound;
            }
        }

        Transform hoverIndicator = transform.Find("HoverIndicator");
        if (hoverIndicator == null)
        {
            Debug.LogWarning($"PlayerUnitController: Обьект {name}, дочерний обьект 'HoverIndicator' не найден!");
        }
        else
        {
            hoverRenderer = hoverIndicator.GetComponent<SpriteRenderer>(); if (hoverRenderer == null) Debug.LogWarning($"PlayerUnitController: Обьект {name}, компонент 'hoverRenderer' не найден!");
            hoverConstraint = hoverIndicator.GetComponent<RotationConstraint>(); if (hoverConstraint == null) Debug.LogWarning($"PlayerUnitController: Обьект {name},  компонент 'hoverConstraint' не найден!");
        }
    }


    public void SetHovered(bool hovered)
    {   
        if (hoverRenderer == null || hoverConstraint == null) return;
        hoverRenderer.enabled = hovered;
        hoverConstraint.enabled = hovered;
    }


    public void OnPrimaryDragStarted()
    {
        pathPoints.Clear();
        pathPoints.Add(transform.position);
        currentPointIndex = 0;
        ResumeMovement();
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
            if (distToPointerPosition > minPointDistance)
            {
                isPathSet = true;
                pathPoints.Add(pointerPosition);
            }
        }
    }

    public void OnPrimaryDragEnded()
    {
        isPathSet = pathPoints.Count > 0;
    }

    public void OnPrimaryClicked()
    {   
        if (isStopped == false)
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
        if (bodyLineRenderer == null) return;
        bodyLineRenderer.positionCount = 2;
        bodyLineRenderer.SetPosition(0, transform.position);
        bodyLineRenderer.SetPosition(1, pointerPosition);
    }

    public void OnSecondaryDragUpdated(Vector2 pointerPosition)
    {
        rotateDirection = pointerPosition - (Vector2)transform.position;
        if (bodyLineRenderer == null) return;
        bodyLineRenderer.SetPosition(0, transform.position);
        bodyLineRenderer.SetPosition(1, pointerPosition);
    }

    public void OnSecondaryDragEnded()
    {
        isRotating = false;
        if (rotateDirection == null && bodyLineRenderer != null)
        {
            bodyLineRenderer.positionCount = 0;
        }
    }

    public void OnSecondaryClicked()
    {
        //To do: Добавить обработку метода вызова UI 
    }


    void LateUpdate()
    {
        UpdateMovementFeedback();
        UpdatePathVisual();
    }

    private void UpdateMovementFeedback()
    {
        if (legsAudioSource == null || legsAnimator == null) return;

        bool isMoving = rb2D.linearVelocity.magnitude > 0.1f;
        legsAnimator.SetBool("IsWalking", isMoving);

        if (isMoving && !legsAudioSource.isPlaying)
        {
            legsAudioSource.Play();
        }
        else if (!isMoving && legsAudioSource.isPlaying)
        {
            legsAudioSource.Stop();
        }
    }

    private void UpdatePathVisual()
    {
        if (legsLineRenderer == null) return;

        if (isPathSet && !isStopped && pathPoints.Count > 0 && currentPointIndex < pathPoints.Count)
        {
            int pointsToDraw = pathPoints.Count - currentPointIndex + 1;

            if (pointsToDraw != lastPathPointsCount || currentPointIndex != lastDrawnPointIndex || legsLineRenderer.positionCount != pointsToDraw)
            {
                legsLineRenderer.positionCount = pointsToDraw;
                for (int i = 1; i < pointsToDraw; i++)
                {
                    legsLineRenderer.SetPosition(i, pathPoints[currentPointIndex + i - 1]);
                }
                lastPathPointsCount = pointsToDraw;
                lastDrawnPointIndex = currentPointIndex;
            }

            legsLineRenderer.SetPosition(0, transform.position);
        }
    }


    private void StopMovement()
    {
        isStopped = true;
        rb2D.linearVelocity = Vector2.zero;
        //To do: Здесь напрямую вызывать метод отрисовки индикатора
    }

    private void ResumeMovement()
    {
        isStopped = false;
        //To do: Здесь напрямую вызывать метод отрисовки индикатора
    }
    

    void FixedUpdate()
    {
        if (isPathSet && !isStopped && currentPointIndex < pathPoints.Count)
        {
            Vector2 currentPoint = pathPoints[currentPointIndex];
            Vector2 directionToPoint = (currentPoint - rb2D.position).normalized;
            rb2D.linearVelocity = directionToPoint * walkingSpeed;

            if (rotateDirection == null && directionToPoint != Vector2.zero) //To do: Потом добавить проверку вижн системы
            {
                float angleToPoint = Mathf.Atan2(directionToPoint.y, directionToPoint.x) * Mathf.Rad2Deg + 90f;
                float pointRotation = Mathf.MoveTowardsAngle(rb2D.rotation, angleToPoint, 360f * Time.fixedDeltaTime); // 360f * коэф реакции
                rb2D.MoveRotation(pointRotation);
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
                    if (legsLineRenderer != null)
                    {
                        legsLineRenderer.positionCount = 0;
                    }
                }
            }
        }
        else
        {
            rb2D.linearVelocity = Vector2.zero;
        }

        if (rotateDirection is Vector2 rotateDir)
        {
            float angleRotation = Mathf.Atan2(rotateDir.y, rotateDir.x) * Mathf.Rad2Deg + 90f;
            float rotation = Mathf.MoveTowardsAngle(rb2D.rotation, angleRotation, 360f * Time.fixedDeltaTime); //360f - Коэф реакции 
            rb2D.MoveRotation(rotation);

            if (Mathf.Abs(Mathf.DeltaAngle(rotation, angleRotation)) < 1f) //To do: Потом добавить проверку вижн системы
            {
                rotateDirection = null;
                if (isRotating == false && bodyLineRenderer != null)
                {
                    bodyLineRenderer.positionCount = 0;
                }
            }
        }
    }
}
