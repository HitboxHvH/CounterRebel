public interface IDeathCleanup
{
    /*IDeathCleanup:
    Интерфейс предназначенный для компонента здоровья который имеет доступ к ClearPathPoints/DisableComponent
    */
    
    void ClearPathPoints();
    void DisableComponents();
}
