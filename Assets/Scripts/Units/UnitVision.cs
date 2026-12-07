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
    private ContactFilter2D targetFilter;
    private LayerMask wallLayer;
    private IHealth currentTargetHealth;
    public Transform CurrentTarget {get;private set;}

    

    void Awake()
    {
        targetFilter.SetLayerMask(targetMask);
        wallLayer = LayerMask.GetMask("Wall");
        nextSearchTime = Time.time;
    }

    void Update()
    {
        if (CurrentTarget != null && IsTargetValid(CurrentTarget) == false)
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
        currentTargetHealth = newTarget != null && newTarget.TryGetComponent<IHealth>(out var iAlive) ? iAlive : null;
    }


    /*To do:
    Обновление происходит даже на паузе в текущий момент используется система timeScale встроенная в Unity,
    но позже проект будет детерминирован для стабильности симуляции где уже будет использоваться своя система тиков
    */
    private bool IsTargetValid(Transform target)
    {
        if (target == null) return false;

        if (target == CurrentTarget && currentTargetHealth != null && !currentTargetHealth.IsAlive) return false;
        Vector2 directionToTarget = (target.position - transform.position).normalized;
        float distanceToTarget = Vector2.Distance(transform.position, target.position);
        bool inPerceptionCircle = distanceToTarget <= perceptionRadius;
        bool inFieldOfView = distanceToTarget <= fovRadius && Vector2.Angle(-transform.up, directionToTarget) <= fieldOfView / 2;
        if (inPerceptionCircle == false && inFieldOfView == false) return false;
        RaycastHit2D hitWallCollider = Physics2D.Raycast(transform.position, directionToTarget, distanceToTarget, wallLayer); 
        if (hitWallCollider.collider != null) return false;
        return true;
    }


    private Transform ScanPerceptionCircle()
    {
        return Scan(perceptionBuffer, perceptionRadius, checkFov: false);
    }

    private Transform ScanFieldOfView()
    {   
        return Scan(fovBuffer, fovRadius, checkFov: true);
    }

    private Transform Scan(Collider2D[] buffer, float radius, bool checkFov)
    {
        /*To do: 
        Лучше сделать 1 вызов скана с максимальным радиусом для уменьшения просчета физических обьектов 
        а потом проверять дистанцию малого круга
        */

        /*To do:
        Мерцание цели Scan мериет край (OverLapCirle), IsTargetValid мериет центр.
        Возможный фикс: ClosestPoint в обоих местах (+ кэш Collider2D в SetTarget).
        */

        float nearestDistance = Mathf.Infinity;
        Transform newTarget = null;
        int hitCount = Physics2D.OverlapCircle(transform.position, radius, targetFilter, buffer);

        for (int i = 0; i < hitCount; i++)
        {
            Collider2D hitCollider = buffer[i];
            if (!hitCollider.TryGetComponent<IHealth>(out var iAlive) || !iAlive.IsAlive) continue;
            Vector2 directionToTarget = (hitCollider.transform.position - transform.position).normalized;
            float distanceToTarget = Vector2.Distance(transform.position, hitCollider.transform.position);
            if (checkFov && Vector2.Angle(-transform.up, directionToTarget) > fieldOfView / 2) continue;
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
