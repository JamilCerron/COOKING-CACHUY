using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PedidoSobreCliente : MonoBehaviour
{
    [Header("Sprites (vacío = los de Resources/Clientes)")]
    public Sprite nubePedido;
    public Sprite nubeBarra;
    public Sprite barraFondo;
    public Sprite barraVerde;
    public Sprite barraNaranja;
    public Sprite barraRojo;
    public Sprite[] platos;

    [Header("Tamaño y posición")]
    public float escala = 1f;
    public bool sobreLaMesa = true;
    public float separacionMesa = 0.08f;
    public Vector2 ajusteSobreMesa = Vector2.zero;
    public float separacionCabeza = 0.05f;
    public Vector2 posicionPlato = new Vector2(0f, 0.585f);
    public float anchoPlato = 0.9f;
    public float altoMaximoPlato = 0.6f;
    public Vector2 posicionBarra = new Vector2(-0.4575f, 0.1875f);
    public float bordeBarra = 0.015f;
    public int ordenDibujo = 75;

    [Header("Colores de la barra")]
    [Range(0f, 1f)] public float verdeDesde = 0.6f;
    [Range(0f, 1f)] public float naranjaDesde = 0.3f;

    [Header("Limpiar lo anterior")]
    public bool ocultarEmojisDeMesa = true;
    public bool ocultarTextosDeMesa = true;

    static readonly FieldInfo campoTranscurrido =
        typeof(Cliente).GetField("tiempoTranscurrido", BindingFlags.Instance | BindingFlags.NonPublic);
    static readonly FieldInfo campoEspera =
        typeof(Cliente).GetField("tiempoEsperaPlatillo", BindingFlags.Instance | BindingFlags.NonPublic);
    static readonly FieldInfo campoMesaObjetivo =
        typeof(Cliente).GetField("mesaObjetivo", BindingFlags.Instance | BindingFlags.NonPublic);
    static readonly FieldInfo campoEsperandoPaciencia =
        typeof(PacienciaClientes).GetField("esperando", BindingFlags.Instance | BindingFlags.NonPublic);
    static readonly FieldInfo campoEmocion =
        typeof(Cliente).GetField("estadoEmocionalActual", BindingFlags.Instance | BindingFlags.NonPublic);
    static readonly FieldInfo campoTextosMesa =
        typeof(HUD).GetField("mesasTM", BindingFlags.Instance | BindingFlags.NonPublic);

    static bool suscrito;

    class Vista
    {
        public GameObject raiz;
        public SpriteRenderer nube;
        public SpriteRenderer plato;
        public SpriteRenderer fondo;
        public SpriteRenderer relleno;
        public Platillo platillo;
        public SpriteRenderer mesa;
        public bool conPlato;
        public float cambio;
    }

    readonly Dictionary<Cliente, Vista> vistas = new Dictionary<Cliente, Vista>();
    readonly Dictionary<Platillo, Sprite> spritesPlato = new Dictionary<Platillo, Sprite>();
    readonly List<Cliente> quitar = new List<Cliente>();
    readonly Dictionary<Cliente, bool> faseAnterior = new Dictionary<Cliente, bool>();
    Cliente[] clientes = new Cliente[0];
    PacienciaClientes paciencia;
    float proximaBusqueda;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Iniciar()
    {
        if (!suscrito)
        {
            suscrito = true;
            SceneManager.sceneLoaded += (escena, modo) => Asegurar();
        }
        Asegurar();
    }

    static void Asegurar()
    {
        if (FindAnyObjectByType<PedidoSobreCliente>() != null) return;
        new GameObject("PedidosSobreClientes").AddComponent<PedidoSobreCliente>();
    }

    void Awake()
    {
        Sprite[] nubes = Resources.LoadAll<Sprite>("Clientes/nube");
        if (nubePedido == null) nubePedido = Buscar(nubes, "nube_pedido");
        if (nubeBarra == null) nubeBarra = Buscar(nubes, "nube_barra");

        Sprite[] barras = Resources.LoadAll<Sprite>("Clientes/barra");
        if (barraFondo == null) barraFondo = Buscar(barras, "barra_fondo");
        if (barraVerde == null) barraVerde = Buscar(barras, "barra_verde");
        if (barraNaranja == null) barraNaranja = Buscar(barras, "barra_naranja");
        if (barraRojo == null) barraRojo = Buscar(barras, "barra_rojo");

        if (platos == null || platos.Length == 0) platos = Resources.LoadAll<Sprite>("Clientes/platos_pedido");
    }

    static Sprite Buscar(Sprite[] lista, string nombre)
    {
        if (lista == null) return null;
        foreach (Sprite s in lista)
            if (s != null && s.name == nombre) return s;
        return null;
    }

    void LateUpdate()
    {
        if (Time.time >= proximaBusqueda)
        {
            proximaBusqueda = Time.time + 0.25f;
            clientes = FindObjectsByType<Cliente>(FindObjectsSortMode.None);
            if (paciencia == null) paciencia = FindAnyObjectByType<PacienciaClientes>();
            if (ocultarEmojisDeMesa) OcultarEmojis();
            if (ocultarTextosDeMesa) OcultarTextos();
        }

        foreach (Cliente c in clientes)
        {
            if (c == null) continue;
            Cliente.EstadoEspera estado = c.ObtenerEstadoEspera();
            bool sentado = estado == Cliente.EstadoEspera.ListoParaOrdenar;
            bool esperando = estado == Cliente.EstadoEspera.EsperandoPlatillo && c.PlatilloPedido != null;

            if (!c.isActiveAndEnabled || (!sentado && !esperando))
            {
                Quitar(c);
                continue;
            }

            if (!vistas.TryGetValue(c, out Vista v) || v.raiz == null)
            {
                v = Crear(c);
                vistas[c] = v;
            }
            Actualizar(c, v, esperando);
        }

        quitar.Clear();
        foreach (var par in vistas)
            if (par.Key == null || par.Value.raiz == null || System.Array.IndexOf(clientes, par.Key) < 0) quitar.Add(par.Key);
        foreach (Cliente c in quitar) Quitar(c);
    }

    Vista Crear(Cliente c)
    {
        Vista v = new Vista();
        v.raiz = new GameObject("PedidoCliente");
        v.nube = NuevoRenderer("Nube", v.raiz.transform, ordenDibujo);
        v.plato = NuevoRenderer("Plato", v.raiz.transform, ordenDibujo + 1);
        v.fondo = NuevoRenderer("BarraFondo", v.raiz.transform, ordenDibujo + 1);
        v.relleno = NuevoRenderer("BarraRelleno", v.raiz.transform, ordenDibujo + 2);
        v.fondo.sprite = barraFondo;
        v.fondo.transform.localPosition = posicionBarra;
        v.relleno.transform.localPosition = posicionBarra + new Vector2(bordeBarra, 0f);
        v.conPlato = false;
        v.nube.sprite = nubeBarra;
        v.plato.enabled = false;
        v.cambio = Time.time;
        v.mesa = RendererMesa(c);

        SpriteRenderer srCliente = c.GetComponent<SpriteRenderer>();
        if (srCliente != null)
            foreach (SpriteRenderer sr in v.raiz.GetComponentsInChildren<SpriteRenderer>(true))
                sr.sortingLayerID = srCliente.sortingLayerID;
        return v;
    }

    SpriteRenderer NuevoRenderer(string nombre, Transform padre, int orden)
    {
        GameObject go = new GameObject(nombre);
        go.transform.SetParent(padre, false);
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sortingOrder = orden;
        return sr;
    }

    void Actualizar(Cliente c, Vista v, bool esperando)
    {
        if (esperando != v.conPlato)
        {
            v.conPlato = esperando;
            v.nube.sprite = esperando ? nubePedido : nubeBarra;
            v.plato.enabled = esperando;
            v.cambio = Time.time;
        }

        if (esperando && v.platillo != c.PlatilloPedido)
        {
            v.platillo = c.PlatilloPedido;
            Sprite s = SpritePlato(v.platillo);
            v.plato.sprite = s;
            if (s != null)
            {
                Vector2 tam = s.bounds.size;
                float k = Mathf.Min(anchoPlato / Mathf.Max(0.0001f, tam.x), altoMaximoPlato / Mathf.Max(0.0001f, tam.y));
                v.plato.transform.localScale = Vector3.one * k;
                v.plato.transform.localPosition = posicionPlato - (Vector2)s.bounds.center * k;
            }
        }

        float resto = esperando ? RestoPlato(c) : RestoSentado(c);
        v.relleno.sprite = resto > verdeDesde ? barraVerde : (resto > naranjaDesde ? barraNaranja : barraRojo);
        v.relleno.enabled = resto > 0.001f;
        v.relleno.transform.localScale = new Vector3(resto, 1f, 1f);
        SincronizarCara(c, resto, esperando);

        if (sobreLaMesa && v.mesa != null)
        {
            Bounds m = v.mesa.bounds;
            v.raiz.transform.position = new Vector3(m.center.x + ajusteSobreMesa.x, m.max.y + separacionMesa + ajusteSobreMesa.y, c.transform.position.z - 0.1f);
        }
        else
        {
            SpriteRenderer srCliente = c.GetComponent<SpriteRenderer>();
            Vector3 basePos = c.transform.position;
            if (srCliente != null)
            {
                Bounds b = srCliente.bounds;
                basePos = new Vector3(b.center.x, b.max.y, basePos.z);
            }
            v.raiz.transform.position = new Vector3(basePos.x, basePos.y + separacionCabeza, basePos.z - 0.1f);
        }

        float t = Time.time - v.cambio;
        float pop = 1f;
        if (t < 0.18f)
        {
            float k = t / 0.18f;
            pop = k < 0.7f ? Mathf.Lerp(0.3f, 1.12f, k / 0.7f) : Mathf.Lerp(1.12f, 1f, (k - 0.7f) / 0.3f);
        }
        v.raiz.transform.localScale = Vector3.one * escala * pop;
    }

    void SincronizarCara(Cliente c, float resto, bool esperando)
    {
        if (campoEmocion == null) return;
        Cliente.EstadoEmocional deseada = resto > verdeDesde ? Cliente.EstadoEmocional.Feliz
            : (resto > naranjaDesde ? Cliente.EstadoEmocional.Impaciente : Cliente.EstadoEmocional.Enojado);
        Cliente.EstadoEmocional actual = (Cliente.EstadoEmocional)campoEmocion.GetValue(c);

        bool cambioDeFase = !faseAnterior.TryGetValue(c, out bool antes) || antes != esperando;
        faseAnterior[c] = esperando;
        if (!cambioDeFase && deseada < actual) deseada = actual;
        if (deseada == actual && !cambioDeFase) return;

        campoEmocion.SetValue(c, deseada);
        var anim = c.GetComponent<ClienteAnimacion>();
        if (anim != null) anim.CambiarEmocion(deseada);
    }

    SpriteRenderer RendererMesa(Cliente c)
    {
        if (campoMesaObjetivo == null) return null;
        Transform punto = campoMesaObjetivo.GetValue(c) as Transform;
        if (punto == null) return null;
        Mesa mesa = punto.GetComponentInParent<Mesa>();
        if (mesa != null)
        {
            SpriteRenderer sr = mesa.GetComponent<SpriteRenderer>();
            if (sr != null) return sr;
        }
        return punto.parent != null ? punto.parent.GetComponent<SpriteRenderer>() : null;
    }

    float RestoPlato(Cliente c)
    {
        if (campoTranscurrido == null || campoEspera == null) return 1f;
        float total = System.Convert.ToSingle(campoEspera.GetValue(c));
        float pasado = System.Convert.ToSingle(campoTranscurrido.GetValue(c));
        if (total <= 0f) return 1f;
        return Mathf.Clamp01(1f - pasado / total);
    }

    float RestoSentado(Cliente c)
    {
        if (paciencia == null || campoEsperandoPaciencia == null || paciencia.tiempoMaximo <= 0f) return 1f;
        if (!(campoEsperandoPaciencia.GetValue(paciencia) is Dictionary<Cliente, float> tiempos)) return 1f;
        if (!tiempos.TryGetValue(c, out float t)) return 1f;
        return Mathf.Clamp01(1f - t / paciencia.tiempoMaximo);
    }

    Sprite SpritePlato(Platillo p)
    {
        if (p == null) return null;
        if (spritesPlato.TryGetValue(p, out Sprite s)) return s;
        s = Buscar(platos, "plato_" + p.idPlatillo);
        if (s == null && p.prefabPlatilloVisual != null)
        {
            SpriteRenderer sr = p.prefabPlatilloVisual.GetComponentInChildren<SpriteRenderer>(true);
            if (sr != null) s = sr.sprite;
        }
        spritesPlato[p] = s;
        return s;
    }

    void OcultarEmojis()
    {
        foreach (EmocionMesa e in FindObjectsByType<EmocionMesa>(FindObjectsSortMode.None))
        {
            SpriteRenderer sr = e.GetComponent<SpriteRenderer>();
            if (sr != null) sr.enabled = false;
            Image img = e.GetComponent<Image>();
            if (img != null) img.enabled = false;
            e.enabled = false;
        }
    }

    void OcultarTextos()
    {
        HUD hud = FindAnyObjectByType<HUD>();
        if (hud == null || campoTextosMesa == null) return;
        if (!(campoTextosMesa.GetValue(hud) is IList textos)) return;
        foreach (object o in textos)
        {
            TextMesh tm = o as TextMesh;
            if (tm == null) continue;
            MeshRenderer mr = tm.GetComponent<MeshRenderer>();
            if (mr != null) mr.enabled = false;
        }
    }

    void Quitar(Cliente c)
    {
        if ((object)c != null) faseAnterior.Remove(c);
        if (c == null)
        {
            List<Cliente> nulos = new List<Cliente>();
            foreach (var par in vistas)
                if (par.Key == null)
                {
                    if (par.Value.raiz != null) Destroy(par.Value.raiz);
                    nulos.Add(par.Key);
                }
            foreach (var k in nulos) vistas.Remove(k);
            return;
        }
        if (vistas.TryGetValue(c, out Vista v))
        {
            if (v.raiz != null) Destroy(v.raiz);
            vistas.Remove(c);
        }
    }

    void OnDestroy()
    {
        foreach (var par in vistas)
            if (par.Value.raiz != null) Destroy(par.Value.raiz);
        vistas.Clear();
    }
}
