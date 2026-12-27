using UnityEngine;

public class PlayerUnitWeapon : MonoBehaviour, ISuppressionCapable
{
    /*PlayerUnitWeapon:
    .....
    */

    /*To do:
    Вынести скрипт в 2 разные части. Первая часть с логикой она дает возможность себя читать.
    Вторая часть с визуалом она читает состояние логики(через интерфейс) и в зависимости от ее состояния отрисовывает необходимое.
    */

    [Header("Настройки стрельбы:")]
    [Tooltip("Точка выстрела")]
    [SerializeField] private Transform shotOrigin;
    private Vector2 shotDirection => -shotOrigin.up;
    [Tooltip("Максимальная дистанция выстрела")]
    [SerializeField] private float maxShotDistance = 6f;
    [Tooltip("Разброс оружия")]
    [SerializeField] private float weaponSpread = 5f;
    [Tooltip("Количество снарядов за один выстрел")]
    [SerializeField] private int projectilesPerShot = 1;
    [Tooltip("Урон снаряда")]
    [SerializeField] private int damagePerProjectile = 35;
    [Tooltip("Задержка между выстрелами")]
    [SerializeField] private float shotTime = 0.5f;
    private float shotTimer;
    private PauseManager pauseManager;
    private UnitVision unitVision;
    private LayerMask shotLayer;
    private RaycastHit2D weaponRaycast;
    private IRotatable externalRotationTarget;
    private bool isShooting;
    private bool isSupressing;
    public bool IsSupressing => isSupressing; //Test


    [Header("Настройки перезарядки:")]
    [Tooltip("Размер магазина")]
    [SerializeField] private int magazineSize = 12;
    private int ammoInMagazine;
    [Tooltip("Время полной перезарядки")]
    [SerializeField] private float fullReloadTime = 3f;
    [Tooltip("Время тактической перезарядки")]
    [SerializeField] private float tacticalReloadTime = 2.2f;
    private float reloadTimer;
    private bool isReloadBuffered = false;
    private bool isReloading = false;


    [Header("Настройки отображения:")]
    [Tooltip("Префаб вспышки от выстрела")]
    [SerializeField] private GameObject flashShotPrefab;
    [Tooltip("Префаб сбрасываемой гильзы")]
    [SerializeField] private GameObject dropSpentCasingPrefab;
    [Tooltip("Префаб сбрасываемого магазина")]
    [SerializeField] private GameObject dropMagazinePrefab;
    private LineRenderer weaponLineRenderer; //To do: Пока выполняет функцию лайнрендера вижн системы
    

    [Header("Настройки звука:")]
    [Tooltip("Звук выстрела")]
    [SerializeField] private AudioClip shotAudio; 
    [Tooltip("Звук полной перезарядки")]
    [SerializeField] private AudioClip fullReloadAudio;
    [Tooltip("Звук тактической перезарядки")]
    [SerializeField] private AudioClip tacticalReloadAudio;
    private AudioSource audioSource;



    //To do: [Conditional] использовать для скрытия логов в проде перед тем как заливать в прод необходимо добавить
    void Awake()
    {
        unitVision = GetComponent<UnitVision>(); 
        if (unitVision == null)
        {
            Debug.LogError($"UnitWeapon: Обьект {name} компонент 'unitVision' не найден!");
            enabled = false;
            return;
        }

        ammoInMagazine = magazineSize + 1;
        shotLayer = LayerMask.GetMask("PlayerUnit", "EnemyUnit", "Wall");
        externalRotationTarget = GetComponent<IRotatable>(); if (externalRotationTarget == null) Debug.LogWarning($"UnitWeapon: Обьект {name} компонент 'externalRotationTarget' не найден!");
        
        if (shotOrigin == null)
        {
            Debug.LogError($"UnitWeapon: Обьект {name} обьект 'shotOrigin' не найден!");
            enabled = false;
            return;
        }
        weaponLineRenderer = shotOrigin.GetComponent<LineRenderer>(); if (weaponLineRenderer == null) Debug.LogWarning($"UnitWeapon: Обьект {name} компонент 'weaponLineRenderer' не найден!");  
        audioSource = GetComponent<AudioSource>(); if (audioSource == null) Debug.LogWarning($"UnitWeapon: Обьект {name} компонент 'audioSource' не найден!");
    }

    void Start()
    {
        pauseManager = FindFirstObjectByType<PauseManager>(); if (pauseManager == null) Debug.LogWarning($"UnitWeapon: Обьект {name} компонент 'pauseManager' не найден!");
    }

