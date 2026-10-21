using UnityEngine;

public class PlayerMovementController : MonoBehaviour, IUnitInteractable
{   
    /*PlayerMovementController:
    
    */

    [Header("Настройки передвижения:")]
    [Tooltip("Скорость бега")]
    [SerializeField] private float runningSpeed = 1.5f;
    [Tooltip("Скорость ходьбы")]
    [SerializeField] private float walkingSpeed = 1f;
    private Rigidbody2D rb2D;



    private LineRenderer legsLineRenderer;


    [SerializeField] private bool hovered = false; //?



    void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();
        //legsLineRenderer = transform.Find("Legs").GetComponent<LineRenderer>();
    }


    void Update()
    {
        
    }


    public void SetHovered(bool value)
    {
        hovered = value;
        Debug.Log($"{name}/{hovered}: {(value ? "на меня навели" : "с меня отвели")}");
    }

    public void OnLeftClicked()
    {
        Debug.Log($"{name}: клик");
        //To do: Доделать
    }
    
    public void OnDragStarted(Vector2 startPos)
    {
        Debug.Log($"{name}: драг начался в {startPos}");
        //To do: Доделать
    }

    public void OnDragUpdated(Vector2 mousePos)
    {   
        Debug.Log($"{name}: драг обновлён, мышь в {mousePos}");
        //To do: Доделать
    }

    public void OnDragEnded()
    {   
        Debug.Log($"{name}: драг закончен");
        //To do: Доделать
    }
}
