using UnityEngine;

public interface IUnitControllable
{       
    /*IUnitControllable:
    Интерфейс контракт дает возможность передавать команды ввода без прямого доступа.
    */

    bool IsControllable {get;}

    void OnPrimaryDragStarted(PathMode mode);
    void OnPrimaryDragUpdated(Vector2 pointerPosition, PathMode mode);
    void OnPrimaryDragEnded();
    void OnPrimaryClicked();

    void OnSecondaryDragStarted(Vector2 pointerPosition);
    void OnSecondaryDragUpdated(Vector2 pointerPosition);
    void OnSecondaryDragEnded();
    void OnSecondaryClicked();

    void ShowHover();
    void HideHover();
}
