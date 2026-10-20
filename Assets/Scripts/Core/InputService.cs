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
        IUnitInteractable newHovered = null;
        if (unitHit.collider != null) unitHit.collider.TryGetComponent(out newHovered);

        //To do: Перенести архитектуру инпута из прошлого прототипа 
        UpdateDrag(newHovered);



        //To do: Есть двойное срабатывание при отпускании драга в пустоту ховер обрабатывается
        // === ХОВЕР: блокируем, пока идёт драг ===
        if (draggedUnit != null) return;   // ← новая строчка

        // 2. Ничего не изменилось: ничего не шлём
        if (newHovered == hoveredUnit) return;

        // 3. Старому: погасни, новому: загорись
        hoveredUnit?.SetHovered(false);
        hoveredUnit = newHovered;
        hoveredUnit?.SetHovered(true);
    }


    private void UpdateDrag(IUnitInteractable newHovered)
    {
        // ЛКМ нажали — запоминаем кандидата
        if (Mouse.current.leftButton.wasPressedThisFrame && newHovered != null)
        {
            pressedUnit = newHovered;
            pressPosition = mousePosition;
        }

        // ЛКМ зажата
        if (Mouse.current.leftButton.isPressed && pressedUnit != null)
        {
            // порог пройден — старт драга
            if (draggedUnit == null && Vector2.Distance(mousePosition, pressPosition) > dragThreshold)
            {
                draggedUnit = pressedUnit;
                draggedUnit.OnDragStarted(pressPosition);   // ← стартовая позиция
            }

            // драг идёт — обновляем
            if (draggedUnit != null)
            {
                draggedUnit.OnDragUpdated(mousePosition);        // ← текущая позиция
            }
        }

        // ЛКМ отпустили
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
}
