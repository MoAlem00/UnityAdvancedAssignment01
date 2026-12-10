using UnityEngine;
using UnityEngine.InputSystem;

//this script should only do input only: raycasts from the camera on left click and calls NavCharacter.MoveTo the NavCharacter do the moving.
//script should be replaced or renamed to PlayerInput/InputManager.
public class MoveToClickPoint : MonoBehaviour
{
    [SerializeField] private NavCharacter character;

    void Update()
    {
        Mouse mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.wasPressedThisFrame)
        {
            RaycastHit hit;

            if (Physics.Raycast(Camera.main.ScreenPointToRay(mouse.position.ReadValue()), out hit, 100))
            {
                character.MoveTo(hit.point);
            }
        }
    }
}