using UnityEngine;

public interface IDamageable
{
    //To do: Лучше вместо позиции передавать готовый вектор в эту сторону
    //To do: А наверное вообще лучше будет вынести обработку поворота в вижн типо если в ближний круг попала пуля то вызов поворота
    
    //To do: Вообще как будто не правильно то что в интерфейсе проверка жив не жив и урон
    bool IsAlive {get;}
    void TakeDamage(int damage, Vector2 attackerPosition);
}
