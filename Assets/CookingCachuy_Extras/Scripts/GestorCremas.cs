using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public enum TipoCrema { Ketchup = 0, Mostaza = 1, Mayonesa = 2 }

public class GestorCremas : MonoBehaviour
{
    public static GestorCremas Instancia;
    public event System.Action<TipoCrema> OnCremaAgregada;

    [Header("Pedidos")]
    [Range(0f, 1f)] 
    public float probabilidadCremas = 0.4f;
    [Range(1, 3)] public int maxCremasPorPedido = 2;
    public bool sinCremasEnTutorial = true;
    public TipoCrema cremaTutorial = TipoCrema.Mayonesa;

    [Header("Pago")]
    public int propinaPorCrema = 1;
    public int descuentoSiFalla = 2;

    [Header("Bandeja")]
    public Collider2D zonaBandeja;
    public Transform[] puntosBandeja = new Transform[3];
    public Sprite[] spritesPote = new Sprite[3];
    public float escalaPoteEnBandeja = 0.55f;
    public int ordenDibujo = 4;
    public bool lugarLibre = true;
    public int ordenDibujoLibre = 56;
    public float margenBorde = 0.15f;
    public float holguraZona = 0.3f;
    public float radioPote = 0.25f;

    static readonly string[] Nombres = { "Kétchup", "Mostaza", "Mayonesa" };

