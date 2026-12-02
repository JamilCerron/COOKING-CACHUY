using UnityEngine;
using UnityEngine.EventSystems;

public class VentanillaCocina : MonoBehaviour, IPointerClickHandler
{
    public VentanillaPase ventanilla;

    public void OnPointerClick(PointerEventData e)
    {
        if (e.dragging || ventanilla == null) return;
        ventanilla.ClickCocina();
    }
}
