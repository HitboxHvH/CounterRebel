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
    private RaycastHit2D unitHit;
    private IUnitInteractable hoveredUnit;
    private IUnitInteractable pressedUnit;
    private IUnitInteractable draggedUnit;
    private Vector2 pressPosition;
    private float dragThreshold = 0.1f;



    void Start()
    {
        cam = Camera.main; if (cam == null) Debug.LogError($"InputService: Компонент 'cam' не найден!");
        playerUnitMask = LayerMask.GetMask("UnitPlayer"); if (playerUnitMask == 0) Debug.LogError($"InputService: Слой 'playerUnitMask' не найден!");
    }


    void Update()
    {
        mousePosition = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        unitHit = Physics2D.Raycast(mousePosition, Vector2.zero, Mathf.Infinity, playerUnitMask);
        IUnitInteractable newHoveredUnit = null;
        if (unitHit.collider != null) unitHit.collider.TryGetComponent(out newHoveredUnit);

        HandleHover(newHoveredUnit);
        HandleLeftClick(newHoveredUnit);
        HandleRightClick(newHoveredUnit);
    }


    private void HandleHover(IUnitInteractable newHoveredUnit)
    {
        if (hoveredUnit != null && newHoveredUnit != hoveredUnit)
        {
            hoveredUnit.SetHovered(false);
            hoveredUnit = null;
        }

        if (draggedUnit == null && newHoveredUnit != null && newHoveredUnit != hoveredUnit)
        {
            hoveredUnit = newHoveredUnit;
            hoveredUnit.SetHovered(true);
        }
    }

    private void HandleLeftClick(IUnitInteractable newHoveredUnit)
    {
        if (Mouse.current.leftButton.wasPressedThisFrame && newHoveredUnit != null)
        {
            pressedUnit = newHoveredUnit;
            pressPosition = mousePosition;
        }

        if (Mouse.current.leftButton.isPressed && pressedUnit != null)
        {
            if (draggedUnit == null && Vector2.Distance(mousePosition, pressPosition) > dragThreshold)
            {
                draggedUnit = pressedUnit;
                draggedUnit.OnDragStarted(pressPosition);
            }

            if (draggedUnit != null)
            {
                draggedUnit.OnDragUpdated(mousePosition);
            }
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame && pressedUnit != null)
        {
            if (draggedUnit != null)
            {
                draggedUnit.OnDragEnded();
            }
            else
            {
                pressedUnit.OnLeftClicked();
            }

            pressedUnit = null;
            draggedUnit = null;
        }
    }

    private void HandleRightClick(IUnitInteractable newHoveredUnit)
    {
        //To do: Позже доделать открытие UI для каждого юнита
    }
}
