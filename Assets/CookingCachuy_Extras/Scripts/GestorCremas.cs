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

    [Header("Pedidos")]
    [Range(0f, 1f)] 
    public float probabilidadCremas = 0.4f;
    [Range(1, 3)] public int maxCremasPorPedido = 2;
    public bool sinCremasEnTutorial = true;

    [Header("Pago")]
    public int propinaPorCrema = 1;
    public int descuentoSiFalla = 2;

    [Header("Bandeja")]
    public Collider2D zonaBandeja;
    public Transform[] puntosBandeja = new Transform[3];
    public Sprite[] spritesPote = new Sprite[3];
    public float escalaPoteEnBandeja = 0.55f;
    public int ordenDibujo = 4;

    static readonly string[] Nombres = { "Kétchup", "Mostaza", "Mayonesa" };

    readonly Dictionary<Ticket, List<TipoCrema>> pedidas = new Dictionary<Ticket, List<TipoCrema>>();
    readonly HashSet<Ticket> revisados = new HashSet<Ticket>();
    readonly List<TipoCrema> enBandeja = new List<TipoCrema>();
    readonly GameObject[] visuales = new GameObject[3];
    readonly Queue<int> ajustesPendientes = new Queue<int>();
    SistemaRecaudacion recaudacion;
    static readonly FieldInfo campoEntradaFisica =
        typeof(GestorDePlatillos).GetField("entradaFisicaEnEmplatado", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

    void Awake()
    {
        if (Instancia == null) Instancia = this; else { Destroy(this); return; }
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
        if ((sinCremasEnTutorial && tutorial) || Random.value > probabilidadCremas) return;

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

    public bool EstaSobreBandeja(Vector2 puntoMundo) => zonaBandeja != null && zonaBandeja.OverlapPoint(puntoMundo);

    public bool Agregar(TipoCrema c)
    {
        if (enBandeja.Contains(c)) return false;
        enBandeja.Add(c);
        int i = (int)c;
        if (i < puntosBandeja.Length && puntosBandeja[i] != null && i < spritesPote.Length && spritesPote[i] != null)
        {
            var go = new GameObject("Crema_" + Nombres[i]);
            go.transform.SetParent(puntosBandeja[i], false);
            go.transform.localScale = Vector3.one * escalaPoteEnBandeja;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = spritesPote[i]; sr.sortingOrder = ordenDibujo;
            go.AddComponent<BoxCollider2D>();
            go.AddComponent<CremaEnBandeja>().tipo = c;
            visuales[i] = go;
        }
        return true;
    }

    public void Quitar(TipoCrema c)
    {
        enBandeja.Remove(c);
        int i = (int)c;
        if (visuales[i] != null) { Destroy(visuales[i]); visuales[i] = null; }
    }

    void VaciarBandeja()
    {
        enBandeja.Clear();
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
        if (ajuste != 0 && recaudacion != null) recaudacion.RecogerDinero(ajuste);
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
