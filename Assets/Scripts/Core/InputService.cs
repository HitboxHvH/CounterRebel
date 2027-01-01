using UnityEngine.InputSystem;
using UnityEngine;

public class InputService : MonoBehaviour
{   
    /*InputService:
    Сервис отвечает за обработку ввода с устройств ввода
    передает ввод через интерфейс IUnitControllable

    To do: Добавить Input Actions для кросплаформенности
    */


    [Header("Настройки:")]
    [Tooltip("Радиус попадания указателя(в пикселях экрана)")]
    [SerializeField] private float pointerHitRadiusPixels = 20f;
    [Tooltip("Порог начала драга(в пикселях экрана)")]
    [SerializeField] private float dragThresholdPixels = 10f;
    private float DragThreshold => dragThresholdPixels * (Screen.height / 1080f);
    private float PointerHitRadius => pointerHitRadiusPixels * (cam.orthographicSize * 2f / Screen.height);


    [Header("Ссылки:")]
    [Tooltip("Ссылка на контроллер камеры")]
    [SerializeField] private CameraController cameraController;
    [Tooltip("Ссылка на менеджер паузы")]
    [SerializeField] private PauseManager pauseManager;


    private Camera cam;
    private Vector2 pointerPosition;
    private Vector2 pointerScreenPosition;
    private LayerMask playerUnitMask; //To do: Ренеймнуть на pointerMask в которой будет маска игрока и противника
    private UnitRefs newHoveredUnit;
    private IHoverable hoveredUnit;
    private Vector2 primaryPressScreenPosition;
    private UnitRefs primaryPressedUnit;
    private UnitRefs primaryDraggedUnit;
    private PathMode pathMode;
    private Vector2 secondaryPressScreenPosition;
    private UnitRefs secondaryPressedUnit;
    private UnitRefs secondaryDraggedUnit;
    private RotateMode rotateMode;



    void Awake()
    {
        cam = Camera.main; if (cam == null) Debug.LogError($"InputService: Компонент 'cam' не найден!");
        playerUnitMask = LayerMask.GetMask("PlayerUnit"); if (playerUnitMask == 0) Debug.LogError($"InputService: Слой 'playerUnitMask' не найден!");
    }


    void Update()
    {
        if (Mouse.current != null && cam != null)
        {
            UpdatePointerState();
            HandlePrimaryAction();
            HandleSecondaryAction();
            HandleHover();
            HandleCamera();
        }
        
        if (Keyboard.current != null)
        {
            HandlePause();
        }
    }


    private void UpdatePointerState()
    {
        pointerPosition = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        pointerScreenPosition = Mouse.current.position.ReadValue();
        Collider2D unitHit = Physics2D.OverlapCircle(pointerPosition, PointerHitRadius, playerUnitMask);
        newHoveredUnit = default;
            
        if (unitHit != null)
        {
            unitHit.TryGetComponent(out newHoveredUnit.Controllable);
            unitHit.TryGetComponent(out newHoveredUnit.Hoverable);

            if (newHoveredUnit.Controllable == null || !newHoveredUnit.Controllable.IsControllable)
            {
                newHoveredUnit = default;
            }
        }
    }