    void Update()
    {
        if (pauseManager != null && pauseManager.IsPaused) return;

        if (unitVision.CurrentTarget != null)
        {
            Vector2 directionToTarget = unitVision.CurrentTarget.position - transform.position;
            externalRotationTarget?.SetRotation(directionToTarget);
            weaponRaycast = Physics2D.Raycast(shotOrigin.position, shotDirection, maxShotDistance, shotLayer);
            
            if (weaponRaycast.collider != null && weaponRaycast.collider.CompareTag("Player"))
            {
                if (weaponLineRenderer.enabled == false) weaponLineRenderer.enabled = true;
                weaponLineRenderer.SetPosition(0, shotOrigin.position);
                weaponLineRenderer.SetPosition(1, weaponRaycast.point);
            }
            else
            {
                if (weaponLineRenderer.enabled == true) weaponLineRenderer.enabled = false; 
            }
        }
        else
        {
            //To do: Он не должен спамить но пока спамит пофиг (критично) (Скорее всего больше не понадобится этот метод)
            //externalRotationTarget?.ClearExternalRotation();
            weaponRaycast = default;
            if (weaponLineRenderer.enabled == true) weaponLineRenderer.enabled = false;
        }


        if (shotTimer > 0) shotTimer -= Time.deltaTime;
        if (isShooting && shotTimer <= 0) isShooting = false;
        if (reloadTimer > 0) reloadTimer -= Time.deltaTime;
        if (isReloading && reloadTimer <= 0) isReloading = false;

        if (ammoInMagazine > 0)
        {
            if (isShooting == false && isReloading == false && weaponRaycast.collider != null && weaponRaycast.collider.CompareTag("Enemy") || isSupressing && isShooting == false && isReloading == false)
            {
                Shoot();
            }
        }
        else if (ammoInMagazine <= 0)
        {
            if (isShooting == false && isReloading == false)
            {
                /*To do:
                Сейчас поведение не соответсвует рефернсу необходимо сделать зарядку путь в конце а не в начале
                */
                Reload();
            }
        }

        //if (isReloadBuffered && isShooting == false && isReloading == false) Reload();
    }

    //Test new unstable code
    public void SetSuppression(bool value)
    {
        isSupressing = value;
    }

    private void Shoot()
    {
        isShooting = true;
        ammoInMagazine--;
        shotTimer = shotTime;

        for (int i = 0; i < projectilesPerShot; i++)
        {
            float spread = Random.Range(-weaponSpread / 2f, weaponSpread / 2f);
            Vector2 dirWithSpread = Quaternion.Euler(0, 0, spread) * shotDirection;
            RaycastHit2D shootHit = Physics2D.Raycast(shotOrigin.position, dirWithSpread, maxShotDistance, shotLayer);
        
            //To do: проверка тега это слой куда урон проходит если потом добавлять тим кил то ее нужно убрать
            if (shootHit.collider != null && shootHit.collider.CompareTag("Enemy") && shootHit.collider.TryGetComponent(out IDamageable target))
            {
                target.TakeDamage(damagePerProjectile, transform.position);
            }

            //To do: Здесь добавить трассер попадания
        }

        if (flashShotPrefab != null)
        {
            GameObject flashShotObject = Instantiate(flashShotPrefab, shotOrigin.position, shotOrigin.rotation);
            flashShotObject.transform.SetParent(shotOrigin);
            Destroy(flashShotObject, 0.1f);
        }

        DropSpentCasing();
        audioSource.PlayOneShot(shotAudio);
    }

    private void Reload()
    {
        /*To do:
        Добавить перезарядку но перезарядку такую чтобы при выстреле убирался патрон из патронника 
        а потом при след выстреле он докидывался и так по кругу и еще добавить возможность его отключить 
        из инспектора так как не все оружие имеет патронник
        */

        if (ammoInMagazine >= magazineSize + 1 || isReloading)
        {
            Debug.Log($"UnitWeapon: Боец {name} не может перезарядиться. Магазин полный или уже идет перезарядка.");
            return;
        }

        if (pauseManager != null && pauseManager.IsPaused)
        {   
            isReloadBuffered = true;
            Debug.Log($"UnitWeapon: Боец {name} не может перезарядиться во время паузы, его действие закешировано.");
            return;
        }
        else
        {
            if (isReloadBuffered) isReloadBuffered = false;
            isReloading = true;

            if (ammoInMagazine > 0)
            {
                ammoInMagazine = magazineSize + 1;
                reloadTimer = tacticalReloadTime;
                audioSource.PlayOneShot(tacticalReloadAudio);
            }
            else
            {
                ammoInMagazine = magazineSize;
                reloadTimer = fullReloadTime;
                audioSource.PlayOneShot(fullReloadAudio);
            }

            DropMagazine();
        }
    }


    private void DropSpentCasing() 
    {
        if (dropSpentCasingPrefab != null)
        {   
            Vector3 position = transform.position + Vector3.down * 1f;
            Quaternion randomRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
            Instantiate(dropSpentCasingPrefab, position, randomRotation);
        }
    }

    private void DropMagazine()
    {
        if (dropMagazinePrefab != null)
        {
            Vector3 position = transform.position + Vector3.down * 1f;
            Quaternion randomRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
            Instantiate(dropMagazinePrefab, position, randomRotation);
        }
    }
}
