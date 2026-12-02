using UnityEngine;
using UnityEngine.EventSystems;

public class CremaEnBandeja : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public TipoCrema tipo;
    public int ordenAlArrastrar = 100;

    Vector3 origen;
    Vector3 desfase;
    int ordenOriginal;
    bool arrastrando;
    SpriteRenderer sr;

    void Awake() { sr = GetComponent<SpriteRenderer>(); }

    public void OnPointerClick(PointerEventData e)
    {
        if (e.dragging || arrastrando) return;
        if (GestorCremas.Instancia != null) GestorCremas.Instancia.Quitar(tipo);
    }

    public void OnBeginDrag(PointerEventData e)
    {
        var g = GestorCremas.Instancia;
        if (g == null || !g.lugarLibre) return;
        arrastrando = true;
        origen = transform.position;
        desfase = transform.position - Punto(e);
        if (sr != null) { ordenOriginal = sr.sortingOrder; sr.sortingOrder = ordenAlArrastrar; }
    }

    public void OnDrag(PointerEventData e)
    {
        if (!arrastrando) return;
        var p = Punto(e) + desfase; p.z = origen.z;
        transform.position = p;
    }

    public void OnEndDrag(PointerEventData e)
    {
        if (!arrastrando) return;
        arrastrando = false;
        if (sr != null) sr.sortingOrder = ordenOriginal;

        var g = GestorCremas.Instancia;
        if (g != null && g.EstaSobreBandeja(Punto(e)))
        {
            var p = g.AjustarALaBandeja(transform.position); p.z = origen.z;
            transform.position = p;
            return;
        }
        if (g != null) g.Quitar(tipo);
    }

    static Vector3 Punto(PointerEventData e)
    {
        var p = Camera.main.ScreenToWorldPoint(e.position); p.z = 0; return p;
    }
}
