using UnityEngine;

/*IUnitInteractable
....
*/

public interface IUnitInteractable
{
    void SetHovered(bool value);
    void OnLeftClicked();
    void OnDragStarted(Vector2 startPos);
    void OnDragUpdated(Vector2 mousePos);
    void OnDragEnded();
}
