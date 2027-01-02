using System.Collections.Generic;
using UnityEngine;

public interface IUnitState
{
    bool IsMoving {get;}
    bool IsStopped {get;}
    bool IsPathSet {get;}
    int CurrentPointIndex {get;}
    IReadOnlyList<PathOrder> PathOrders {get;}
    Vector2? ManualRotateDirection {get;}
    Vector2? SuppressionRotateDirection {get;}
}
