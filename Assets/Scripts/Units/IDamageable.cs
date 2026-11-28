using UnityEngine;

public interface IDamageable
{
    //To do: Лучше вместо позиции передавать готовый вектор в эту сторону
    //To do: А наверное вообще лучше будет вынести обработку поворота в вижн типо если в ближний круг попала пуля то вызов поворота
    bool IsAlive { get; }
    void TakeDamage(int damage, Vector2 attackerPosition);
}
