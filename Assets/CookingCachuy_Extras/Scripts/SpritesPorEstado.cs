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
    ArrastreCocido cocinado;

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

        if (cocinado == null) cocinado = GetComponent<ArrastreCocido>();
        if (cocinado != null && cocinado.enPlato)
        {
            Sprite refPixeles = cocido != null ? cocido : (frito != null ? frito : quemado);
            if (SpritesEnPlato.Obtener(ingrediente, refPixeles) != null) return;
        }

        Sprite deseado = null;
        switch (ingrediente.ObtenerEstado())
        {
            case Ingrediente.Estado.Quemado: deseado = quemado; break;
            case Ingrediente.Estado.Cocido: deseado = cocido; break;
            case Ingrediente.Estado.Frito: deseado = frito; break;
            case Ingrediente.Estado.Cortado: deseado = cortado; break;
        }
        if (deseado == null) deseado = Faltante(ingrediente.ObtenerEstado());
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
        return s != null && (s == alArrastrar || s == cortado || s == cocido || s == frito || s == quemado || s == faltante);
    }

    // ---------- cuadrito rojo "FALTA" para lo que todavía no tiene dibujo ----------
    // Busca Resources/CookingCachuy/Faltan/falta_<ingrediente>_<estado> (ej: falta_arroz_frito).
    // Cuando dibujes el sprite real, ponlo en el campo de arriba (cocido/frito) y deja de salir el rojito.
    Sprite faltante;
    Ingrediente.Estado estadoFaltante;

    Sprite Faltante(Ingrediente.Estado estado)
    {
        if (estado != Ingrediente.Estado.Cocido && estado != Ingrediente.Estado.Frito) return null;
        if (faltante != null && estadoFaltante == estado) return faltante;
        string nombre = "CookingCachuy/Faltan/falta_" + ingrediente.tipoIngrediente.ToString().ToLower() + "_" + estado.ToString().ToLower();
        var tex = Resources.Load<Texture2D>(nombre);
        if (tex == null) return null;
        // mismo tamaño en pantalla que los otros dibujos del ingrediente
        Sprite refS = quemado != null ? quemado : (cocido != null ? cocido : (frito != null ? frito : spriteBase));
        float ancho = refS != null ? refS.bounds.size.x : 1f;
        tex.filterMode = FilterMode.Point;
        faltante = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), tex.width / Mathf.Max(0.01f, ancho));
        estadoFaltante = estado;
        return faltante;
    }

    bool EsCrudo()
    {
        var e = ingrediente.ObtenerEstado();
        return e == Ingrediente.Estado.Entero || e == Ingrediente.Estado.Crudo;
    }
}
