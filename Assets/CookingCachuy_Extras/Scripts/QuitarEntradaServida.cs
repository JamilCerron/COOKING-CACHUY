using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;

/// Se pone solo (lo agrega GestorCremas) en la entrada que está servida en la bandeja.
/// Tocarla la quita de la bandeja, por si te equivocaste.
public class QuitarEntradaServida : MonoBehaviour, IPointerClickHandler
{
    static readonly MethodInfo descartar =
        typeof(GestorDePlatillos).GetMethod("DescartarEntradaEnEmplatado", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

    public void OnPointerClick(PointerEventData e)
    {
        if (e.dragging) return;
        var g = GestorDePlatillos.Instancia;
        if (g == null || descartar == null) return;
        descartar.Invoke(g, null);
    }
}
