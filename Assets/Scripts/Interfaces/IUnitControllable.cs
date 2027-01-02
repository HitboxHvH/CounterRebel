using UnityEngine;

public interface IUnitControllable
{       
    /*IUnitControllable:
    Интерфейс контракт дает возможность передавать команды ввода без прямого доступа.
    надо поделить на праймари и секондари интерфейсы
    */

    bool IsControllable {get;}

    void OnPrimaryDragStarted(PathMode pathMode);
    void OnPrimaryDragUpdated(Vector2 pointerPosition, PathMode pathMode);
    void OnPrimaryDragEnded();
    void OnPrimaryClicked();

    void OnSecondaryDragStarted(Vector2 pointerPosition, RotateMode rotateMode);
    void OnSecondaryDragUpdated(Vector2 pointerPosition, RotateMode rotateMode);
    void OnSecondaryDragEnded();
    void OnSecondaryClicked();
}
