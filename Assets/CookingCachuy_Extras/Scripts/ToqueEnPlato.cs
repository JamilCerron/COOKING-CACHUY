using UnityEngine;
using UnityEngine.EventSystems;

public class ToqueEnPlato : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData e)
    {
        if (e.dragging) return;
        var p = GetComponent<PlatoArmado>();
        if (p != null) p.Tocar();
    }
}
