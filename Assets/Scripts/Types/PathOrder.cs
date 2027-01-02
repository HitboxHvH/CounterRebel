using UnityEngine;

public struct PathOrder
{
    /*PathOrder:
    Структура которая хранит позицию и режим передвижения.
    а позже будет хранить поворот (вектор + режим поворота)
    и траекторию полета гранаты
    */

    public Vector2 Position;
    public PathMode Mode;
}
