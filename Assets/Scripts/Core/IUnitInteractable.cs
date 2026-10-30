using UnityEngine;

/*IUnitInteractable
....
*/

public interface IUnitInteractable
{   
    void SetHovered(bool value);
    
    void OnPrimaryClicked();
    void OnPrimaryDragStarted(Vector2 startPosition);
    void OnPrimaryDragUpdated(Vector2 mousePosition);
    void OnPrimaryDragEnded(Vector2 endPosition);

    void OnSecondaryClicked();
    void OnSecondaryDragStarted(Vector2 startPosition);
    void OnSecondaryDragUpdated(Vector2 mousePosition);
    void OnSecondaryDragEnded(Vector2 endPosition);   
}
