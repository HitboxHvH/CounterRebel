using UnityEngine;

public class SpikeTrap : MonoBehaviour
{
    /*SpikeTrap:
    Тестовая ловушка. Наносит урон юниту, который находится в зоне.
    Нужна для проверки смерти юнита во время драга, клика и отпускания кнопки.
    */

    [Header("Настройки:")]
    [Tooltip("Урон за срабатывание (9999 = мгновенная смерть)")]
    [SerializeField] private int damage = 9999;
    [Tooltip("Слой целей")]
    [SerializeField] private LayerMask targetMask;
    [Tooltip("Интервал между ударами по одному юниту (сек)")]
    [SerializeField] private float damageInterval = 0.5f;
    private float nextDamageTime;



    void Reset()
    {
        // при добавлении компонента сразу делаем коллайдер триггером
        if (TryGetComponent(out Collider2D col)) col.isTrigger = true;
    }


    void OnTriggerStay2D(Collider2D other)
    {
        if (((1 << other.gameObject.layer) & targetMask) == 0) return;
        if (Time.time < nextDamageTime) return;

        if (other.TryGetComponent(out IDamageable damageable) && damageable.IsAlive)
        {
            damageable.TakeDamage(damage, transform.position);
            nextDamageTime = Time.time + damageInterval;
            Debug.Log($"SpikeTrap: {other.name} получил {damage} урона.");
        }
    }
}