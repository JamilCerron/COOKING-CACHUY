using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

/// El plato de la bandeja donde se arma el platillo.
/// Arrastras los ingredientes cocinados aquí; cuando coinciden con la receta de un plato pedido,
/// se transforma en el platillo terminado (lo crea Emplatado, igual que antes lo hacía el mezclador).
/// Tocar un ingrediente del plato lo devuelve a la rejilla.
/// NO modifica los scripts del equipo: usa los mismos eventos del Mezclador.
[RequireComponent(typeof(Collider2D))]
public class PlatoArmado : MonoBehaviour
{
    public static PlatoArmado Instancia;

    public Mezclador mezclador;
    public int maximo = 6;
    public float escalaEnPlato = 0.35f;
    public int ordenIngredientes = 8;
    [Tooltip("Dónde se acomoda cada ingrediente sobre el plato.")]
    public Vector2[] acomodo =
    {
        new Vector2(-0.45f, 0.12f), new Vector2(0.45f, 0.12f), new Vector2(0f, -0.2f),
        new Vector2(-0.55f, -0.3f), new Vector2(0.55f, -0.3f), new Vector2(0f, 0.3f),
    };

    readonly List<ArrastreCocido> items = new List<ArrastreCocido>();
    Collider2D zona;

    void Awake()
    {
        if (Instancia == null) Instancia = this; else { Destroy(this); return; }
        zona = GetComponent<Collider2D>();
        if (mezclador == null) mezclador = FindFirstObjectByType<Mezclador>();
    }

    public bool EstaSobre(Vector2 p) => zona != null && zona.OverlapPoint(p);

    public bool Agregar(ArrastreCocido a)
    {
        if (GestorDePlatillos.Instancia != null && GestorDePlatillos.Instancia.platilloEnEmplatado != null)
        {
            AvisoFlotante.Mostrar("Ya hay un plato listo", transform.position + Vector3.up, new Color(0.9f, 0.2f, 0.2f));
            return false;
        }
        if (items.Count >= maximo) return false;

        items.Add(a);
        a.enPlato = true; a.lugar = null;
        a.transform.SetParent(transform, true);
        Acomodar();
        Revisar();
        return true;
    }

    public void Quitar(ArrastreCocido a)
    {
        if (!items.Remove(a)) return;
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
            t.localScale = items[i].escalaOriginal * escalaEnPlato;
            foreach (var r in t.GetComponentsInChildren<SpriteRenderer>()) r.sortingOrder = ordenIngredientes + i;
        }
    }

    // ---------- ¿coincide con algún plato pedido? (misma regla que el mezclador) ----------
    void Revisar()
    {
        var g = GestorDePlatillos.Instancia;
        if (g == null) return;
        var ings = new List<Ingrediente>();
        foreach (var it in items) { var i = it.GetComponent<Ingrediente>(); if (i != null) ings.Add(i); }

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
            if (ok && resta.Count == 0) { Completar(platillo); return; }
        }
    }

    void Completar(Platillo platillo)
    {
        foreach (var it in items) if (it != null) Destroy(it.gameObject);
        items.Clear();
        // los mismos avisos que mandaba el mezclador: Emplatado crea el plato y GestorDePlatillos lo registra
        Disparar("OnPlatilloPreparado", platillo);
        Disparar("OnMezclaAprobada");
        AvisoFlotante.Mostrar("¡Plato listo!", transform.position + Vector3.up * 1.2f, new Color(0.2f, 0.75f, 0.25f));
    }

    void Disparar(string evento, params object[] args)
    {
        if (mezclador == null) return;
        var f = typeof(Mezclador).GetField(evento, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        var d = f?.GetValue(mezclador) as Delegate;
        d?.DynamicInvoke(args);
    }
}
