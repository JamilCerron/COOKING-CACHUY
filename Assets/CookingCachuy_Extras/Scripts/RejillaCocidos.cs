using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;

/// Rejilla de ingredientes ya cocinados (como la rejilla de cortados).
///  - En Cocción está al lado de las ollas: al tocar la olla/sartén con la comida lista, cae aquí.
///  - Al ir a Emplatado, la rejilla viaja contigo (a la izquierda) y desde ahí arrastras cada cosa al plato.
/// NO modifica los scripts del equipo: Cocinador sigue mandando lo cocido al Mezclador,
/// y esta rejilla lo saca de ahí apenas llega (el mezclador queda escondido).
public class RejillaCocidos : MonoBehaviour
{
    public static RejillaCocidos Instancia;

    [Tooltip("El mezclador de la escena (de ahí se toma lo que va llegando).")]
    public Mezclador mezclador;
    [Tooltip("Lugares de la rejilla (hijos de este objeto).")]
    public Transform[] puntos;
    [Tooltip("Tamaño de los ingredientes sobre la rejilla.")]
    public float escalaIngrediente = 0.45f;
    public int ordenIngredientes = 6;

    [Header("Dónde está en cada estación")]
    [Tooltip("Marcas editables en la escena (se ven sin Play). Si están puestas, mandan sobre los números de abajo.")]
    public PuntoRejilla puntoCoccion;
    public PuntoRejilla puntoEmplatado;
    [Tooltip("Tamaño del dibujo cuando la escala de la marca es 1 (la rejilla de verdad se agranda igual que la marca).")]
    public float escalaBaseDibujo = 0.8f;
    [Header("Si no hay marcas: posición desde el centro de la cámara")]
    public Vector2 enCoccion = new Vector2(6.85f, -1.47f);
    public Vector2 enEmplatado = new Vector2(-6.6f, -2.4f);
    [Tooltip("Voltea el dibujo de la rejilla en Emplatado para que calce con la mesa.")]
    public bool voltearEnEmplatado = true;
    public SpriteRenderer dibujo;

    Transform anclaCoccion, anclaEmplatado;
    readonly List<Transform> pendientes = new List<Transform>();
    float ultimoAvisoLleno = -10f;

    void Awake()
    {
        if (Instancia == null) Instancia = this; else { Destroy(this); return; }
        if (dibujo == null) { var d = transform.Find("Dibujo"); if (d != null) dibujo = d.GetComponent<SpriteRenderer>(); }
        var trans = FindFirstObjectByType<TransicionDeEstaciones>();
        if (trans != null)
        {
            var f = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
            anclaCoccion = typeof(TransicionDeEstaciones).GetField("anclaECoccion", f)?.GetValue(trans) as Transform;
            anclaEmplatado = typeof(TransicionDeEstaciones).GetField("anclaEnsamblado", f)?.GetValue(trans) as Transform;
        }
    }

    void Update()
    {
        // 1. lo que llega al mezclador viene a la rejilla
        if (mezclador != null && mezclador.ElementosAlmacenados.Count > 0)
        {
            var llegados = new List<Transform>(mezclador.ElementosAlmacenados);
            foreach (var t in llegados)
            {
                if (t == null) continue;
                mezclador.RetirarElemento(t);
                Recibir(t);
            }
        }
        // 2. si hay espacio, entran los que esperaban
        for (int i = pendientes.Count - 1; i >= 0; i--)
        {
            if (pendientes[i] == null) { pendientes.RemoveAt(i); continue; }
            var libre = PuntoLibre();
            if (libre == null) break;
            var t = pendientes[i]; pendientes.RemoveAt(i);
            Colocar(t, libre);
        }
    }

    // 3. viaja con la cámara entre Cocción y Emplatado
    void LateUpdate()
    {
        var cam = Camera.main;
        if (cam == null) return;
        Vector3 p = transform.position;
        bool enEmp = anclaEmplatado != null && Cerca(cam.transform.position, anclaEmplatado.position);
        var marca = enEmp ? puntoEmplatado : puntoCoccion;
        if (marca != null)
        {
            p = marca.transform.position;
            transform.localScale = marca.transform.lossyScale / Mathf.Max(0.01f, escalaBaseDibujo);
            if (dibujo != null) { dibujo.flipX = marca.Volteado; dibujo.transform.localScale = Vector3.one * escalaBaseDibujo; }
        }
        else
        {
            if (enEmp) p = anclaEmplatado.position + (Vector3)enEmplatado;
            else if (anclaCoccion != null) p = anclaCoccion.position + (Vector3)enCoccion;
            if (dibujo != null) dibujo.flipX = enEmp && voltearEnEmplatado;
        }
        p.z = transform.position.z;
        transform.position = p;
    }

    static bool Cerca(Vector3 a, Vector3 b) => Mathf.Abs(a.x - b.x) < 0.5f && Mathf.Abs(a.y - b.y) < 0.5f;

    Transform PuntoLibre()
    {
        foreach (var p in puntos) if (p != null && p.childCount == 0) return p;
        return null;
    }

    public bool HayLugar => PuntoLibre() != null;

    public void Recibir(Transform t)
    {
        Preparar(t);
        var libre = PuntoLibre();
        if (libre != null) { Colocar(t, libre); return; }
        // llena: espera escondido hasta que haya lugar
        foreach (var r in t.GetComponentsInChildren<Renderer>()) r.enabled = false;
        pendientes.Add(t);
        if (Time.time - ultimoAvisoLleno > 2f)
        {
            ultimoAvisoLleno = Time.time;
            AvisoFlotante.Mostrar("¡Rejilla llena!", transform.position + Vector3.up * 1.6f, new Color(0.9f, 0.2f, 0.2f));
        }
    }

    /// Vuelve a la rejilla (desde el plato). Si no hay lugar, se bota.
    public void Devolver(Transform t)
    {
        var libre = PuntoLibre();
        if (libre == null) { Destroy(t.gameObject); return; }
        Colocar(t, libre);
    }

    public void VolverASuLugar(ArrastreCocido a)
    {
        if (a.lugar != null && a.lugar.childCount == 0) Colocar(a.transform, a.lugar);
        else Devolver(a.transform);
    }

    void Colocar(Transform t, Transform punto)
    {
        var a = t.GetComponent<ArrastreCocido>();
        t.SetParent(punto, false);
        t.localPosition = Vector3.zero;
        t.localScale = a.escalaOriginal * escalaIngrediente;
        a.lugar = punto; a.enPlato = false;
        foreach (var r in t.GetComponentsInChildren<SpriteRenderer>()) { r.enabled = true; r.sortingOrder = ordenIngredientes; }
        foreach (var c in t.GetComponentsInChildren<Collider2D>()) c.enabled = true;
    }

    // apaga el arrastre del equipo (que llevaría el ingrediente a la olla, etc.) y pone el nuestro
    void Preparar(Transform t)
    {
        if (t.GetComponent<ArrastreCocido>() != null) return;
        foreach (var mb in t.GetComponents<MonoBehaviour>())
        {
            if (mb is SpritesPorEstado) continue;
            if (mb is IBeginDragHandler || mb is IDragHandler || mb is IEndDragHandler || mb is IPointerClickHandler || mb is IPointerDownHandler)
                mb.enabled = false;
        }
        var a = t.gameObject.AddComponent<ArrastreCocido>();
        a.escalaOriginal = t.localScale;
    }
}
