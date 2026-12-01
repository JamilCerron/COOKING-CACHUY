using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Ingrediente))]
public class SpritesPorEstado : MonoBehaviour, IBeginDragHandler, IEndDragHandler
{
    public Sprite alArrastrar;
    public Sprite cortado;
    public Sprite cocido;
    public Sprite frito;
    public Sprite quemado;

    [SerializeField, HideInInspector] Sprite spriteBase;

    Ingrediente ingrediente;
    SpriteRenderer sr;
    Sprite aplicado;
    bool arrastrando;

    void Awake()
    {
        ingrediente = GetComponent<Ingrediente>();
        sr = GetComponent<SpriteRenderer>();
        if (sr == null) return;
        if (spriteBase == null) spriteBase = sr.sprite;
        if (EsCrudo() && sr.sprite != spriteBase && EsDeEstado(sr.sprite)) sr.sprite = spriteBase;
    }

    public void OnBeginDrag(PointerEventData e) { arrastrando = true; }
    public void OnEndDrag(PointerEventData e) { arrastrando = false; }

    void LateUpdate()
    {
        if (sr == null || ingrediente == null) return;

        Sprite deseado = null;
        switch (ingrediente.ObtenerEstado())
        {
            case Ingrediente.Estado.Quemado: deseado = quemado; break;
            case Ingrediente.Estado.Cocido: deseado = cocido; break;
            case Ingrediente.Estado.Frito: deseado = frito; break;
            case Ingrediente.Estado.Cortado: deseado = cortado; break;
        }
        if (deseado == null && arrastrando && EsCrudo()) deseado = alArrastrar;

        if (deseado != null)
        {
            if (sr.sprite != deseado) sr.sprite = deseado;
            aplicado = deseado;
        }
        else if (aplicado != null)
        {
            if (sr.sprite == aplicado) sr.sprite = spriteBase;
            aplicado = null;
        }
    }

    bool EsDeEstado(Sprite s)
    {
        return s != null && (s == alArrastrar || s == cortado || s == cocido || s == frito || s == quemado);
    }

    bool EsCrudo()
    {
        var e = ingrediente.ObtenerEstado();
        return e == Ingrediente.Estado.Entero || e == Ingrediente.Estado.Crudo;
    }
}
