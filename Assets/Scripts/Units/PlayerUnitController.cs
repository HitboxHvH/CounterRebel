using System.Collections.Generic;
using UnityEngine.Animations;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class PlayerUnitController : MonoBehaviour, IUnitControllable, IRotatable, IDeathCleanup, IPathClearable
{   
    /*PlayerUnitController:
    
    */

    //To do: Необходимо разделить скрипт на визуальную часть и логическую часть
    //To do: Позже стоит добавить систему выносливости чтобы игрок не мог обузить механику перебежки
    /*To do(Критично): 
    Необходимо отображать перебежку пути отдельным цветом/текстурой чтобы игрок мог понять что механика работает 
    но реализовать это через базовый LineRenderer скорее всего нельзя или на грани возможности его функционала так что
    для этого придется написать свой LineRenderer.
    */

    [Header("Настройки передвижения:")]
    [Tooltip("Скорость ходьбы")]
    [SerializeField] private float walkingSpeed = 1f;
    [Tooltip("Скорость бега")]
    [SerializeField] private float runningSpeed = 1.5f;
    private Rigidbody2D rb2D;
    private bool isStopped;


    [Header("Настройки планирования пути:")]
    [Tooltip("Минимальная дистанция между точками")]
    [SerializeField] private float minPointDistance = 0.05f;
    [Tooltip("Минимальная дистанция от стены")]
    [SerializeField] private float minWallDistance = 0.125f;
    [Tooltip("Максимальное кол-во точек пути")]
    [SerializeField] private int maxPathPoints = 500;
    private List<PathPoint> pathPoints = new List<PathPoint>();
    private int currentPointIndex;
    private LayerMask pathBlockLayer;
    private Vector2? manualRotateDirection;
    private Vector2? requestedRotateDirection;
    private Vector2? suppressionRotateDirection;
    private IHealth health;
    private bool isPathSet;
    private bool isRotating;
    public bool IsControllable => health != null && health.IsAlive;


    [Header("Настройки отображения:")]
    private LineRenderer legsLineRenderer;
    private LineRenderer bodyLineRenderer;
    private Animator legsAnimator;
    private SpriteRenderer stopRenderer;
    private SpriteRenderer hoverRenderer;
    private RotationConstraint constraint;
    private int lastPathPointsCount;
    private int lastDrawnPointIndex;
    private bool isHovered;


    /*To do:
    Стоит сделать массив звуков ходьбы и бега чтобы звук не приедался
    */
    [Header("Настройки звука:")]
    [Tooltip("Звук бега")]
    [SerializeField] private AudioClip runningSound;
    [Tooltip("Звук ходьбы")]
    [SerializeField] private AudioClip walkingSound;
    private AudioSource legsAudioSource;



    void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();
        pathBlockLayer = LayerMask.GetMask("Wall", "Obstacle");
        bodyLineRenderer = GetComponent<LineRenderer>(); if (bodyLineRenderer == null) Debug.LogWarning($"PlayerUnitController: Обьект {name}, компонент 'BodyLineRenderer' не найден!");

        Transform legsTransform = transform.Find("Legs");
        if (legsTransform == null)
        {
            Debug.LogWarning($"PlayerUnitController: Обьект {name}, дочерний обьект 'Legs' не найден!");
        }
        else
        {
            legsLineRenderer = legsTransform.GetComponent<LineRenderer>(); if (legsLineRenderer == null) Debug.LogWarning($"PlayerUnitController: Обьект {name}, компонент 'LegsLineRenderer' не найден!");
            legsAnimator = legsTransform.GetComponent<Animator>(); if (legsAnimator == null) Debug.LogError($"PlayerUnitController: Обьект {name}, компонент 'LegsAnimator' не найден!"); 
            legsAudioSource = legsTransform.GetComponent<AudioSource>();
            if (legsAudioSource == null)
            {
                Debug.LogWarning($"PlayerUnitController: Обьект {name}, компонент 'LegsAudioSource' не найден!");
            }
            else
            {
                legsAudioSource.clip = walkingSound;
            }
        }

        health = GetComponent<IHealth>(); if (health == null) Debug.LogError($"PlayerUnitController: Обьект {name}, компонент 'health' не найден!");

        Transform constraintTransform = transform.Find("RotationConstraint");
        if (constraintTransform == null)
        {
            Debug.LogWarning($"PlayerUnitController: Обьект {name}, дочерний обьект 'RotationConstraint' не найден!");
        }
        else
        {   
            hoverRenderer = constraintTransform.Find("HoverIndicator").GetComponent<SpriteRenderer>(); if (hoverRenderer == null) Debug.LogWarning($"PlayerUnitController: Обьект {name}, компонент 'hoverRenderer' не найден!");
            stopRenderer = constraintTransform.Find("StopIndicator").GetComponent<SpriteRenderer>(); if (stopRenderer == null) Debug.LogWarning($"PlayerUnitController: Обьект {name}, компонент 'stopRenderer' не найден!");
            constraint = constraintTransform.GetComponent<RotationConstraint>(); if (constraint == null) Debug.LogWarning($"PlayerUnitController: Обьект {name}, компонент 'constraint' не найден!");
        }
    }


    public void OnPrimaryDragStarted(PathMode pathMode)
    {
        pathPoints.Clear();
        pathPoints.Add(new PathPoint {Position = transform.position, Mode = pathMode});
        currentPointIndex = 0;
        ResumeMovement();
    }

    public void OnPrimaryDragUpdated(Vector2 pointerPosition, PathMode pathMode)
    {
        Vector2 lastPoint = pathPoints.Count > 0 ? pathPoints[pathPoints.Count - 1].Position : rb2D.position;
        Vector2 dirToPointerPosition = (pointerPosition - lastPoint).normalized;
        float distToPointerPosition = Vector2.Distance(lastPoint, pointerPosition);
        RaycastHit2D wallBetween = Physics2D.Raycast(lastPoint, dirToPointerPosition, distToPointerPosition, pathBlockLayer);
        Collider2D nearWall = Physics2D.OverlapCircle(pointerPosition, minWallDistance, pathBlockLayer);

        if (wallBetween.collider == null && nearWall == null && pathPoints.Count < maxPathPoints)
        {
            if (distToPointerPosition > minPointDistance)
            {
                isPathSet = true;
                pathPoints.Add(new PathPoint {Position = pointerPosition, Mode = pathMode});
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


    public void OnSecondaryDragStarted(Vector2 pointerPosition, RotateMode rotateMode)
    {
        //To do: мб стоит сразу рисовать по настоящему вектору а не по поинтер позитион по аналогии с апдейт методом
        isRotating = true;
        if (bodyLineRenderer == null) return;
        bodyLineRenderer.positionCount = 2;
        bodyLineRenderer.SetPosition(0, transform.position);
        bodyLineRenderer.SetPosition(1, pointerPosition);
        //To do: Сейчас временно цвет потом лучше текстуру менять
        Color rotateColor = rotateMode switch
        {
            RotateMode.Manual => Color.green,
            RotateMode.Suppression => Color.orange,
            _ => Color.clear
        };
        bodyLineRenderer.startColor = rotateColor;
        bodyLineRenderer.endColor = rotateColor;
    }

    public void OnSecondaryDragUpdated(Vector2 pointerPosition, RotateMode rotateMode)
    {
        //To do: Есть баг когда задал поворот подавления лайнрендер не обновляется после
        /*To do(Не баг): 
        есть идея сделать чтобы огонь на подавление делался по мировым координатам а не по локальным 
        чтобы боец вне зависимости от движения стрелял туда же куда и был направлен огонь на подавление
        */
        Vector2 rawDir = pointerPosition - (Vector2)transform.position;

        switch (rotateMode)
        {
            case RotateMode.Manual:
                manualRotateDirection = rawDir;
                suppressionRotateDirection = null;
                break;

            case RotateMode.Suppression:
                suppressionRotateDirection = rawDir;
                manualRotateDirection = null;
                break;

            default:
                return;
        }
        
        if (bodyLineRenderer == null) return;
        bodyLineRenderer.SetPosition(0, transform.position);
        bodyLineRenderer.SetPosition(1, transform.position + (Vector3)rawDir);

        //To do: Сейчас временно цвет потом лучше текстуру менять
        Color rotateColor = rotateMode switch
        {
            RotateMode.Manual => Color.green,
            RotateMode.Suppression => Color.orange,
            _ => Color.clear
        };
        bodyLineRenderer.startColor = rotateColor;
        bodyLineRenderer.endColor = rotateColor;
    }

    public void OnSecondaryDragEnded()
    {
        isRotating = false;
        Vector2 normalizedDir;
        RotateMode rotateMode;

        if (manualRotateDirection is Vector2 rawManual)
        {
            normalizedDir = rawManual.normalized;
            manualRotateDirection = normalizedDir;
            rotateMode = RotateMode.Manual;
        }
        else if (suppressionRotateDirection is Vector2 rawSuppression)
        {
            normalizedDir = rawSuppression.normalized;
            suppressionRotateDirection = normalizedDir;
            rotateMode = RotateMode.Suppression;
        }
        else
        {
            if (bodyLineRenderer != null) bodyLineRenderer.positionCount = 0;
            return;
        }

        if (bodyLineRenderer == null) return;
        bodyLineRenderer.SetPosition(0, transform.position);
        bodyLineRenderer.SetPosition(1, transform.position + (Vector3)normalizedDir);
        //To do: Сейчас временно цвет потом лучше текстуру менять
        Color rotateColor = rotateMode switch
        {
            RotateMode.Manual => Color.green,
            RotateMode.Suppression => Color.orange,
            _ => Color.clear
        };
        bodyLineRenderer.startColor = rotateColor;
        bodyLineRenderer.endColor = rotateColor;
    }

    public void OnSecondaryClicked()
    {
        //To do: Добавить обработку метода вызова UI 
    }


    public void ShowHover()
    {   
        isHovered = true;
        if (hoverRenderer == null || constraint == null) return;
        hoverRenderer.enabled = true;
        ConstraintUpdate();
    }

    public void HideHover()
    {   
        isHovered = false;
        if (hoverRenderer == null || constraint == null) return;
        hoverRenderer.enabled = false;
        ConstraintUpdate();
    }

    public void SetRotation(Vector2 rotateDirection) => requestedRotateDirection = rotateDirection;


    void LateUpdate()
    {
        UpdateMovementFeedback();
        UpdatePathVisual();
        UpdateRotateVisual();
    }

    private void UpdateMovementFeedback()
    {
        /*To do:
        Сейчас играет анимация ходьбы и звук ходьбы,
        позже стоит добавить анимацию бега и звук бега
        */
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
                    legsLineRenderer.SetPosition(i, pathPoints[currentPointIndex + i - 1].Position);
                }
                lastPathPointsCount = pointsToDraw;
                lastDrawnPointIndex = currentPointIndex;
            }

            legsLineRenderer.SetPosition(0, transform.position);
        }
    }

    private void UpdateRotateVisual()
    {
        if (bodyLineRenderer == null) return;
        //To do: Есть идея сразу рисовать в лейтапдейт а математику оставить в методах

        //To do: Временная затычка
        if (!isRotating)
        {
            if (manualRotateDirection is Vector2 manualDir)
            {
                bodyLineRenderer.SetPosition(0, transform.position);
                bodyLineRenderer.SetPosition(1, transform.position + (Vector3)manualDir);
            }
            else if (suppressionRotateDirection is Vector2 suppressionDir)
            {
                bodyLineRenderer.SetPosition(0, transform.position);
                bodyLineRenderer.SetPosition(1, transform.position + (Vector3)suppressionDir);
            }
        }
    }


    private void StopMovement()
    {
        isStopped = true;
        rb2D.linearVelocity = Vector2.zero;
        ToggleStopIndicator();
    }

    private void ResumeMovement()
    { 
        isStopped = false;
        ToggleStopIndicator();
    }

    private void ToggleStopIndicator()
    {   
        if (stopRenderer == null || constraint == null) return;
        stopRenderer.enabled = isStopped;
        ConstraintUpdate();
    }

    private void ConstraintUpdate()
    {
        constraint.enabled = isHovered || isStopped;
    }


    public void ClearPathPoints()
    {
        isStopped = false;
        isPathSet = false;
        isRotating = false;
        pathPoints.Clear();
        manualRotateDirection = null;
        requestedRotateDirection = null;
        suppressionRotateDirection = null;
        if (legsLineRenderer != null) legsLineRenderer.positionCount = 0;
        if (bodyLineRenderer != null) bodyLineRenderer.positionCount = 0;
        ToggleStopIndicator();
    }

    public void DisableComponents()
    {
        GetComponent<Collider2D>().enabled = false;
        rb2D.simulated = false;
        if (TryGetComponent(out PlayerUnitWeapon playerUnitWeapon)) playerUnitWeapon.enabled = false;
        if (TryGetComponent(out UnitVision unitVision)) unitVision.enabled = false;
        foreach (Transform child in transform) child.gameObject.SetActive(false);
        if (TryGetComponent(out SpriteRenderer spriteRenderer)) spriteRenderer.sortingOrder = 1;
        if (legsAudioSource != null) legsAudioSource.enabled = false;
        enabled = false;
    }
    

    void FixedUpdate()
    {
        Vector2 pathDirection = Vector2.zero;

        if (isPathSet && !isStopped && currentPointIndex < pathPoints.Count)
        {   
            //To do: Сделать плавный переход из ходьбы в бег чтобы это выглядило более естественно
            PathPoint current = pathPoints[currentPointIndex];
            Vector2 currentPoint = current.Position;
            Vector2 directionToPoint = (currentPoint - rb2D.position).normalized;
            pathDirection = directionToPoint;

            float speed = current.Mode == PathMode.Sprint ? runningSpeed : walkingSpeed;
            rb2D.linearVelocity = directionToPoint * speed;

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
        else if (rb2D.linearVelocity != Vector2.zero)
        {
            rb2D.linearVelocity = Vector2.zero;
        }

        if (manualRotateDirection is Vector2 manualRotateDir)
        {
            /*To do:
            Есть баг когда ведешь ручное управление поворотом и на краю зоны видимости виден вражеский юнит он должен доворачивать прицел
            но при этом если сделать железный моментальный переход на юнита в зоне видимости ручной поворот перестает быть в приоритете 
            по идее это можно решить таймером чтобы он не моментально переключался на юнита (но не факт это предположение).
            */

            float angleRotation = Mathf.Atan2(manualRotateDir.y, manualRotateDir.x) * Mathf.Rad2Deg + 90f;
            float rotation = Mathf.MoveTowardsAngle(rb2D.rotation, angleRotation, 360f * Time.fixedDeltaTime); //360f - Коэф реакции 
            rb2D.MoveRotation(rotation);

            if (Mathf.Abs(Mathf.DeltaAngle(rotation, angleRotation)) < 1f) //To do: Потом добавить проверку вижн системы
            {
                manualRotateDirection = null;
                if (isRotating == false && bodyLineRenderer != null)
                {
                    bodyLineRenderer.positionCount = 0;
                }
            }
        }
        else if (requestedRotateDirection is Vector2 requestedRotateDir)
        {
            float angleRotation = Mathf.Atan2(requestedRotateDir.y, requestedRotateDir.x) * Mathf.Rad2Deg + 90f;
            float rotation = Mathf.MoveTowardsAngle(rb2D.rotation, angleRotation, 360f * Time.fixedDeltaTime); //360f - Коэф реакции 
            rb2D.MoveRotation(rotation);

            if (Mathf.Abs(Mathf.DeltaAngle(rotation, angleRotation)) < 1f)
            {
                requestedRotateDirection = null;
            }
        }
        else if (suppressionRotateDirection is Vector2 suppressionDir)
        {
            float angleRotation = Mathf.Atan2(suppressionDir.y, suppressionDir.x) * Mathf.Rad2Deg + 90f;
            float rotation = Mathf.MoveTowardsAngle(rb2D.rotation, angleRotation, 360f * Time.fixedDeltaTime);
            rb2D.MoveRotation(rotation);
        }
        else if (pathDirection != Vector2.zero)
        {    
            float angleToPoint = Mathf.Atan2(pathDirection.y, pathDirection.x) * Mathf.Rad2Deg + 90f;
            float pointRotation = Mathf.MoveTowardsAngle(rb2D.rotation, angleToPoint, 360f * Time.fixedDeltaTime); // 360f * коэф реакции
            rb2D.MoveRotation(pointRotation); 
        }
    }
}
