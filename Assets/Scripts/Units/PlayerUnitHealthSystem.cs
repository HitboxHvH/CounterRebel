using UnityEngine;

public class PlayerUnitHealthSystem : MonoBehaviour
{   
    /*PlayerUnitHealthSystem:
    .....
    */

    private float currentHealth;
    private float maxHealth = 100f;
    private bool isDead;

    private Animator animator;


    [Header("Настройки звука:")]
    [Tooltip("Звук получения урона")]
    [SerializeField] private AudioClip damageAudio; 
    [Tooltip("Звук смерти")]
    [SerializeField] private AudioClip deathAudio; 
    private AudioSource audioSource;



    void Start()
    {   
        currentHealth = maxHealth;
        animator = GetComponent<Animator>(); if (animator == null) Debug.LogWarning($"PlayerUnitHealthSystem: Обьект {name}, компонент 'Animator' не найден!");
        audioSource = GetComponent<AudioSource>(); if (audioSource == null) Debug.LogWarning($"PlayerUnitHealthSystem: Обьект {name}, компонент 'AudioSource' не найден!");
    }


    public void Damage(float enterDamage)
    {
        if (isDead == true) return;

        currentHealth -= enterDamage;
        audioSource.PlayOneShot(damageAudio);

        if (currentHealth <= 0)
        {
            Death();
            return;
        }
    }


    private void Death()
    {
        isDead = true;
        currentHealth = 0;
        animator.SetBool("IsDead", true);
    }
}
