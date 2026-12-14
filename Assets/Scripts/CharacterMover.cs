using UnityEngine;

public class CharacterMover : MonoBehaviour
{
     [SerializeField] private InputManager inputManager;
     [SerializeField] private SelectionManager selectionManager;
     [SerializeField] private Transform finishPoint;
     [SerializeField] private NavCharacter[] racers;

     private void OnEnable()
     {
          inputManager.OnGroundCommand += MoveSelected;
          inputManager.OnRaceCommand += StartRace;
     }

     private void OnDisable()
     {
          inputManager.OnGroundCommand -= MoveSelected;
          inputManager.OnRaceCommand -= StartRace;
     }

     private void MoveSelected(Vector3 destination)
     {
          foreach (var selected in selectionManager.Selected )
          {
               if (selected is NavCharacter character)
               {
                    character.MoveTo(destination);
               }
          }
     }

     private void StartRace()
     {
          foreach (var racer in racers)
          {
               racer.MoveTo(finishPoint.position);
          }
     }
}
