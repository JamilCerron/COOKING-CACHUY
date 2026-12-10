using UnityEngine;
using UnityEngine.EventSystems;

public class VentanillaCocina : MonoBehaviour, IPointerClickHandler
{
    public VentanillaPase ventanilla;

    public void OnPointerClick(PointerEventData e)
    {
        if (!TutorialManager.Permite(TutorialManager.Zona.Ventanilla)) return;
        if (e.dragging || ventanilla == null) return;
        ventanilla.ClickCocina();
    }
}
