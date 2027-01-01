
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class PlayerUnitLogic : MonoBehaviour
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
    public bool IsControllable => health != null && health.IsAlive;


    [Header("Настройки планирования пути:")]
    [Tooltip("Минимальная дистанция между точками")]
    [SerializeField] private float minPointDistance = 0.05f;
    [Tooltip("Минимальная дистанция от стены")]
    [SerializeField] private float minWallDistance = 0.125f;
    [Tooltip("Максимальное кол-во точек пути")]
    [SerializeField] private int maxPathPoints = 500;
    //To do: Добавить в структуру PathPoints поворот и при движении на каждой точке считывать данные поворота и обрабатывать их
    private List<PathPoint> pathPoints = new List<PathPoint>();
    private int currentPointIndex;
    private LayerMask pathBlockLayer;
    private bool isPathSet;


    [Header("Настройки планирования поворота")]
    [Tooltip("Скорость поворота")]
    [SerializeField] private float rotationSpeed = 360f;
    private Vector2? manualRotateDirection;
    private Vector2? requestedRotateDirection;
    private Vector2? suppressionRotateDirection;

    private ISuppressionCapable unitWeapon;

    private UnitVision unitVision; //Test new unstable code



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

    private void StopMovement()
    {
        isStopped = true;
        rb2D.linearVelocity = Vector2.zero;
        //ToggleStopIndicator();
    }

    private void ResumeMovement()
    { 
        isStopped = false;
        //ToggleStopIndicator();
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


    // public void ShowHover()
    // {   
    //     isHovered = true;
    //     if (hoverRenderer == null || constraint == null) return;
    //     hoverRenderer.enabled = true;
    //     ConstraintUpdate();
    // }

    // public void HideHover()
    // {   
    //     isHovered = false;
    //     if (hoverRenderer == null || constraint == null) return;
    //     hoverRenderer.enabled = false;
    //     ConstraintUpdate();
    // }

}
