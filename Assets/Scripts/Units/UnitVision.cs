using UnityEngine;

public class UnitVision : MonoBehaviour
{
    /*UnitVision:
    модуль обнаружения целей для юнитов игрока/противника.
    Основные механики:
    Режимы обнаружения (по приоритету):
    - Главный приоритет имеет радиус восприятия. Это не полноценный обзор а лишь зона вокруг бойца,
    в которой он может почуствовать противника со спины.
    - После идет FOV который имеет меньший приоритет в сравнении с радиусом восприятия, 
    но это уже полноценный обзор со всеми вытекающими
    - Липкость цели (Гистерезис):
    боец не дергается при смене целей, переключение на новую цель из FOV происходит только если она стала ближе как минимум в 2 раза.
    Это предотвращает бесконечное переключение между врагами на границе дистанции.
    - Валидация цели (IsTargetValid):
    Проверяет, что цель: жива, видна (стены не блокируют), в зоне досягаемости.
    Проверка выполняется каждый кадр (мгновеный сброс мертвой цели)
    */

    /*To do:
    Необходимо сделать лайнрендер который будет показывать что путь преградил союзный юнит,
    эта механика должна находиться в Vision а не в Weapon.
    */

    [Header("Настройки:")]
    [Tooltip("Поле зрения")]
    [SerializeField] private float fieldOfView = 90f;
    [Tooltip("Радиус обзора")]
    [SerializeField] private float fovRadius = 10f;
    [Tooltip("Радиус восприятия")]
    [SerializeField] private float perceptionRadius = 0.5f;
    [Tooltip("Интервал обновления")]
    [SerializeField] private float searchInterval = 0.2f;
    [Tooltip("Слой целей")]
    [SerializeField] private LayerMask targetMask;
    private float nextSearchTime;
    private Collider2D[] fovBuffer = new Collider2D[50];
    private Collider2D[] perceptionBuffer = new Collider2D[10];
    private enum DetectionZone { None, Perception, Fov }
    private ContactFilter2D targetFilter;
    private LayerMask wallLayer;
    private PauseManager pauseManager;
    public Transform CurrentTarget {get;private set;}
    private IHealth currentTargetHealth;

    

    void Awake()
    {
        targetFilter.SetLayerMask(targetMask);
        wallLayer = LayerMask.GetMask("Wall");
        nextSearchTime = Time.time;
    }

    void Start()
    {
        pauseManager = FindFirstObjectByType<PauseManager>(); if (pauseManager == null) Debug.LogWarning($"UnitVision: Обьект {name} компонент 'pauseManager' не найден!");
    }

    void Update()
    {
        if (pauseManager != null && pauseManager.IsPaused) return;

        if (CurrentTarget != null && !IsTargetValid(CurrentTarget))
        {
            SetTarget(null);
        }

        if (Time.time >= nextSearchTime)
        {   
            Transform perceptionTarget = ScanPerceptionCircle();
            if (perceptionTarget != null)
            {
                SetTarget(perceptionTarget);
                nextSearchTime = Time.time + searchInterval;
                return;
            }

            Transform fovTarget = ScanFieldOfView();
            if (fovTarget != null)
            {
                if (CurrentTarget == null)
                {
                    SetTarget(fovTarget);
                }
                else
                {
                    float distanceToCurrentTarget = Vector2.Distance(transform.position, CurrentTarget.position); 
                    float distanceToFovTarget = Vector2.Distance(transform.position, fovTarget.position);

                    if (distanceToFovTarget < distanceToCurrentTarget / 2)
                    {
                        SetTarget(fovTarget);
                    }
                }
            }
            nextSearchTime = Time.time + searchInterval;
        }
    }


    private void SetTarget(Transform newTarget)
    {
        CurrentTarget = newTarget;
        currentTargetHealth = newTarget != null && newTarget.TryGetComponent<IHealth>(out var health) ? health : null;
    }


    /*To do:
    В текущий момент используется система timeScale встроенная в Unity,
    но позже проект будет детерминирован для стабильности симуляции где уже будет использоваться своя система тиков
    */
    private bool IsTargetValid(Transform target)
    {
        if (target == null) return false;

        if (target == CurrentTarget && currentTargetHealth != null && !currentTargetHealth.IsAlive) return false;
        Vector2 directionToTarget = (target.position - transform.position).normalized;
        float distanceToTarget = Vector2.Distance(transform.position, target.position);
        if (GetZone(distanceToTarget, directionToTarget) == DetectionZone.None) return false;
        RaycastHit2D hitWallCollider = Physics2D.Raycast(transform.position, directionToTarget, distanceToTarget, wallLayer); 
        if (hitWallCollider.collider != null) return false;
        return true;
    }

    private DetectionZone GetZone(float distance, Vector2 direction)
    {
        if (distance <= perceptionRadius) return DetectionZone.Perception;
        if (distance <= fovRadius && Vector2.Angle(-transform.up, direction) <= fieldOfView / 2) return DetectionZone.Fov;
        return DetectionZone.None;
    }


    private Transform ScanPerceptionCircle()
    {
        return Scan(perceptionBuffer, perceptionRadius, DetectionZone.Perception);
    }

    private Transform ScanFieldOfView()
    {
        return Scan(fovBuffer, fovRadius, DetectionZone.Fov);
    }

    private Transform Scan(Collider2D[] buffer, float radius, DetectionZone requiredZone)
    {
        /*To do: 
        Лучше сделать 1 вызов скана с максимальным радиусом для уменьшения просчета физических обьектов 
        а потом проверять дистанцию малого круга
        */

        if (requiredZone == DetectionZone.None)
        {
            return null;
        }

        float nearestDistance = Mathf.Infinity;
        Transform newTarget = null;
        int hitCount = Physics2D.OverlapCircle(transform.position, radius, targetFilter, buffer);

        for (int i = 0; i < hitCount; i++)
        {
            Collider2D hitCollider = buffer[i];
            if (!hitCollider.TryGetComponent<IHealth>(out var health) || !health.IsAlive) continue;
            Vector2 directionToTarget = (hitCollider.transform.position - transform.position).normalized;
            float distanceToTarget = Vector2.Distance(transform.position, hitCollider.transform.position);
            if (GetZone(distanceToTarget, directionToTarget) != requiredZone) continue;
            RaycastHit2D hitWallCollider = Physics2D.Raycast(transform.position, directionToTarget, distanceToTarget, wallLayer);
            if (hitWallCollider.collider != null) continue;
            
            if (distanceToTarget < nearestDistance)
            {
                nearestDistance = distanceToTarget;
                newTarget = hitCollider.transform;
            }
        }
        return newTarget;
    }


    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, perceptionRadius);
        Gizmos.DrawWireSphere(transform.position, fovRadius);
        Vector3 leftBorder = Quaternion.Euler(0, 0, fieldOfView / 2) * -transform.up * fovRadius;
        Vector3 rightBorder = Quaternion.Euler(0, 0, -fieldOfView / 2) * -transform.up * fovRadius;
        Gizmos.DrawLine(transform.position, transform.position + leftBorder);
        Gizmos.DrawLine(transform.position, transform.position + rightBorder);
    }
}
