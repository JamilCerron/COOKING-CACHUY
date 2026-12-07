using UnityEngine;
using UnityEngine.EventSystems;

public class PedidoEnVentanilla : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private bool bloqueoTutorial;
    public VentanillaPase ventanilla;
    public int subirOrdenAlArrastrar = 100;

    Vector3 origen;
    Vector3 desfase;
    bool arrastrando;

    public void OnBeginDrag(PointerEventData e)
    {
        bloqueoTutorial = !(TutorialManager.Permite(TutorialManager.Zona.Entrega));
        if (bloqueoTutorial) return;
        if (!VentanillaPase.Activa) return;
        arrastrando = true;
        origen = transform.position;
        desfase = transform.position - Punto(e);
        CambiarOrden(subirOrdenAlArrastrar);
    }

    public void OnDrag(PointerEventData e)
    {
        if (bloqueoTutorial) return;
        if (!arrastrando) return;
        var p = Punto(e) + desfase;
        p.z = origen.z;
        transform.position = p;
    }

    public void OnEndDrag(PointerEventData e)
    {
        if (bloqueoTutorial) return;
        if (!arrastrando) return;
        arrastrando = false;
        CambiarOrden(-subirOrdenAlArrastrar);
        if (ventanilla != null && ventanilla.IntentarEntregar(Punto(e))) return;
        transform.position = origen;
    }

    void CambiarOrden(int cambio)
    {
        foreach (var sr in GetComponentsInChildren<SpriteRenderer>()) sr.sortingOrder += cambio;
    }

    static Vector3 Punto(PointerEventData e)
    {
        var p = Camera.main.ScreenToWorldPoint(e.position);
        p.z = 0f;
        return p;
    }
}