    private void HandlePrimaryAction()
    {
        if (secondaryPressedUnit.Controllable != null) return;

        if (Mouse.current.leftButton.wasPressedThisFrame && newHoveredUnit.Controllable != null)
        {
            primaryPressScreenPosition = pointerScreenPosition;
            primaryPressedUnit = newHoveredUnit;
        }

        if (Mouse.current.leftButton.isPressed && primaryPressedUnit.Controllable != null)
        {
            if (primaryPressedUnit.Controllable.IsControllable)
            {
                //To do: Добавить возможность менять режим в старте
                if (primaryDraggedUnit.Controllable == null && Vector2.Distance(pointerScreenPosition, primaryPressScreenPosition) > DragThreshold)
                {
                    primaryDraggedUnit = primaryPressedUnit;
                    pathMode = PathMode.Walk;
                    primaryDraggedUnit.Controllable.OnPrimaryDragStarted(pathMode);
                }
                else if (primaryDraggedUnit.Controllable != null)
                {
                    if (Keyboard.current != null && Keyboard.current.shiftKey.wasPressedThisFrame)
                    {
                        switch (pathMode)
                        {
                            case PathMode.Walk:
                                pathMode = PathMode.Sprint;
                                break;
                                
                            case PathMode.Sprint:
                                pathMode = PathMode.Walk;
                                break;
                        }
                    }
                    
                    primaryDraggedUnit.Controllable.OnPrimaryDragUpdated(pointerPosition, pathMode);
                }
            }
            else
            {
                if (primaryDraggedUnit.Controllable != null) primaryDraggedUnit.Controllable.OnPrimaryDragEnded();
                ClearPrimary();
            }
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame && primaryPressedUnit.Controllable != null)
        {   
            if (primaryPressedUnit.Controllable.IsControllable)
            {
                if (primaryDraggedUnit.Controllable != null)
                {
                    primaryDraggedUnit.Controllable.OnPrimaryDragEnded();
                }
                else
                {
                    primaryPressedUnit.Controllable.OnPrimaryClicked();
                }
            }

            ClearPrimary();
        }
    }

    private void HandleSecondaryAction()
    {
        if (primaryPressedUnit.Controllable != null) return;

        if (Mouse.current.rightButton.wasPressedThisFrame && newHoveredUnit.Controllable != null)
        {
            secondaryPressScreenPosition = pointerScreenPosition;
            secondaryPressedUnit = newHoveredUnit;
        }

        if (Mouse.current.rightButton.isPressed && secondaryPressedUnit.Controllable != null)
        {   
            if (secondaryPressedUnit.Controllable.IsControllable)
            {
                //To do: Добавить возможность менять режим в старте
                if (secondaryDraggedUnit.Controllable == null && Vector2.Distance(pointerScreenPosition, secondaryPressScreenPosition) > DragThreshold)
                {
                    secondaryDraggedUnit = secondaryPressedUnit;
                    rotateMode = RotateMode.Manual;
                    secondaryDraggedUnit.Controllable.OnSecondaryDragStarted(pointerPosition, rotateMode);
                }
                else if (secondaryDraggedUnit.Controllable != null)
                {
                    if (Mouse.current.leftButton.wasPressedThisFrame)
                    {
                        switch (rotateMode)
                        {
                            case RotateMode.Manual:
                                rotateMode = RotateMode.Suppression;
                                break;
                            case RotateMode.Suppression:
                                rotateMode = RotateMode.Manual;
                                break;
                        }
                    }

                    secondaryDraggedUnit.Controllable.OnSecondaryDragUpdated(pointerPosition, rotateMode);
                }
            }
            else
            {
                if (secondaryDraggedUnit.Controllable != null)
                {
                    secondaryDraggedUnit.Controllable.OnSecondaryDragEnded();
                }
                ClearSecondary();
            }
        }

        if (Mouse.current.rightButton.wasReleasedThisFrame && secondaryPressedUnit.Controllable != null)
        {   
            if (secondaryPressedUnit.Controllable.IsControllable)
            {
                if (secondaryDraggedUnit.Controllable != null)
                {
                    secondaryDraggedUnit.Controllable.OnSecondaryDragEnded();
                }
                else
                {
                    secondaryPressedUnit.Controllable.OnSecondaryClicked();
                }
            }

            ClearSecondary();
        }
    }

    private void HandleHover()
    {
        IHoverable desiredHover;

        if (primaryDraggedUnit.Controllable != null)
        {
            desiredHover = primaryDraggedUnit.Hoverable;
        }
        else if (secondaryDraggedUnit.Controllable != null)
        {
            desiredHover = secondaryDraggedUnit.Hoverable;
        }
        else
        {
            desiredHover = newHoveredUnit.Hoverable;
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
        primaryPressedUnit = default;
        primaryDraggedUnit = default;
    }

    private void ClearSecondary()
    {
        secondaryPressedUnit = default;
        secondaryDraggedUnit = default;
    }


    private void HandleCamera()
    {
        if (Mouse.current.middleButton.isPressed && primaryDraggedUnit.Controllable == null && secondaryDraggedUnit.Controllable == null)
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
