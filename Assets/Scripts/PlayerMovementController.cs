using UnityEngine;

public class PlayerMovementController : MonoBehaviour
{   
    /*PlayerMovementController:
    
    */

    [Header("Настройки передвижения:")]
    [Tooltip("Скорость бега")]
    [SerializeField] private float runningSpeed = 1.5f;
    [Tooltip("Скорость ходьбы")]
    [SerializeField] private float walkingSpeed = 1f;
    private Rigidbody2D rb2D;



    // 1. Ссылка на InputService — кидаешь из инспектора
    [SerializeField] private InputService inputService;
    private bool hovered = false; //Test new code





    // 2. Подписка при включении объекта
    private void OnEnable()
    {
        inputService.hoverUnit += OnHoverUnit;
    }
    
    private void OnHoverUnit(GameObject unit)
    {   
        if (unit == gameObject && hovered == false)
        {   
            hovered = true;
            Debug.Log($"{name}: на меня навели");
        }
        else if (unit != gameObject && hovered == true)
        {
            hovered = false;
            Debug.Log($"{name}: с меня отвели");
        }

        // if (unit != gameObject) return;
        // Debug.Log($"{name}: на меня навели");
    }



    void Start()
    {
        
    }


    void Update()
    {
        
    }
}
