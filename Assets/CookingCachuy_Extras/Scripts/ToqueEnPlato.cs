using UnityEngine;
using UnityEngine.EventSystems;

public class ToqueEnPlato : MonoBehaviour, IPointerClickHandler
{
    public bool armarAlTocarPlato = false;

    public void OnPointerClick(PointerEventData e)
    {
        if (!TutorialManager.Permite(TutorialManager.Zona.Timbre)) return;
        if (e.dragging || !armarAlTocarPlato) return;
        var p = GetComponent<PlatoArmado>();
        if (p != null) p.Tocar();
    }
}
