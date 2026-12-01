using UnityEngine;
using UnityEngine.EventSystems;

/// Botella de crema en el mostrador: se arrastra con el dedo hasta la bandeja.
/// Al soltarla vuelve a su lugar (como si se rellenara) y, si cayó en la bandeja, se sirve la crema.
public class FuenteCrema : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public TipoCrema tipo;
    [Tooltip("Orden de dibujo mientras se arrastra (para que pase por encima de todo).")]
    public int ordenAlArrastrar = 100;

    Vector3 origen;
    int ordenOriginal;
    SpriteRenderer sr;
    Vector3 desfase;

    void Awake() { sr = GetComponent<SpriteRenderer>(); }

    public void OnBeginDrag(PointerEventData e)
    {
        origen = transform.position;
        desfase = transform.position - Punto(e);
        if (sr != null) { ordenOriginal = sr.sortingOrder; sr.sortingOrder = ordenAlArrastrar; }
    }

    public void OnDrag(PointerEventData e)
    {
        var p = Punto(e) + desfase; p.z = origen.z;
        transform.position = p;
    }

    public void OnEndDrag(PointerEventData e)
    {
        Vector3 p = Punto(e);
        if (GestorCremas.Instancia != null && GestorCremas.Instancia.EstaSobreBandeja(p))
            GestorCremas.Instancia.Agregar(tipo);
        transform.position = origen;
        if (sr != null) sr.sortingOrder = ordenOriginal;
    }

    static Vector3 Punto(PointerEventData e)
    {
        var p = Camera.main.ScreenToWorldPoint(e.position); p.z = 0; return p;
    }
}
