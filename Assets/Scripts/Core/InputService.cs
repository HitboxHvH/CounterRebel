using UnityEngine.InputSystem;
using UnityEngine;
using System;

public class InputService : MonoBehaviour
{   
    /*InputService:

    */

    //To do:Add EventBus

    private Camera cam;
    private Vector2 mousePos;
    private LayerMask playerUnitMask;
    private RaycastHit2D unitHit;


    public event Action<GameObject> hoverUnit; //To do: Rename
    private GameObject currentHovered; //Test new code



    void Start()
    {
        cam = Camera.main;
        playerUnitMask = LayerMask.GetMask("UnitPlayer");      
    }


    void Update()
    {
        mousePos = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        unitHit = Physics2D.Raycast(mousePos, Vector2.zero, Mathf.Infinity, playerUnitMask);

        // 1. Кто под мышью СЕЙЧАС (или null, если никого)
        GameObject newHovered = unitHit.collider != null ? unitHit.collider.gameObject : null;

        // 2. Сравниваем "сейчас" с "прошлым кадром"
        if (newHovered != currentHovered)      // ← срабатывает ТОЛЬКО при смене
        {   
            hoverUnit?.Invoke(newHovered);   // ← шлём ДАЖЕ null

            // 3. Если новый не null — оповещаем
            //if (newHovered != null) hoverUnit?.Invoke(newHovered);

            // 4. Запоминаем новое состояние для следующего кадра
            currentHovered = newHovered;
        }


        // если рейкаст что-то задел — вызываем событие, передаём GameObject
        // if (unitHit.collider != null)
        // {   
        //     hoverUnit?.Invoke(unitHit.collider.gameObject);
        // }
    }
}
