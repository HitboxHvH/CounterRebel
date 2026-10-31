using UnityEngine.InputSystem;
using UnityEngine;

public class InputService : MonoBehaviour
{   
    /*InputService:
    Сервис отвечает за обработку ввода с устройств ввода
    передает ввод через интерфейс IUnitInteractable
    */

    private Camera cam;
    private Vector2 mousePosition;
    private LayerMask playerUnitMask;
    private IUnitInteractable hoveredUnit;
    private IUnitInteractable primaryPressedUnit;
    private IUnitInteractable primaryDraggedUnit;
    private Vector2 primaryPressPosition;
    private IUnitInteractable secondaryPressedUnit;
    private IUnitInteractable secondaryDraggedUnit;
    private Vector2 secondaryPressPosition;
    private float dragThreshold = 0.1f;
    private CameraController cameraController;
    private PauseManager pauseManager;
    private Vector2? grabWorldPoint;



    void Start()
    {
        cam = Camera.main; if (cam == null) Debug.LogError($"InputService: Компонент 'cam' не найден!");
        playerUnitMask = LayerMask.GetMask("UnitPlayer"); if (playerUnitMask == 0) Debug.LogError($"InputService: Слой 'playerUnitMask' не найден!");
        if (cam != null && !cam.TryGetComponent(out cameraController)) Debug.LogWarning($"InputService: Компонент 'cameraController' не найден на Main Camera!");
        pauseManager = transform.parent.GetComponentInChildren<PauseManager>(); if (pauseManager == null) Debug.LogWarning($"InputService: Компонент 'pauseManager' не найден!");
    }


    void Update()
    {   
        if (Mouse.current != null)
        {
            mousePosition = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            Collider2D unitHit = Physics2D.OverlapPoint(mousePosition, playerUnitMask); //To do: Потом можно будет перейти на OverlapCircle для мобилок
            IUnitInteractable newHoveredUnit = null;
            if (unitHit != null) unitHit.TryGetComponent(out newHoveredUnit);

            HandleHover(newHoveredUnit);
            HandlePrimaryAction(newHoveredUnit);
            HandleSecondaryAction(newHoveredUnit);
            HandleCamera();
        }
        
        if (Keyboard.current != null)
        {
            HandlePause();   
        }
    }


    private void HandleHover(IUnitInteractable newHoveredUnit)
    {
        if (hoveredUnit != null && newHoveredUnit != hoveredUnit)
        {
            hoveredUnit.SetHovered(false);
            hoveredUnit = null;
        }

        if (primaryDraggedUnit == null && secondaryDraggedUnit == null && newHoveredUnit != null && newHoveredUnit != hoveredUnit)
        {
            hoveredUnit = newHoveredUnit;
            hoveredUnit.SetHovered(true);
        }
    }

    private void HandlePrimaryAction(IUnitInteractable newHoveredUnit)
    {   
        if (secondaryDraggedUnit != null) return;

        if (Mouse.current.leftButton.wasPressedThisFrame && newHoveredUnit != null)
        {
            primaryPressedUnit = newHoveredUnit;
            primaryPressPosition = mousePosition;
        }

        if (Mouse.current.leftButton.isPressed && primaryPressedUnit != null)
        {
            if (primaryDraggedUnit == null && Vector2.Distance(mousePosition, primaryPressPosition) > dragThreshold)
            {
                primaryDraggedUnit = primaryPressedUnit;
                primaryDraggedUnit.OnPrimaryDragStarted(primaryPressPosition);
                secondaryPressedUnit = null;
                secondaryDraggedUnit = null;
            }

            if (primaryDraggedUnit != null)
            {
                primaryDraggedUnit.OnPrimaryDragUpdated(mousePosition);
            }
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame && primaryPressedUnit != null)
        {
            if (primaryDraggedUnit != null)
            {
                primaryDraggedUnit.OnPrimaryDragEnded(mousePosition);
            }
            else
            {
                primaryPressedUnit.OnPrimaryClicked();
            }

            primaryPressedUnit = null;
            primaryDraggedUnit = null;
        }
    }

    private void HandleSecondaryAction(IUnitInteractable newHoveredUnit)
    {
        if (primaryDraggedUnit != null) return;

        if (Mouse.current.rightButton.wasPressedThisFrame && newHoveredUnit != null)
        {
            secondaryPressedUnit = newHoveredUnit;
            secondaryPressPosition = mousePosition;
        }

        if (Mouse.current.rightButton.isPressed && secondaryPressedUnit != null)
        {
            if (secondaryDraggedUnit == null && Vector2.Distance(mousePosition, secondaryPressPosition) > dragThreshold)
            {
                secondaryDraggedUnit = secondaryPressedUnit;
                secondaryDraggedUnit.OnSecondaryDragStarted(secondaryPressPosition);
                primaryPressedUnit = null;
                primaryDraggedUnit = null;
            }

            if (secondaryDraggedUnit != null)
            {
                secondaryDraggedUnit.OnSecondaryDragUpdated(mousePosition);
            }
        }

        if (Mouse.current.rightButton.wasReleasedThisFrame && secondaryPressedUnit != null)
        {
            if (secondaryDraggedUnit != null)
            {
                secondaryDraggedUnit.OnSecondaryDragEnded(mousePosition);
            }
            else
            {
                secondaryPressedUnit.OnSecondaryClicked();
            }

            secondaryPressedUnit = null;
            secondaryDraggedUnit = null;
        }
    }

    private void HandleCamera()
    {
        float scroll = Mouse.current.scroll.ReadValue().y;
        if (scroll > 0.01f)
        {
            cameraController?.ZoomIn(scroll);
        }
        else if (scroll < -0.01f)
        {
            cameraController?.ZoomOut(-scroll);
        }

        if (Mouse.current.middleButton.isPressed && primaryDraggedUnit == null && secondaryDraggedUnit == null)
        {
            if (grabWorldPoint == null) grabWorldPoint = mousePosition;
            cameraController?.Pan(grabWorldPoint.Value - mousePosition);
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
            if (pauseManager != null) pauseManager.TogglePause();
        }
    }
}
