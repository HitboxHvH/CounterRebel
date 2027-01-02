
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class PlayerUnitController : MonoBehaviour, IUnitControllable, IRotatable, IUnitState, IDeathCleanup, IPathClearable
{
    /*PlayerUnitController:
    
    */

    [Header("Настройки передвижения:")]
    [Tooltip("Скорость ходьбы")]
    [SerializeField] private float walkingSpeed = 1f;
    [Tooltip("Скорость бега")]
    [SerializeField] private float runningSpeed = 1.5f;
    private Rigidbody2D rb2D;
    private IHealth health;
    private bool isStopped;
    public bool IsStopped => isStopped;
    public bool IsMoving => rb2D.linearVelocity.magnitude > 0.1f;
    public bool IsControllable => health != null && health.IsAlive;


    [Header("Настройки планирования пути:")]
    [Tooltip("Минимальная дистанция между точками")]
    [SerializeField] private float minPointDistance = 0.05f;
    [Tooltip("Минимальная дистанция от стены")]
    [SerializeField] private float minWallDistance = 0.125f;
    [Tooltip("Максимальное кол-во точек пути")]
    [SerializeField] private int maxPathPoints = 500;
    private List<PathOrder> pathOrders = new List<PathOrder>();
    private int currentPointIndex;
    private LayerMask pathBlockLayer;
    private bool isPathSet;
    public IReadOnlyList<PathOrder> PathOrders => pathOrders;
    public int CurrentPointIndex => currentPointIndex;
    public bool IsPathSet => isPathSet;


    [Header("Настройки планирования поворота")]
    [Tooltip("Скорость поворота")]
    [SerializeField] private float rotationSpeed = 360f;
    private Vector2? manualRotateDirection;
    private Vector2? requestedRotateDirection;
    private Vector2? suppressionRotateDirection;
    private ISuppressionCapable unitWeapon;
    private UnitVision unitVision; //To do: Стоит убрать так как практически не используется
    public Vector2? ManualRotateDirection => manualRotateDirection;
    public Vector2? SuppressionRotateDirection => suppressionRotateDirection;



    void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();
        health = GetComponent<IHealth>(); if (health == null) Debug.LogError($"PlayerUnitController: Обьект {name}, компонент 'health' не найден!");
        pathBlockLayer = LayerMask.GetMask("Wall", "Obstacle");
        unitWeapon = GetComponent<ISuppressionCapable>(); if (unitWeapon == null) Debug.LogWarning($"PlayerUnitWeapon: Обьект {name}, компонент 'unitWeapon' не найден!");
        unitVision = GetComponent<UnitVision>(); if (unitVision == null) Debug.LogWarning($"PlayerUnitWeapon: Обьект {name}, компонент 'unitVision' не найден!");
    }



    public void OnPrimaryDragStarted(PathMode pathMode)
    {
        pathOrders.Clear();
        pathOrders.Add(new PathOrder {Position = transform.position, Mode = pathMode});
        currentPointIndex = 0;
        ResumeMovement();
    }

    public void OnPrimaryDragUpdated(Vector2 pointerPosition, PathMode pathMode)
    {
        Vector2 lastPoint = pathOrders.Count > 0 ? pathOrders[pathOrders.Count - 1].Position : rb2D.position;
        Vector2 dirToPointerPosition = (pointerPosition - lastPoint).normalized;
        float distToPointerPosition = Vector2.Distance(lastPoint, pointerPosition);
        RaycastHit2D wallBetween = Physics2D.Raycast(lastPoint, dirToPointerPosition, distToPointerPosition, pathBlockLayer);
        Collider2D nearWall = Physics2D.OverlapCircle(pointerPosition, minWallDistance, pathBlockLayer);

        if (wallBetween.collider == null && nearWall == null && pathOrders.Count < maxPathPoints)
        {
            if (distToPointerPosition > minPointDistance)
            {
                isPathSet = true;
                pathOrders.Add(new PathOrder {Position = pointerPosition, Mode = pathMode});
            }
        }
    }

    public void OnPrimaryDragEnded()
    {
        isPathSet = pathOrders.Count > 0;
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

    private void StopMovement()
    {
        isStopped = true;
        rb2D.linearVelocity = Vector2.zero;
    }

    private void ResumeMovement()
    { 
        isStopped = false;
    }


    public void OnSecondaryDragStarted(Vector2 pointerPosition, RotateMode rotateMode)
    {
        Vector2 rawDir = pointerPosition - (Vector2)transform.position;
        TryApplyRotateDirection(rawDir, rotateMode);
    }

    public void OnSecondaryDragUpdated(Vector2 pointerPosition, RotateMode rotateMode)
    {
        /*To do(Не баг): 
        есть идея сделать чтобы огонь на подавление делался по мировым координатам а не по локальным 
        чтобы боец вне зависимости от движения стрелял туда же куда и был направлен огонь на подавление
        */
        Vector2 rawDir = pointerPosition - (Vector2)transform.position;
        TryApplyRotateDirection(rawDir, rotateMode);
    }

    private bool TryApplyRotateDirection(Vector2 rawDir, RotateMode rotateMode)
    {
        switch (rotateMode)
        {
            case RotateMode.Manual:
                manualRotateDirection = rawDir;
                suppressionRotateDirection = null;
                if (unitWeapon != null && unitWeapon.IsSupressing) unitWeapon.SetSuppression(false);
                return true;

            case RotateMode.Suppression:
                suppressionRotateDirection = rawDir;
                manualRotateDirection = null;
                return true;

            default:
                Debug.LogWarning($"PlayerUnitController: Неизвестный RotateMode '{rotateMode}' в TryApplyRotateDirection.");
                return false;
        }
    }

    public void OnSecondaryDragEnded()
    {
        if (manualRotateDirection is Vector2 rawManual)
        {
            manualRotateDirection = rawManual.normalized;
        }
        else if (suppressionRotateDirection is Vector2 rawSuppression)
        {
            suppressionRotateDirection = rawSuppression.normalized;
            if (unitWeapon != null) unitWeapon.SetSuppression(true);
        }
    }

    public void SetRotation(Vector2 rotateDirection) => requestedRotateDirection = rotateDirection;

    public void OnSecondaryClicked()
    {
        //To do: Добавить обработку метода вызова UI 
    }


    public void ClearPathPoints() //ClearPathOrders
    {
        isStopped = false;
        isPathSet = false;
        pathOrders.Clear();
        manualRotateDirection = null;
        requestedRotateDirection = null;
        suppressionRotateDirection = null;
        if (unitWeapon != null) unitWeapon.SetSuppression(false);
    }

    public void DisableComponents()
    {
        //To do: Переработать этот метод
        GetComponent<Collider2D>().enabled = false;
        rb2D.simulated = false;
        if (TryGetComponent(out PlayerUnitWeapon playerUnitWeapon)) playerUnitWeapon.enabled = false;
        if (TryGetComponent(out UnitVision unitVision)) unitVision.enabled = false;
        foreach (Transform child in transform) child.gameObject.SetActive(false);
        if (TryGetComponent(out SpriteRenderer spriteRenderer)) spriteRenderer.sortingOrder = 1;
        //if (legsAudioSource != null) legsAudioSource.enabled = false;
    }


    void FixedUpdate()
    {
        Vector2 pathDirection = Vector2.zero;

        if (isPathSet && !isStopped && currentPointIndex < pathOrders.Count)
        {   
            //To do: Сделать плавный переход из ходьбы в бег чтобы это выглядило более естественно
            PathOrder current = pathOrders[currentPointIndex];
            Vector2 currentPoint = current.Position;
            Vector2 directionToPoint = (currentPoint - rb2D.position).normalized;
            pathDirection = directionToPoint;

            float speed = current.Mode == PathMode.Sprint ? runningSpeed : walkingSpeed;
            rb2D.linearVelocity = directionToPoint * speed;

            if (Vector2.Distance(rb2D.position, currentPoint) < 0.1f)
            {
                currentPointIndex++;
                if (currentPointIndex >= pathOrders.Count)
                {
                    //To do: При достижении конца пусти сбрасывать повороты всех видов
                    isPathSet = false;
                    rb2D.linearVelocity = Vector2.zero;
                    pathOrders.Clear();
                    currentPointIndex = 0;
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
            float rotation = Mathf.MoveTowardsAngle(rb2D.rotation, angleRotation, rotationSpeed * Time.fixedDeltaTime);
            rb2D.MoveRotation(rotation);

            if (Mathf.Abs(Mathf.DeltaAngle(rotation, angleRotation)) < 1f) //To do: Потом добавить проверку вижн системы
            {
                manualRotateDirection = null;
            }
        }
        else if (requestedRotateDirection is Vector2 requestedRotateDir)
        {
            float angleRotation = Mathf.Atan2(requestedRotateDir.y, requestedRotateDir.x) * Mathf.Rad2Deg + 90f;
            float rotation = Mathf.MoveTowardsAngle(rb2D.rotation, angleRotation, rotationSpeed * Time.fixedDeltaTime); 
            rb2D.MoveRotation(rotation);

            //To do: При довороте до конца мы не должны удалять вектор
            if (Mathf.Abs(Mathf.DeltaAngle(rotation, angleRotation)) < 1f)
            {
                requestedRotateDirection = null;
            }
        }
        else if (suppressionRotateDirection is Vector2 suppressionDir)
        {
            float angleRotation = Mathf.Atan2(suppressionDir.y, suppressionDir.x) * Mathf.Rad2Deg + 90f;
            float rotation = Mathf.MoveTowardsAngle(rb2D.rotation, angleRotation, rotationSpeed * Time.fixedDeltaTime);
            rb2D.MoveRotation(rotation);
        }
        else if (pathDirection != Vector2.zero)
        {    
            float angleToPoint = Mathf.Atan2(pathDirection.y, pathDirection.x) * Mathf.Rad2Deg + 90f;
            float pointRotation = Mathf.MoveTowardsAngle(rb2D.rotation, angleToPoint, rotationSpeed * Time.fixedDeltaTime);
            rb2D.MoveRotation(pointRotation); 
        }
    }
}
