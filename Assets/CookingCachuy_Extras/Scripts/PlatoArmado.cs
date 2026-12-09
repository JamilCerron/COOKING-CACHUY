using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class PlatoArmado : MonoBehaviour
{
    public static PlatoArmado Instancia;

    public Mezclador mezclador;
    public int maximo = 6;
    public float escalaEnPlato = 0.35f;
    [Range(0.2f, 1f)] public float anchoComidaEnPlato = 0.6f;
    public int ordenIngredientes = 8;
    [Range(0.2f, 1f)] public float anchoUtilPlato = 0.7f;
    [Range(0.5f, 1.2f)] public float juntarComida = 0.85f;
    public float ajusteVertical = 0.02f;
    public int porFila = 3;
    public float separacionFilas = 0.18f;

    readonly List<ArrastreCocido> items = new List<ArrastreCocido>();
    Collider2D zona;
    TapaPlato tapa;
    Vector3 posicionBase;

    public bool Ocupado { get; set; }
    public event Action<ArrastreCocido> OnItemAgregado;
    public int Cantidad => items.Count;
    public IReadOnlyList<ArrastreCocido> Items => items;
    public Bounds Limites => zona != null ? zona.bounds : new Bounds(transform.position, Vector3.one);

    void Awake()
    {
        if (Instancia == null) Instancia = this; else { Destroy(this); return; }
        zona = GetComponent<Collider2D>();
        posicionBase = transform.localPosition;
        if (mezclador == null) mezclador = FindFirstObjectByType<Mezclador>();
        tapa = GetComponent<TapaPlato>();
        if (GetComponent<ToqueEnPlato>() == null) gameObject.AddComponent<ToqueEnPlato>();
    }

    void Start()
    {
        if (GameManager.Instancia == null) return;
        GameManager.Instancia.OnNivelCargado += AlCargarNivel;
        GameManager.Instancia.OnLimpiarPartida += Vaciar;
    }

    void OnDestroy()
    {
        if (GameManager.Instancia == null) return;
        GameManager.Instancia.OnNivelCargado -= AlCargarNivel;
        GameManager.Instancia.OnLimpiarPartida -= Vaciar;
    }

    void AlCargarNivel(ConfiguracionNivel nivel) => Vaciar();

    public void Vaciar()
    {
        if (tapa != null) tapa.Cancelar();
        StopAllCoroutines();
        transform.localPosition = posicionBase;
        foreach (var it in items) if (it != null) Destroy(it.gameObject);
        items.Clear();
        Ocupado = false;
    }

    public bool EstaSobre(Vector2 p) => zona != null && zona.OverlapPoint(p);

    bool HayPlatoListo => GestorDePlatillos.Instancia != null && GestorDePlatillos.Instancia.platilloEnEmplatado != null;

    public bool Agregar(ArrastreCocido a)
    {
        if (Ocupado) return false;
        if (HayPlatoListo)
        {
            AvisoFlotante.Mostrar("Ya hay un plato listo", transform.position + Vector3.up, new Color(0.9f, 0.2f, 0.2f));
            return false;
        }
        if (items.Count >= maximo) return false;

        items.Add(a);
        a.enPlato = true; a.lugar = null;
        a.transform.SetParent(transform, true);
        Acomodar();
        OnItemAgregado?.Invoke(a);
        return true;
    }

    public void Sacar(ArrastreCocido a)
    {
        if (!items.Remove(a)) return;
        a.enPlato = false;
        QuitarSpriteSuelto(a);
        Acomodar();
    }

    public void Quitar(ArrastreCocido a)
    {
        if (Ocupado || !items.Remove(a)) return;
        a.enPlato = false;
        QuitarSpriteSuelto(a);
        Acomodar();
        if (RejillaCocidos.Instancia != null) RejillaCocidos.Instancia.Devolver(a.transform);
        else Destroy(a.gameObject);
    }

    void Acomodar()
    {
        var visual = tapa != null ? tapa.platoVisual : null;
        Bounds b = visual != null ? visual.bounds : Limites;
        for (int i = 0; i < items.Count; i++)
        {
            var t = items[i].transform;
            bool suelto = PonerSpriteSuelto(items[i]);
            t.localScale = suelto ? EscalaSegunPlato(items[i]) : items[i].escalaOriginal * escalaEnPlato;
            foreach (var r in t.GetComponentsInChildren<SpriteRenderer>()) r.sortingOrder = ordenIngredientes + i;
        }

        int filas = Mathf.Max(1, Mathf.CeilToInt(items.Count / (float)Mathf.Max(1, porFila)));
        for (int f = 0; f < filas; f++)
        {
            int desde = f * Mathf.Max(1, porFila);
            int hasta = Mathf.Min(items.Count, desde + Mathf.Max(1, porFila));
            float y = b.center.y + b.size.y * (ajusteVertical + (filas - 1) * separacionFilas * 0.5f - f * separacionFilas);

            float total = 0f;
            for (int i = desde; i < hasta; i++) total += AnchoVisible(items[i]) * juntarComida;
            float maximoAncho = b.size.x * anchoUtilPlato;
            float apretar = total > maximoAncho && total > 0f ? maximoAncho / total : 1f;

            float x = b.center.x - total * apretar * 0.5f;
            for (int i = desde; i < hasta; i++)
            {
                float w = AnchoVisible(items[i]) * juntarComida * apretar;
                Centrar(items[i].transform, new Vector2(x + w * 0.5f, y));
                x += w;
            }
        }
    }

    static Bounds LimitesVisibles(Transform t)
    {
        var rs = t.GetComponentsInChildren<SpriteRenderer>();
        if (rs.Length == 0) return new Bounds(t.position, Vector3.zero);
        Bounds b = rs[0].bounds;
        for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
        return b;
    }

    static float AnchoVisible(ArrastreCocido a) => LimitesVisibles(a.transform).size.x;

    static void Centrar(Transform t, Vector2 destino)
    {
        Bounds b = LimitesVisibles(t);
        Vector3 desfase = t.position - b.center;
        t.position = new Vector3(destino.x + desfase.x, destino.y + desfase.y, t.position.z);
    }

    bool PonerSpriteSuelto(ArrastreCocido a)
    {
        var sr = a.GetComponent<SpriteRenderer>();
        var ing = a.GetComponent<Ingrediente>();
        if (sr == null || ing == null) return false;

        var suelto = SpritesEnPlato.Obtener(ing, ReferenciaDePixeles(a, sr));
        if (suelto == null) return false;

        if (sr.sprite != suelto)
        {
            if (a.spriteAntesDelPlato == null) a.spriteAntesDelPlato = sr.sprite;
            sr.sprite = suelto;
        }
        return true;
    }

    Vector3 EscalaSegunPlato(ArrastreCocido a)
    {
        var sr = a.GetComponent<SpriteRenderer>();
        var visual = tapa != null ? tapa.platoVisual : null;
        float anchoPlato = visual != null ? visual.bounds.size.x : Limites.size.x;
        float anchoSprite = sr != null && sr.sprite != null ? sr.sprite.bounds.size.x : 1f;
        Vector3 padre = a.transform.parent != null ? a.transform.parent.lossyScale : Vector3.one;
        float k = anchoPlato * anchoComidaEnPlato / Mathf.Max(0.0001f, anchoSprite * Mathf.Abs(padre.x));
        return new Vector3(k, k * Mathf.Abs(padre.x) / Mathf.Max(0.0001f, Mathf.Abs(padre.y)), 1f);
    }

    void QuitarSpriteSuelto(ArrastreCocido a)
    {
        if (a.spriteAntesDelPlato == null) return;
        var sr = a.GetComponent<SpriteRenderer>();
        if (sr != null) sr.sprite = a.spriteAntesDelPlato;
        a.spriteAntesDelPlato = null;
    }

    static Sprite ReferenciaDePixeles(ArrastreCocido a, SpriteRenderer sr)
    {
        var estados = a.GetComponent<SpritesPorEstado>();
        if (estados != null)
        {
            if (estados.cocido != null) return estados.cocido;
            if (estados.frito != null) return estados.frito;
            if (estados.quemado != null) return estados.quemado;
        }
        return a.spriteAntesDelPlato != null ? a.spriteAntesDelPlato : sr.sprite;
    }

    public void Tocar()
    {
        if (Ocupado) return;
        Vector3 aviso = transform.position + Vector3.up * 1.2f;
        if (HayPlatoListo) { AvisoFlotante.Mostrar("Ya hay un plato listo", aviso, new Color(0.9f, 0.2f, 0.2f)); return; }
        if (items.Count == 0) { AvisoFlotante.Mostrar("Pon ingredientes en el plato", aviso, new Color(0.9f, 0.6f, 0.1f)); return; }
        tapa.Tapar(this);
    }

    public bool Mezclar() { Tocar(); return true; }

    public Platillo BuscarReceta()
    {
        var g = GestorDePlatillos.Instancia;
        if (g == null) return null;
        var ings = new List<Ingrediente>();
        foreach (var it in items) { if (it == null) continue; var i = it.GetComponent<Ingrediente>(); if (i != null) ings.Add(i); }

        g.platillosActivos.RemoveAll(p => p == null);
        foreach (var platillo in g.platillosActivos)
        {
            if (platillo.receta.Count != ings.Count) continue;
            var resta = new List<PreparacionRequerida>(platillo.receta);
            bool ok = true;
            foreach (var ing in ings)
            {
                var req = resta.Find(r => r.ingredienteRequerido == ing.tipoIngrediente && r.estadoRequerido == ing.ObtenerEstado());
                if (req == null) { ok = false; break; }
                resta.Remove(req);
            }
            if (ok && resta.Count == 0) return platillo;
        }
        return null;
    }

    public Transform Completar(Platillo platillo)
    {
        foreach (var it in items) if (it != null) Destroy(it.gameObject);
        items.Clear();
        Disparar("OnPlatilloPreparado", platillo);
        Disparar("OnMezclaAprobada");

        var emp = FindFirstObjectByType<Emplatado>();
        if (emp == null) return null;
        var lista = emp.ElementosAlmacenados;
        for (int i = lista.Count - 1; i >= 0; i--) if (lista[i] != null) return lista[i];
        return null;
    }

    public IEnumerator Temblar()
    {
        Vector3 o = transform.position;
        for (float t = 0; t < 0.3f; t += Time.deltaTime)
        {
            transform.position = o + Vector3.right * Mathf.Sin(t * 60f) * 0.08f;
            yield return null;
        }
        transform.position = o;
    }

    void Disparar(string evento, params object[] args)
    {
        if (mezclador == null) return;
        var f = typeof(Mezclador).GetField(evento, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        var d = f?.GetValue(mezclador) as Delegate;
        d?.DynamicInvoke(args);
    }
}
