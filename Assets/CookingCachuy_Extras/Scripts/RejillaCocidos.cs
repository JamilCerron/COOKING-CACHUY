using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;

public class RejillaCocidos : MonoBehaviour
{
    public static RejillaCocidos Instancia;
    public event System.Action OnCocidoRecibido;

    public Mezclador mezclador;
    public Transform[] puntos;
    public float escalaEnRejilla = 1f;
    public int ordenIngredientes = 6;
    public bool lugaresComoRejillaDeCorte = true;

    [Header("Dibujos de la rejilla (hijos de este objeto)")]
    public SpriteRenderer dibujoCoccion;
    public SpriteRenderer dibujoEmplatado;
    public float escalaBaseDibujo = 0.8f;

    Transform anclaCoccion, anclaEmplatado;
    readonly List<Transform> pendientes = new List<Transform>();
    readonly List<Vector2> lugaresCorte = new List<Vector2>();
    float escalaCorte = 1f;
    float ultimoAvisoLleno = -10f;

    void Awake()
    {
        if (Instancia == null) Instancia = this; else { Destroy(this); return; }
        var trans = FindFirstObjectByType<TransicionDeEstaciones>();
        if (trans != null)
        {
            var f = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
            anclaCoccion = typeof(TransicionDeEstaciones).GetField("anclaECoccion", f)?.GetValue(trans) as Transform;
            anclaEmplatado = typeof(TransicionDeEstaciones).GetField("anclaEnsamblado", f)?.GetValue(trans) as Transform;
        }
        if (dibujoCoccion == null) { var d = transform.Find("Dibujo"); if (d != null) dibujoCoccion = d.GetComponent<SpriteRenderer>(); }
        if (dibujoEmplatado == null) { var d = transform.Find("Dibujo (1)"); if (d != null) dibujoEmplatado = d.GetComponent<SpriteRenderer>(); }
        if (dibujoCoccion != null) dibujoCoccion.transform.SetParent(null, true);
        if (dibujoEmplatado != null) dibujoEmplatado.transform.SetParent(null, true);
        if (lugaresComoRejillaDeCorte) LeerRejillaDeCorte();
    }

    void Start()
    {
        if (GameManager.Instancia == null) return;
        GameManager.Instancia.OnNivelCargado += AlCargarNivel;
        GameManager.Instancia.OnLimpiarPartida += Vaciar;
    }

    void OnDestroy()
    {
        if (Instancia != this || GameManager.Instancia == null) return;
        GameManager.Instancia.OnNivelCargado -= AlCargarNivel;
        GameManager.Instancia.OnLimpiarPartida -= Vaciar;
    }

    void AlCargarNivel(ConfiguracionNivel nivel) => Vaciar();

    public void Vaciar()
    {
        foreach (var t in pendientes) if (t != null) Destroy(t.gameObject);
        pendientes.Clear();

        foreach (var p in puntos)
        {
            if (p == null) continue;
            for (int i = p.childCount - 1; i >= 0; i--)
            {
                var hijo = p.GetChild(i);
                hijo.SetParent(null);
                Destroy(hijo.gameObject);
            }
        }

        foreach (var suelto in FindObjectsByType<ArrastreCocido>(FindObjectsSortMode.None))
            if (suelto.transform.parent == null) Destroy(suelto.gameObject);
    }

    void LeerRejillaDeCorte()
    {
        var inv = FindFirstObjectByType<GestorInventario>();
        var corte = inv != null ? inv.Rejilla : null;
        if (corte == null) return;

        var posiciones = new List<Transform>();
        foreach (Transform h in corte) if (h.name.StartsWith("Posicion")) posiciones.Add(h);
        posiciones.Sort((a, b) => string.CompareOrdinal(a.name, b.name));
        if (posiciones.Count == 0 || puntos.Length < posiciones.Count) return;

        escalaCorte = Mathf.Max(0.01f, Mathf.Abs(corte.lossyScale.x));
        foreach (var p in posiciones) lugaresCorte.Add(p.localPosition);

        var usados = new Transform[posiciones.Count];
        for (int i = 0; i < puntos.Length; i++)
        {
            if (i < usados.Length) usados[i] = puntos[i];
            else if (puntos[i] != null) puntos[i].gameObject.SetActive(false);
        }
        puntos = usados;
    }

    void Update()
    {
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
        for (int i = pendientes.Count - 1; i >= 0; i--)
        {
            if (pendientes[i] == null) { pendientes.RemoveAt(i); continue; }
            var libre = PuntoLibre();
            if (libre == null) break;
            var t = pendientes[i]; pendientes.RemoveAt(i);
            Colocar(t, libre);
        }
    }

    void LateUpdate()
    {
        var cam = Camera.main;
        if (cam == null) return;
        bool enEmp = anclaEmplatado != null && Cerca(cam.transform.position, anclaEmplatado.position);
        var dib = enEmp ? dibujoEmplatado : dibujoCoccion;
        if (dib == null) return;
        var p = dib.transform.position; p.z = transform.position.z;
        transform.position = p;

        if (lugaresCorte.Count == 0)
        {
            transform.localScale = Vector3.one * (Mathf.Abs(dib.transform.lossyScale.x) / Mathf.Max(0.01f, escalaBaseDibujo));
            return;
        }

        transform.localScale = Vector3.one;
        Vector3 s = dib.transform.lossyScale;
        float kx = Mathf.Abs(s.x) / escalaCorte, ky = Mathf.Abs(s.y) / escalaCorte;
        bool volteado = dib.flipX ^ (s.x < 0f);
        for (int i = 0; i < puntos.Length && i < lugaresCorte.Count; i++)
        {
            if (puntos[i] == null) continue;
            Vector2 l = lugaresCorte[i];
            puntos[i].localPosition = new Vector3((volteado ? -l.x : l.x) * kx, l.y * ky, puntos[i].localPosition.z);
        }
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
        OnCocidoRecibido?.Invoke();
        var libre = PuntoLibre();
        if (libre != null) { Colocar(t, libre); return; }
        foreach (var r in t.GetComponentsInChildren<Renderer>()) r.enabled = false;
        pendientes.Add(t);
        if (Time.time - ultimoAvisoLleno > 2f)
        {
            ultimoAvisoLleno = Time.time;
            AvisoFlotante.Mostrar("¡Rejilla llena!", transform.position + Vector3.up * 1.6f, new Color(0.9f, 0.2f, 0.2f));
        }
    }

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
        t.localScale = a.escalaOriginal * escalaEnRejilla;
        a.lugar = punto; a.enPlato = false;
        int orden = ordenIngredientes + Mathf.Max(0, System.Array.IndexOf(puntos, punto));
        foreach (var r in t.GetComponentsInChildren<SpriteRenderer>()) { r.enabled = true; r.sortingOrder = orden; }
        foreach (var c in t.GetComponentsInChildren<Collider2D>()) c.enabled = true;
    }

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
