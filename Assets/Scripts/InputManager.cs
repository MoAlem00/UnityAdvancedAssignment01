using System;
using UnityEngine;
using UnityEngine.Events;

public class InputManager : MonoBehaviour
{
    [SerializeField] private SelectionManager selectionManager;
    [SerializeField] private LayerMask selectableLayer;
    [SerializeField] private LayerMask groundLayer;
    public event Action<Vector3> OnGroundCommand;
    public event Action OnRaceCommand;
    private const float MaxDistance = 1000f;
    private Camera cam;

    private void Awake()
    {
        if(cam == null) cam = Camera.main;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            HandleSelection();
        }

        if (Input.GetMouseButtonUp(1))
        {
            HandleMoveInput();
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            OnRaceCommand?.Invoke();
        }
    }

    private void HandleSelection()
    {
        selectionManager.DeselectAll();
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        if (!Physics.Raycast(ray, out var hit, MaxDistance, selectableLayer))
        {
            //Debug.Log("No selection");
            return;
        }

        if (hit.collider.TryGetComponent(out ISelectable selectable))
        {
            selectionManager.Select(selectable);
        }
    }

    private void HandleMoveInput()
    {
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        if (!Physics.Raycast(ray, out var hit, MaxDistance, groundLayer)) return;
        OnGroundCommand?.Invoke(hit.point);
    }
    
}
