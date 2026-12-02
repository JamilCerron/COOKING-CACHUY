using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

/// El plato de la bandeja donde se arma el platillo.
/// 1) Arrastras los ingredientes cocinados aquí.
/// 2) Tocas el plato: baja la tapa (TapaPlato), se cocina y, si coincide con un pedido, sale el platillo terminado.
/// Para sacar un ingrediente del plato, arrástralo fuera (vuelve a la rejilla).
/// NO modifica los scripts del equipo: usa los mismos eventos del Mezclador.
[RequireComponent(typeof(Collider2D))]
public class PlatoArmado : MonoBehaviour
{
    public static PlatoArmado Instancia;

    public Mezclador mezclador;
    public int maximo = 6;
    public float escalaEnPlato = 0.35f;
    [Range(0.2f, 1f)] public float anchoComidaEnPlato = 0.6f;
    public int ordenIngredientes = 8;
    [Tooltip("Dónde se acomoda cada ingrediente sobre el plato.")]
    public Vector2[] acomodo =
    {
        new Vector2(-0.45f, 0.12f), new Vector2(0.45f, 0.12f), new Vector2(0f, -0.2f),
        new Vector2(-0.55f, -0.3f), new Vector2(0.55f, -0.3f), new Vector2(0f, 0.3f),
    };

    readonly List<ArrastreCocido> items = new List<ArrastreCocido>();
    Collider2D zona;
    TapaPlato tapa;
    Vector3 posicionBase;

    /// Mientras la tapa está abajo no se puede poner ni sacar nada.
    public bool Ocupado { get; set; }
    public int Cantidad => items.Count;
    public Bounds Limites => zona != null ? zona.bounds : new Bounds(transform.position, Vector3.one);

    void Awake()
    {
        if (Instancia == null) Instancia = this; else { Destroy(this); return; }
        zona = GetComponent<Collider2D>();
        posicionBase = transform.localPosition;
        if (mezclador == null) mezclador = FindFirstObjectByType<Mezclador>();
        tapa = GetComponent<TapaPlato>();
        if (tapa == null) tapa = gameObject.AddComponent<TapaPlato>();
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
        return true;
    }

    /// Saca un ingrediente del plato sin devolverlo (lo está arrastrando el jugador).
    public void Sacar(ArrastreCocido a)
    {
        if (!items.Remove(a)) return;
        a.enPlato = false;
        QuitarSpriteSuelto(a);
        Acomodar();
    }

    /// Saca un ingrediente y lo devuelve a la rejilla.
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
        for (int i = 0; i < items.Count; i++)
        {
            var t = items[i].transform;
            Vector2 o = acomodo[i % acomodo.Length];
            t.position = transform.position + new Vector3(o.x, o.y, 0f);
            bool suelto = PonerSpriteSuelto(items[i]);
            t.localScale = suelto ? EscalaSegunPlato(items[i]) : items[i].escalaOriginal * escalaEnPlato;
            foreach (var r in t.GetComponentsInChildren<SpriteRenderer>()) r.sortingOrder = ordenIngredientes + i;
        }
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

    // ---------- tocar el plato = tapar y cocinar ----------
    public void Tocar()
    {
        if (Ocupado) return;
        Vector3 aviso = transform.position + Vector3.up * 1.2f;
        if (HayPlatoListo) { AvisoFlotante.Mostrar("Ya hay un plato listo", aviso, new Color(0.9f, 0.2f, 0.2f)); return; }
        if (items.Count == 0) { AvisoFlotante.Mostrar("Pon ingredientes en el plato", aviso, new Color(0.9f, 0.6f, 0.1f)); return; }
        tapa.Tapar(this);
    }

    /// Por compatibilidad con el botón MEZCLAR.
    public bool Mezclar() { Tocar(); return true; }

    /// ¿Lo que hay en el plato coincide con algún pedido? (misma regla que el mezclador)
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

    /// Cambia los ingredientes por el platillo terminado. Devuelve el plato físico que creó Emplatado.
    public Transform Completar(Platillo platillo)
    {
        foreach (var it in items) if (it != null) Destroy(it.gameObject);
        items.Clear();
        // los mismos avisos que mandaba el mezclador: Emplatado crea el plato y GestorDePlatillos lo registra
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
