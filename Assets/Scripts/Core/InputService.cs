using UnityEngine.InputSystem;
using UnityEngine;

public class InputService : MonoBehaviour
{   
    /*InputService:
    Сервис отвечает за обработку ввода с устройств ввода
    передает ввод через интерфейс IUnitControllable
    */

    [Header("Ссылки:")]
    [Tooltip("Ссылка на контроллер камеры")]
    [SerializeField] private CameraController cameraController;
    [Tooltip("Ссылка на менеджер паузы")]
    [SerializeField] private PauseManager pauseManager;


    private Camera cam;
    private Vector2 pointerPosition;
    private LayerMask playerUnitMask;
    private IUnitControllable hoveredUnit;
    //To do: Позже можно обращаться не в IDamageable а напрямую получать isAlive и конвертировать в IsControllable(bool) внутри  IUnitControllable но это вариант не очень
    private Vector2 primaryPressPosition;
    private IUnitControllable primaryPressedUnit;
    private IDamageable primaryPressedDamageable;
    private IUnitControllable primaryDraggedUnit;
    private Vector2 secondaryPressPosition;
    private IUnitControllable secondaryPressedUnit;
    private IDamageable secondaryPressedDamageable;
    private IUnitControllable secondaryDraggedUnit;
    private float dragThreshold = 0.1f;
    private Vector2? grabWorldPoint; //To do: В идеал потом вынести в CameraController



    void Start()
    {
        cam = Camera.main; if (cam == null) Debug.LogError($"InputService: Компонент 'cam' не найден!");
        playerUnitMask = LayerMask.GetMask("PlayerUnit"); if (playerUnitMask == 0) Debug.LogError($"InputService: Слой 'playerUnitMask' не найден!");
    }


    void Update()
    {
        if (Mouse.current != null && cam != null)
        {
            pointerPosition = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            Collider2D unitHit = Physics2D.OverlapPoint(pointerPosition, playerUnitMask); //To do: Потом можно будет перейти на OverlapCircle для мобилок
            IUnitControllable newHoveredUnit = null;
            IDamageable newHoveredDamageable = null;
            if (unitHit != null)
            {
                unitHit.TryGetComponent(out newHoveredUnit);
                unitHit.TryGetComponent(out newHoveredDamageable);
                if (!newHoveredDamageable.IsAlive)
                {
                    newHoveredUnit = null;
                    newHoveredDamageable = null;
                }
            }

            HandlePrimaryAction(newHoveredUnit, newHoveredDamageable);
            HandleSecondaryAction(newHoveredUnit, newHoveredDamageable);
            HandleHover(newHoveredUnit);
            HandleCamera();
        }
        
        if (Keyboard.current != null)
        {
            HandlePause();   
        }
    }


    private void HandlePrimaryAction(IUnitControllable newHoveredUnit, IDamageable newHoveredDamageable)
    {
        if (secondaryDraggedUnit != null) return;

        if (Mouse.current.leftButton.wasPressedThisFrame && newHoveredUnit != null && newHoveredDamageable != null)
        {
            primaryPressPosition = pointerPosition;
            primaryPressedUnit = newHoveredUnit;
            primaryPressedDamageable = newHoveredDamageable;
        }

        if (Mouse.current.leftButton.isPressed && primaryPressedUnit != null)
        {
            if (primaryPressedDamageable.IsAlive)
            {
                if (primaryDraggedUnit == null && Vector2.Distance(pointerPosition, primaryPressPosition) > dragThreshold)
                {
                    primaryDraggedUnit = primaryPressedUnit;
                    primaryDraggedUnit.OnPrimaryDragStarted();
                    ClearSecondary();
                }
            
                if (primaryDraggedUnit != null)
                {
                    primaryDraggedUnit.OnPrimaryDragUpdated(pointerPosition);
                }
            }
            else
            {   
                ClearPrimary();
            }
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame && primaryPressedUnit != null)
        {   
            if (primaryPressedDamageable.IsAlive)
            {
                if (primaryDraggedUnit != null)
                {
                    primaryDraggedUnit.OnPrimaryDragEnded();
                }
                else
                {
                    primaryPressedUnit.OnPrimaryClicked();
                }
            }

            ClearPrimary();
        }
    }

    private void HandleSecondaryAction(IUnitControllable newHoveredUnit, IDamageable newHoveredDamageable)
    {
        if (primaryDraggedUnit != null) return;

        if (Mouse.current.rightButton.wasPressedThisFrame && newHoveredUnit != null && newHoveredDamageable != null)
        {   
            secondaryPressPosition = pointerPosition;
            secondaryPressedUnit = newHoveredUnit;
            secondaryPressedDamageable = newHoveredDamageable;
        }

        if (Mouse.current.rightButton.isPressed && secondaryPressedUnit != null)
        {   
            if (secondaryPressedDamageable.IsAlive)
            {
                if (secondaryDraggedUnit == null && Vector2.Distance(pointerPosition, secondaryPressPosition) > dragThreshold)
                {
                    secondaryDraggedUnit = secondaryPressedUnit;
                    secondaryDraggedUnit.OnSecondaryDragStarted(pointerPosition);
                    ClearPrimary();
                }

                if (secondaryDraggedUnit != null)
                {
                    secondaryDraggedUnit.OnSecondaryDragUpdated(pointerPosition);
                }
            }
            else
            {
                ClearSecondary();
            }
        }

        if (Mouse.current.rightButton.wasReleasedThisFrame && secondaryPressedUnit != null)
        {   
            if (secondaryPressedDamageable.IsAlive)
            {
                if (secondaryDraggedUnit != null)
                {
                    secondaryDraggedUnit.OnSecondaryDragEnded();
                }
                else
                {
                    secondaryPressedUnit.OnSecondaryClicked();
                }
            }

            ClearSecondary();
        }
    }

    private void HandleHover(IUnitControllable newHoveredUnit)
    {
        IUnitControllable desiredHover;

        if (primaryDraggedUnit != null)
        {
            desiredHover = primaryDraggedUnit;
        }
        else if (secondaryDraggedUnit != null)
        {
            desiredHover = secondaryDraggedUnit;
        }
        else
        {
            desiredHover = newHoveredUnit;   
        }


        if (hoveredUnit == desiredHover) return;

        if (hoveredUnit != null)
        {
            hoveredUnit.SetHovered(false);   
        }

        hoveredUnit = desiredHover;

        if (hoveredUnit != null)
        {
            hoveredUnit.SetHovered(true);
        }
    }

    private void ClearPrimary()
    {
        primaryPressedUnit = null;
        primaryPressedDamageable = null;
        primaryDraggedUnit = null;
    }

    private void ClearSecondary()
    {
        secondaryPressedUnit = null;
        secondaryPressedDamageable = null;
        secondaryDraggedUnit = null;
    }


    private void HandleCamera()
    {
        float rawScroll = Mouse.current.scroll.ReadValue().y;
        if (Mathf.Abs(rawScroll) > 0.01f)
        {
            cameraController?.Zoom(Mathf.Sign(rawScroll));
        }

        if (Mouse.current.middleButton.isPressed && primaryDraggedUnit == null && secondaryDraggedUnit == null)
        {
            if (grabWorldPoint == null)
            {
                grabWorldPoint = pointerPosition;
            }
            
            cameraController?.Pan(grabWorldPoint.Value - pointerPosition);
        }
        else
        {
            grabWorldPoint = null;
        }
    }

    private void HandlePause()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            pauseManager?.TogglePause();
        }
    }
}
