using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Ingrediente))]
public class SpritesPorEstado : MonoBehaviour, IBeginDragHandler, IEndDragHandler
{
    private bool bloqueoTutorial;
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

    GameObject sacoQuieto;

    public void OnBeginDrag(PointerEventData e)
    {
        bloqueoTutorial = !(TutorialManager.Permite(TutorialManager.Zona.Ingrediente));
        if (bloqueoTutorial) return;
        arrastrando = true;
        if (alArrastrar != null && spriteBase != null && EsCrudo() && sr != null) DejarSaco();
    }

    public void OnEndDrag(PointerEventData e)
    {
        if (bloqueoTutorial) return;
        arrastrando = false;
        if (sacoQuieto != null) Destroy(sacoQuieto, 0.05f);
        sacoQuieto = null;
    }

    void DejarSaco()
    {
        sacoQuieto = new GameObject("SacoQuieto");
        sacoQuieto.transform.SetParent(transform.parent, false);
        sacoQuieto.transform.position = transform.position;
        sacoQuieto.transform.rotation = transform.rotation;
        Vector3 padre = transform.parent != null ? transform.parent.lossyScale : Vector3.one;
        Vector3 propia = transform.lossyScale;
        sacoQuieto.transform.localScale = new Vector3(
            propia.x / Mathf.Max(0.0001f, padre.x),
            propia.y / Mathf.Max(0.0001f, padre.y),
            1f);
        var r = sacoQuieto.AddComponent<SpriteRenderer>();
        r.sprite = spriteBase;
        r.sortingLayerID = sr.sortingLayerID;
        r.sortingOrder = sr.sortingOrder;
        r.color = sr.color;
    }

    void OnDestroy()
    {
        if (sacoQuieto != null) Destroy(sacoQuieto);
    }

    void LateUpdate()
    {
        if (sr == null || ingrediente == null) return;

        if (alArrastrar != null && spriteBase != null && EsCrudo() && transform.parent != null && !sr.enabled && !GuardadoEnCocinador())
            sr.enabled = true;

        if (!EsCrudo() && sacoQuieto != null && !arrastrando)
        {
            Destroy(sacoQuieto);
            sacoQuieto = null;
        }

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
        if (deseado == null && (arrastrando || EnCocinador()) && EsCrudo()) deseado = alArrastrar;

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

    Sprite faltante;
    Ingrediente.Estado estadoFaltante;

    Sprite Faltante(Ingrediente.Estado estado)
    {
        if (estado != Ingrediente.Estado.Cocido && estado != Ingrediente.Estado.Frito) return null;
        if (faltante != null && estadoFaltante == estado) return faltante;
        string nombre = "CookingCachuy/Faltan/falta_" + ingrediente.tipoIngrediente.ToString().ToLower() + "_" + estado.ToString().ToLower();
        var tex = Resources.Load<Texture2D>(nombre);
        if (tex == null) return null;
        Sprite refS = quemado != null ? quemado : (cocido != null ? cocido : (frito != null ? frito : spriteBase));
        float ancho = refS != null ? refS.bounds.size.x : 1f;
        tex.filterMode = FilterMode.Point;
        faltante = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), tex.width / Mathf.Max(0.01f, ancho));
        estadoFaltante = estado;
        return faltante;
    }

    bool GuardadoEnCocinador()
    {
        Collider2D colision = GetComponent<Collider2D>();
        return colision != null && !colision.enabled;
    }

    bool EnCocinador()
    {
        return transform.parent != null && GetComponentInParent<Cocinador>() != null;
    }

    bool EsCrudo()
    {
        var e = ingrediente.ObtenerEstado();
        return e == Ingrediente.Estado.Entero || e == Ingrediente.Estado.Crudo;
    }
}
