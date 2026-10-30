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


    public void SetHovered(bool value)
    {
        hovered = value;
        Debug.Log($"{name}/{hovered}: {(value ? "на меня навели" : "с меня отвели")}");
    }


    public void OnPrimaryClicked()
    {
        Debug.Log($"PlayerMovementController: OnPrimaryClicked: {name}: клик.");
    }
    
    public void OnPrimaryDragStarted(Vector2 startPosition)
    {
        Debug.Log($"PlayerMovementController: OnPrimaryDragStarted: {name}: драг начался в {startPosition}.");
    }

    public void OnPrimaryDragUpdated(Vector2 mousePosition)
    {
        Debug.Log($"PlayerMovementController: OnPrimaryDragUpdated: {name}: драг обновлён, мышь в {mousePosition}.");
    }

    public void OnPrimaryDragEnded(Vector2 endPosition)
    {
        Debug.Log($"PlayerMovementController: OnPrimaryDragEnded: {name}: драг закончен в {endPosition}.");
    }



    public void OnSecondaryClicked()
    {
        Debug.Log($"PlayerMovementController: OnSecondaryClicked: {name}: клик.");
    }

    public void OnSecondaryDragStarted(Vector2 startPosition)
    {
        Debug.Log($"PlayerMovementController: OnSecondaryDragStarted: {name}: драг начался в {startPosition}.");
    }

    public void OnSecondaryDragUpdated(Vector2 mousePosition)
    {
        Debug.Log($"PlayerMovementController: OnSecondaryDragUpdated: {name}: драг обновлён, мышь в {mousePosition}.");
    }

    public void OnSecondaryDragEnded(Vector2 endPosition)
    {
        Debug.Log($"PlayerMovementController: OnSecondaryDragEnded: {name}: драг закончен в {endPosition}.");
    }
}
