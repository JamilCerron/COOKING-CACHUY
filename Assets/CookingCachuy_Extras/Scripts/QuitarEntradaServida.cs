using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;

public class QuitarEntradaServida : MonoBehaviour, IPointerClickHandler
{
    static readonly MethodInfo descartar =
        typeof(GestorDePlatillos).GetMethod("DescartarEntradaEnEmplatado", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

    public void OnPointerClick(PointerEventData e)
    {
        if (!TutorialManager.Permite(TutorialManager.Zona.Entrada)) return;
        if (e.dragging) return;
        var g = GestorDePlatillos.Instancia;
        if (g == null || descartar == null) return;
        descartar.Invoke(g, null);
    }
}
