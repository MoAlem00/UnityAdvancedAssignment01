using UnityEngine;
using System.Collections.Generic;

public class SelectionManager : MonoBehaviour
{ 
    private List<ISelectable> selected = new List<ISelectable>();
    public IReadOnlyList<ISelectable> Selected => selected;


    public void DeselectAll()
    {
        foreach (ISelectable selectable in selected)
        {
            selectable.Deselect();
        }
        selected.Clear();
        Debug.Log("DeselectedAll");
    }

    public void Select(ISelectable selectable)
    {
        if (selected.Contains(selectable)) return;
        selected.Add(selectable);
        selectable.Select();
        Debug.Log("Character Selected : " + selectable);
    }


}
