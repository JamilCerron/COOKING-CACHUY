using UnityEngine;
using UnityEngine.EventSystems;

public class ArrastreCocido : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
{
    private bool bloqueoTutorial;
    [HideInInspector] public Vector3 escalaOriginal = Vector3.one;
    [HideInInspector] public Transform lugar;
    [HideInInspector] public bool enPlato;
    [HideInInspector] public Sprite spriteAntesDelPlato;
    bool arrastrando;

    public void OnBeginDrag(PointerEventData e)
    {
        bloqueoTutorial = !(TutorialManager.Permite(TutorialManager.Zona.Plato));
        if (bloqueoTutorial) return;
        var plato = PlatoArmado.Instancia;
        if (enPlato)
        {
            if (plato == null || plato.Ocupado) return;
            plato.Sacar(this);
            transform.SetParent(null, true);
            transform.localScale = escalaOriginal;
        }
        arrastrando = true;
        transform.SetParent(null, true);
        foreach (var r in GetComponentsInChildren<SpriteRenderer>()) r.sortingOrder = 100;
    }

    public void OnDrag(PointerEventData e)
    {
        if (bloqueoTutorial) return;
        if (!arrastrando) return;
        var p = Camera.main.ScreenToWorldPoint(e.position); p.z = 0;
        transform.position = p;
    }

    public void OnEndDrag(PointerEventData e)
    {
        if (bloqueoTutorial) return;
        if (!arrastrando) return;
        arrastrando = false;
        var p = Camera.main.ScreenToWorldPoint(e.position);
        var plato = PlatoArmado.Instancia;
        if (plato != null && plato.EstaSobre(p) && plato.Agregar(this)) return;

        Tacho tacho = TachoEn(p);
        if (tacho != null && tacho.ProcesarObjeto(transform)) return;

        if (RejillaCocidos.Instancia != null) RejillaCocidos.Instancia.VolverASuLugar(this);
    }

    static Tacho TachoEn(Vector2 punto)
    {
        foreach (var col in Physics2D.OverlapPointAll(punto))
        {
            var tacho = col.GetComponentInParent<Tacho>();
            if (tacho != null) return tacho;
        }
        return null;
    }

    public void OnPointerClick(PointerEventData e)
    {
        if (e.dragging || !enPlato) return;
    }
}
