using UnityEngine;

public interface IRotatable
{
    /*IRotatable
    интерфейс который позволяет поворачивать юнитов которые его реализуют
    */

    void SetRotation(Vector2 rotateDirection);
}