    readonly Dictionary<Ticket, List<TipoCrema>> pedidas = new Dictionary<Ticket, List<TipoCrema>>();
    readonly HashSet<Ticket> revisados = new HashSet<Ticket>();
    readonly List<TipoCrema> enBandeja = new List<TipoCrema>();
    readonly GameObject[] visuales = new GameObject[3];
    readonly int[] slotDeCrema = { -1, -1, -1 };
    readonly Queue<int> ajustesPendientes = new Queue<int>();
    SistemaRecaudacion recaudacion;
    static readonly FieldInfo campoEntradaFisica =
        typeof(GestorDePlatillos).GetField("entradaFisicaEnEmplatado", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

    [Header("Audio")]
    public ReproductorSFX reproductor;
    public AudioClip clipColocarBotella;
    public AudioClip clipEcharCrema;
    public AudioClip clip_TocarVentanilla;


    void Awake()
    {
        if (Instancia == null) Instancia = this; else { Destroy(this); return; }
    }

    void Start()
    {
        if (GameManager.Instancia != null) GameManager.Instancia.OnLimpiarPartida += LimpiarAlReiniciar;
    }

    void OnDestroy()
    {
        if (GameManager.Instancia != null) GameManager.Instancia.OnLimpiarPartida -= LimpiarAlReiniciar;
    }

    void LimpiarAlReiniciar()
    {
        pedidas.Clear();
        ajustesPendientes.Clear();
        VaciarBandeja();
    }

    void OnEnable() { Cliente.OnPlatilloEntregado += AplicarAjuste; }
    void OnDisable() { Cliente.OnPlatilloEntregado -= AplicarAjuste; }

    void Update()
    {
        if (recaudacion == null) recaudacion = FindFirstObjectByType<SistemaRecaudacion>();

        if (campoEntradaFisica != null && GestorDePlatillos.Instancia != null)
        {
            var ent = campoEntradaFisica.GetValue(GestorDePlatillos.Instancia) as GameObject;
            if (ent != null && ent.GetComponent<QuitarEntradaServida>() == null)
            {
                if (ent.GetComponentInChildren<Collider2D>() == null) ent.AddComponent<BoxCollider2D>();
                ent.AddComponent<QuitarEntradaServida>();
            }
        }

        var pc = PortaComandas.Instancia;
        if (pc == null) return;
        foreach (var t in pc.ObtenerTickets()) RevisarTicketNuevo(t);
        if (pc.TicketActivo != null) RevisarTicketNuevo(pc.TicketActivo);
    }

    void RevisarTicketNuevo(Ticket t)
    {
        if (t == null || revisados.Contains(t)) return;
        var tmp = t.GetComponentInChildren<TextMeshProUGUI>(true);
        if (tmp == null || string.IsNullOrWhiteSpace(tmp.text)) return;
        revisados.Add(t);

        bool tutorial = TutorialManager.Instancia != null && TutorialManager.Instancia.enTutorial;
        if (tutorial)
        {
            pedidas[t] = new List<TipoCrema> { cremaTutorial };
            tmp.text += "\n+" + Nombres[(int)cremaTutorial];
            return;
        }
        if (Random.value > probabilidadCremas) return;

        var opciones = new List<TipoCrema> { TipoCrema.Ketchup, TipoCrema.Mostaza, TipoCrema.Mayonesa };
        int n = Random.Range(1, maxCremasPorPedido + 1);
        var lista = new List<TipoCrema>();
        for (int i = 0; i < n && opciones.Count > 0; i++)
        {
            int k = Random.Range(0, opciones.Count);
            lista.Add(opciones[k]); opciones.RemoveAt(k);
        }
        lista.Sort();
        pedidas[t] = lista;
        foreach (var c in lista) tmp.text += "\n+" + Nombres[(int)c];
    }

    public bool Tiene(TipoCrema c) => enBandeja.Contains(c);

    public static string NombreCrema(TipoCrema c) => Nombres[(int)c];

    public bool EstaSobreBandeja(Vector2 puntoMundo) => zonaBandeja != null && zonaBandeja.OverlapPoint(puntoMundo);

    public bool Agregar(TipoCrema c) => Agregar(c, null);

    public Vector3 AjustarALaBandeja(Vector3 p)
    {
        Bounds z = ZonaCremas();
        p.x = Mathf.Clamp(p.x, z.min.x, z.max.x);
        p.y = Mathf.Clamp(p.y, z.min.y, z.max.y);

        var plato = PlatoArmado.Instancia;
        if (plato != null)
        {
            Bounds l = plato.Limites;
            l.Expand(new Vector3(radioPote * 2f, radioPote * 2f, 0f));
            if (p.x > l.min.x && p.x < l.max.x && p.y > l.min.y && p.y < l.max.y)
            {
                float derecha = l.max.x - p.x, arriba = l.max.y - p.y;
                if (derecha <= arriba && l.max.x <= z.max.x) p.x = l.max.x;
                else p.y = Mathf.Min(l.max.y, z.max.y);
            }
        }
        return p;
    }

    Bounds ZonaCremas()
    {
        Bounds bandeja = zonaBandeja != null ? zonaBandeja.bounds : new Bounds(transform.position, Vector3.one * 2f);
        float mx = Mathf.Min(margenBorde, bandeja.extents.x), my = Mathf.Min(margenBorde, bandeja.extents.y);
        Vector2 bMin = new Vector2(bandeja.min.x + mx, bandeja.min.y + my);
        Vector2 bMax = new Vector2(bandeja.max.x - mx, bandeja.max.y - my);

        bool hay = false;
        Bounds zona = new Bounds();
        foreach (var punto in puntosBandeja)
        {
            if (punto == null) continue;
            if (!hay) { zona = new Bounds(punto.position, Vector3.zero); hay = true; }
            else zona.Encapsulate(punto.position);
        }
        if (!hay) return new Bounds((bMin + bMax) * 0.5f, bMax - bMin);

        Vector2 zMin = new Vector2(Mathf.Max(zona.min.x - holguraZona, bMin.x), Mathf.Max(zona.min.y - holguraZona, bMin.y));
        Vector2 zMax = new Vector2(Mathf.Min(zona.max.x + holguraZona, bMax.x), Mathf.Min(zona.max.y + holguraZona, bMax.y));
        return new Bounds((zMin + zMax) * 0.5f, zMax - zMin);
    }

    void OnDrawGizmosSelected()
    {
        Bounds z = ZonaCremas();
        Gizmos.color = new Color(1f, 0.8f, 0.1f, 0.8f);
        Gizmos.DrawWireCube(z.center, z.size);
    }

    public bool SlotOcupado(int slot) => System.Array.IndexOf(slotDeCrema, slot) >= 0;

    int SlotMasCercano(Vector3 p, int propio)
    {
        int mejor = -1;
        float dist = float.MaxValue;
        for (int i = 0; i < puntosBandeja.Length; i++)
        {
            if (puntosBandeja[i] == null) continue;
            if (i != propio && SlotOcupado(i)) continue;
            float d = Vector2.Distance(p, puntosBandeja[i].position);
            if (d < dist) { dist = d; mejor = i; }
        }
        return mejor;
    }

    public bool Agregar(TipoCrema c, Vector3? posicion)
    {
        if (enBandeja.Contains(c)) return false;
        int i = (int)c;
        if (i >= spritesPote.Length || spritesPote[i] == null) return false;

        int slot;
        if (lugarLibre && posicion.HasValue) slot = SlotMasCercano(posicion.Value, -1);
        else slot = (i < puntosBandeja.Length && puntosBandeja[i] != null && !SlotOcupado(i)) ? i : -1;

        if (slot < 0)
        {
            MostrarAviso("Sin espacio", false);
            return false;
        }

        enBandeja.Add(c);
        slotDeCrema[i] = slot;

        var go = new GameObject("Crema_" + Nombres[i]);
        go.transform.SetParent(puntosBandeja[slot], false);
        go.transform.localPosition = Vector3.zero;
        go.transform.localScale = Vector3.one * escalaPoteEnBandeja;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = spritesPote[i];
        sr.sortingOrder = lugarLibre ? ordenDibujoLibre : ordenDibujo;
        go.AddComponent<BoxCollider2D>();
        var crema = go.AddComponent<CremaEnBandeja>();
        crema.tipo = c;
        visuales[i] = go;
        crema.ReproducirSonidoColocarYEchar();
        OnCremaAgregada?.Invoke(c);
        return true;
    }

    public void Mover(TipoCrema c, Vector3 posicion)
    {
        int i = (int)c;
        if (visuales[i] == null) return;
        int actual = slotDeCrema[i];
        int nuevo = lugarLibre ? SlotMasCercano(posicion, actual) : actual;
        if (nuevo < 0) nuevo = actual;
        if (nuevo >= 0 && puntosBandeja[nuevo] != null)
        {
            slotDeCrema[i] = nuevo;
            visuales[i].transform.SetParent(puntosBandeja[nuevo], false);
            visuales[i].transform.localPosition = Vector3.zero;
        }
    }

    public void Quitar(TipoCrema c)
    {
        enBandeja.Remove(c);
        int i = (int)c;
        slotDeCrema[i] = -1;
        if (visuales[i] != null) { Destroy(visuales[i]); visuales[i] = null; }
        reproductor.ReproducirSFX_Corto(clipColocarBotella);
    }

    public List<TipoCrema> CremasEnBandeja() => new List<TipoCrema>(enBandeja);

    public Sprite SpritePote(TipoCrema c) => (int)c < spritesPote.Length ? spritesPote[(int)c] : null;

    public void CremasDeMesa(int mesa, List<TipoCrema> destino)
    {
        destino.Clear();
        foreach (var par in pedidas)
            if (par.Key != null && par.Key.mesaAsignada == mesa) { destino.AddRange(par.Value); return; }
    }

    public List<TipoCrema> TomarPedidoDeMesa(int mesa)
    {
        Ticket clave = null;
        foreach (var t in pedidas.Keys)
            if (t != null && t.mesaAsignada == mesa) { clave = t; break; }
        if (clave == null) return new List<TipoCrema>();
        var lista = pedidas[clave];
        pedidas.Remove(clave);
        return lista;
    }

    public int AjustePorCremas(List<TipoCrema> pedido, List<TipoCrema> servidas)
    {
        if (pedido.Count == 0 && servidas.Count == 0) return 0;
        bool igual = pedido.Count == servidas.Count;
        if (igual) foreach (var c in pedido) if (!servidas.Contains(c)) { igual = false; break; }
        return igual ? propinaPorCrema * pedido.Count : -descuentoSiFalla;
    }

    public void VaciarBandeja()
    {
        enBandeja.Clear();
        for (int i = 0; i < slotDeCrema.Length; i++) slotDeCrema[i] = -1;
        for (int i = 0; i < visuales.Length; i++) if (visuales[i] != null) { Destroy(visuales[i]); visuales[i] = null; }
    }

    public void TicketEntregado(Ticket t)
    {
        var pedido = (t != null && pedidas.TryGetValue(t, out var l)) ? l : new List<TipoCrema>();

        bool igual = pedido.Count == enBandeja.Count;
        if (igual) foreach (var c in pedido) if (!enBandeja.Contains(c)) { igual = false; break; }

        int ajuste = 0;
        if (pedido.Count > 0 || enBandeja.Count > 0)
            ajuste = igual ? propinaPorCrema * pedido.Count : -descuentoSiFalla;

        ajustesPendientes.Enqueue(ajuste);
        if (ajuste != 0) MostrarAviso(ajuste > 0 ? $"+S/{ajuste} cremas" : $"-S/{-ajuste} cremas", ajuste > 0);

        if (t != null) pedidas.Remove(t);
        VaciarBandeja();
    }

    void AplicarAjuste(int precio)
    {
        if (ajustesPendientes.Count == 0) return;
        int ajuste = ajustesPendientes.Dequeue();
        if (ajuste < 0) ajuste = Mathf.Max(ajuste, -precio);
        if (ajuste != 0 && recaudacion != null) recaudacion.EmpezarARecogerDinero(ajuste);
    }

    void MostrarAviso(string texto, bool bien)
    {
        Vector3 pos = zonaBandeja != null ? zonaBandeja.bounds.center + Vector3.up * 1.6f : transform.position;
        var go = new GameObject("AvisoCremas");
        go.transform.position = pos;
        var tmp = go.AddComponent<TextMeshPro>();
        tmp.text = texto;
        tmp.fontSize = 5;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = bien ? new Color(0.2f, 0.75f, 0.25f) : new Color(0.9f, 0.2f, 0.2f);
        tmp.sortingOrder = 60;
        StartCoroutine(SubirYDesaparecer(tmp));
    }

    IEnumerator SubirYDesaparecer(TextMeshPro tmp)
    {
        float t = 0;
        Vector3 ini = tmp.transform.position;
        Color c = tmp.color;
        while (t < 1.2f && tmp != null)
        {
            t += Time.deltaTime;
            tmp.transform.position = ini + Vector3.up * (t * 0.8f);
            c.a = Mathf.Clamp01(1.5f - t * 1.25f); tmp.color = c;
            yield return null;
        }
        if (tmp != null) Destroy(tmp.gameObject);
    }
}
