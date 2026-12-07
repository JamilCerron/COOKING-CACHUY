using UnityEngine;
using UnityEngine.EventSystems;

public class FuenteCrema : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private bool bloqueoTutorial;
    public TipoCrema tipo;
    public int ordenAlArrastrar = 100;

    Vector3 origen;
    int ordenOriginal;
    SpriteRenderer sr;
    Vector3 desfase;

    void Awake() { sr = GetComponent<SpriteRenderer>(); }

    public void OnBeginDrag(PointerEventData e)
    {
        bloqueoTutorial = !(TutorialManager.Permite(TutorialManager.Zona.Crema));
        if (bloqueoTutorial) return;
        origen = transform.position;
        desfase = transform.position - Punto(e);
        if (sr != null) { ordenOriginal = sr.sortingOrder; sr.sortingOrder = ordenAlArrastrar; }
    }

    public void OnDrag(PointerEventData e)
    {
        if (bloqueoTutorial) return;
        var p = Punto(e) + desfase; p.z = origen.z;
        transform.position = p;
    }

    public void OnEndDrag(PointerEventData e)
    {
        if (bloqueoTutorial) return;
        Vector3 p = Punto(e);
        if (GestorCremas.Instancia != null && GestorCremas.Instancia.EstaSobreBandeja(p))
            GestorCremas.Instancia.Agregar(tipo, p);
        transform.position = origen;
        if (sr != null) sr.sortingOrder = ordenOriginal;
    }

    static Vector3 Punto(PointerEventData e)
    {
        var p = Camera.main.ScreenToWorldPoint(e.position); p.z = 0; return p;
    }
}
