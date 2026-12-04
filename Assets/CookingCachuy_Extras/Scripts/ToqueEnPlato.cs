using UnityEngine;
using UnityEngine.EventSystems;

public class ToqueEnPlato : MonoBehaviour, IPointerClickHandler
{
    public bool armarAlTocarPlato = false;

    public void OnPointerClick(PointerEventData e)
    {
        if (e.dragging || !armarAlTocarPlato) return;
        var p = GetComponent<PlatoArmado>();
        if (p != null) p.Tocar();
    }
}
