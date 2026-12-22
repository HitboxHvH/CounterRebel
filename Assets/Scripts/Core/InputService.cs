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
    private Vector2 primaryPressPosition;
    private IUnitControllable primaryPressedUnit;
    private IUnitControllable primaryDraggedUnit;
    private Vector2 secondaryPressPosition;
    private IUnitControllable secondaryPressedUnit;
    private IUnitControllable secondaryDraggedUnit;
    private float dragThreshold = 0.1f;



    void Awake()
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
            
            if (unitHit != null)
            {
                unitHit.TryGetComponent(out newHoveredUnit);
                if (newHoveredUnit == null || !newHoveredUnit.IsControllable)
                {
                    newHoveredUnit = null;
                }
            }

            HandlePrimaryAction(newHoveredUnit);
            HandleSecondaryAction(newHoveredUnit);
            HandleHover(newHoveredUnit);
            HandleCamera();
        }
        
        if (Keyboard.current != null)
        {
            HandlePause();
        }
    }


    private void HandlePrimaryAction(IUnitControllable newHoveredUnit)
    {
        if (secondaryDraggedUnit != null) return;

        if (Mouse.current.leftButton.wasPressedThisFrame && newHoveredUnit != null)
        {
            primaryPressPosition = pointerPosition;
            primaryPressedUnit = newHoveredUnit;
        }

        if (Mouse.current.leftButton.isPressed && primaryPressedUnit != null)
        {
            if (primaryPressedUnit.IsControllable)
            {
                if (primaryDraggedUnit == null && Vector2.Distance(pointerPosition, primaryPressPosition) > dragThreshold)
                {
                    primaryDraggedUnit = primaryPressedUnit;
                    PathMode pathMode = (Keyboard.current != null && Keyboard.current.shiftKey.isPressed) ? PathMode.Sprint : PathMode.Walk;
                    primaryDraggedUnit.OnPrimaryDragStarted(pathMode);
                    ClearSecondary();
                }
            
                if (primaryDraggedUnit != null)
                {
                    PathMode pathMode = (Keyboard.current != null && Keyboard.current.shiftKey.isPressed) ? PathMode.Sprint : PathMode.Walk;
                    primaryDraggedUnit.OnPrimaryDragUpdated(pointerPosition, pathMode);
                }
            }
            else
            {
                if (primaryDraggedUnit != null) primaryDraggedUnit.OnPrimaryDragEnded();
                ClearPrimary();
            }
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame && primaryPressedUnit != null)
        {   
            if (primaryPressedUnit.IsControllable)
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

    private void HandleSecondaryAction(IUnitControllable newHoveredUnit)
    {
        if (primaryDraggedUnit != null) return;

        if (Mouse.current.rightButton.wasPressedThisFrame && newHoveredUnit != null)
        {   
            secondaryPressPosition = pointerPosition;
            secondaryPressedUnit = newHoveredUnit;
        }

        if (Mouse.current.rightButton.isPressed && secondaryPressedUnit != null)
        {   
            if (secondaryPressedUnit.IsControllable)
            {
                if (secondaryDraggedUnit == null && Vector2.Distance(pointerPosition, secondaryPressPosition) > dragThreshold)
                {
                    secondaryDraggedUnit = secondaryPressedUnit;
                    RotateMode rotateMode = Mouse.current.leftButton.isPressed ? RotateMode.Suppression : RotateMode.Manual;
                    secondaryDraggedUnit.OnSecondaryDragStarted(pointerPosition, rotateMode);
                    ClearPrimary();
                }

                if (secondaryDraggedUnit != null)
                {
                    RotateMode rotateMode = Mouse.current.leftButton.isPressed ? RotateMode.Suppression : RotateMode.Manual;
                    secondaryDraggedUnit.OnSecondaryDragUpdated(pointerPosition, rotateMode);
                }
            }
            else
            {
                if (secondaryDraggedUnit != null)
                {
                    RotateMode rotateMode = Mouse.current.leftButton.isPressed ? RotateMode.Suppression : RotateMode.Manual;
                    secondaryDraggedUnit.OnSecondaryDragEnded(rotateMode);
                }
                ClearSecondary();
            }
        }

        if (Mouse.current.rightButton.wasReleasedThisFrame && secondaryPressedUnit != null)
        {   
            if (secondaryPressedUnit.IsControllable)
            {
                if (secondaryDraggedUnit != null)
                {
                    RotateMode rotateMode = Mouse.current.leftButton.isPressed ? RotateMode.Suppression : RotateMode.Manual;
                    secondaryDraggedUnit.OnSecondaryDragEnded(rotateMode);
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
            hoveredUnit.HideHover();
        }

        hoveredUnit = desiredHover;

        if (hoveredUnit != null)
        {
            hoveredUnit.ShowHover();
        }
    }

    private void ClearPrimary()
    {
        primaryPressedUnit = null;
        primaryDraggedUnit = null;
    }

    private void ClearSecondary()
    {
        secondaryPressedUnit = null;
        secondaryDraggedUnit = null;
    }


    private void HandleCamera()
    {
        if (Mouse.current.middleButton.isPressed && primaryDraggedUnit == null && secondaryDraggedUnit == null)
        {
            cameraController?.Pan(pointerPosition);
        }
        else
        {
            cameraController?.StopPan();
        }

        float rawScroll = Mouse.current.scroll.ReadValue().y;
        if (Mathf.Abs(rawScroll) > 0.01f)
        {
            cameraController?.Zoom(Mathf.Sign(rawScroll));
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
