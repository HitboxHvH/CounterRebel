using UnityEngine;

public class EnemyUnitHealth : MonoBehaviour, IDamageable
{
    /*EnemyUnitHealth:
    
    */

    private int currentHealth;
    private int maxHealth = 100;
    private bool isDead;
    public bool IsAlive => !isDead;


    private Animator animator;


    [Header("Настройки звука")]
    [Tooltip("Звук получения урона")]
    [SerializeField] private AudioClip damageSound;
    [Tooltip("Звук смерти")]
    [SerializeField] private AudioClip deathSound; 
    private AudioSource audioSource;



    void Start()
    {
        currentHealth = maxHealth;
        animator = GetComponent<Animator>(); if (animator == null) Debug.LogWarning($"EnemyUnitHealth: Обьект {name}, компонент 'Animator' не найден!");
        audioSource = GetComponent<AudioSource>(); if (audioSource == null) Debug.LogWarning($"EnemyUnitHealth: Обьект {name}, компонент 'AudioSource' не найден!");
    }


    public void TakeDamage(int damage, Vector2 attackerPosition)
    {
        if (isDead == true) return;

        currentHealth -= damage;
        audioSource?.PlayOneShot(damageSound);

        if (currentHealth <= 0)
        {
            Death();
        }
    }

    private void Death()
    {
        isDead = true;
        currentHealth = 0;
        GetComponent<Collider2D>().enabled = false;
        GetComponent<Rigidbody2D>().simulated = false;
        GetComponent<SpriteRenderer>().sortingOrder = 1;
        audioSource?.PlayOneShot(deathSound);
        animator?.SetBool("IsDead", true);
    }
}
