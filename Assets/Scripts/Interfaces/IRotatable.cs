using UnityEngine;

public interface IRotatable
{
    /*IRotatable
    интерфейс который позволяет поворачивать юнитов которые его реализуют
    */

    //To do: Сделать бул который будет читать оружие юнита и будет реагировать необходимо ли ему стрелять огнем на поражение или нет
    void SetRotation(Vector2 rotateDirection);
}
