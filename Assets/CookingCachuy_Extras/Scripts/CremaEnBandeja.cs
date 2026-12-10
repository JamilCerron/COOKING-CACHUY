using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;

public class CremaEnBandeja : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private bool bloqueoTutorial;
    public TipoCrema tipo;
    public int ordenAlArrastrar = 100;

    Vector3 origen;
    Vector3 desfase;
    int ordenOriginal;
    bool arrastrando;
    SpriteRenderer sr;

    public void ReproducirSonidoColocarYEchar() => StartCoroutine(ColocarYEcharCrema());

    void Awake() { sr = GetComponent<SpriteRenderer>(); }

    public void OnPointerClick(PointerEventData e)
    {
        if (!TutorialManager.Permite(TutorialManager.Zona.Crema)) return;
        if (e.dragging || arrastrando) return;
        if (GestorCremas.Instancia != null) GestorCremas.Instancia.Quitar(tipo);
    }

    public void OnBeginDrag(PointerEventData e)
    {
        bloqueoTutorial = !(TutorialManager.Permite(TutorialManager.Zona.Crema));
        if (bloqueoTutorial) return;
        var g = GestorCremas.Instancia;
        if (g == null || !g.lugarLibre) return;
        arrastrando = true;
        origen = transform.position;
        desfase = transform.position - Punto(e);
        if (sr != null) { ordenOriginal = sr.sortingOrder; sr.sortingOrder = ordenAlArrastrar; }
    }

    public void OnDrag(PointerEventData e)
    {
        if (bloqueoTutorial) return;
        if (!arrastrando) return;
        var p = Punto(e) + desfase; p.z = origen.z;
        transform.position = p;
    }

    public void OnEndDrag(PointerEventData e)
    {
        if (bloqueoTutorial) return;
        if (!arrastrando) return;
        arrastrando = false;
        if (sr != null) sr.sortingOrder = ordenOriginal;

        var g = GestorCremas.Instancia;
        if (g != null && g.EstaSobreBandeja(Punto(e)))
        {
            g.Mover(tipo, Punto(e));
            g.reproductor.ReproducirSFX_Corto(g.clipColocarBotella);
            return;
        }
        if (g != null) g.Quitar(tipo);
    }

    static Vector3 Punto(PointerEventData e)
    {
        var p = Camera.main.ScreenToWorldPoint(e.position); p.z = 0; return p;
    }
    private IEnumerator ColocarYEcharCrema()
    {
        var g = GestorCremas.Instancia;
        if (g == null || g.reproductor == null || g.clipColocarBotella == null) yield break;

        g.reproductor.ReproducirSFX_Corto(g.clipColocarBotella);
        yield return new WaitForSecondsRealtime(g.clipColocarBotella.length);

        if (g.clipEcharCrema != null) g.reproductor.ReproducirSFX_Corto(g.clipEcharCrema);
    }
}
