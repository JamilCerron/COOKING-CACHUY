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

    [Header("Entrada y cremas en la nube")]
    public float alturaFilaConCremas = 0.67f;
    public float altoMaximoConCremas = 0.4f;
    public float separacionPlatoEntrada = 0.1f;
    public int corteIzquierdoNube = 100;
    public int corteDerechoNube = 120;
    public int bordeNube = 12;
    public float alturaCremas = 0.37f;
    public float tamanoCrema = 0.15f;
    public float separacionCremas = 0.2f;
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
        public SpriteRenderer nubeIzq;
        public SpriteRenderer nubeCentro;
        public SpriteRenderer nubeDer;
        public SpriteRenderer plato;
        public SpriteRenderer fondo;
        public SpriteRenderer relleno;
        public Platillo platillo;
        public Entrada entrada;
        public SpriteRenderer entradaSr;
        public readonly List<SpriteRenderer> cremasSr = new List<SpriteRenderer>();
        public readonly List<TipoCrema> cremas = new List<TipoCrema>();
        public bool armado;
        public float escalaBarra = 1f;
        public SpriteRenderer mesa;
        public bool conPlato;
        public float cambio;
    }

    readonly Dictionary<Cliente, Vista> vistas = new Dictionary<Cliente, Vista>();
    readonly Dictionary<Platillo, Sprite> spritesPlato = new Dictionary<Platillo, Sprite>();
    readonly Dictionary<Entrada, Sprite> spritesEntrada = new Dictionary<Entrada, Sprite>();
    readonly List<TipoCrema> cremasTemp = new List<TipoCrema>();
    readonly List<Cliente> quitar = new List<Cliente>();
    readonly Dictionary<Cliente, bool> faseAnterior = new Dictionary<Cliente, bool>();
    Cliente[] clientes = new Cliente[0];
    Sprite piezaIzq, piezaCentro, piezaDer;
    bool piezasHechas;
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
        HacerPiezasNube();
        v.nubeIzq = NuevoRenderer("NubeIzq", v.raiz.transform, ordenDibujo);
        v.nubeCentro = NuevoRenderer("NubeCentro", v.raiz.transform, ordenDibujo);
        v.nubeDer = NuevoRenderer("NubeDer", v.raiz.transform, ordenDibujo);
        v.nubeIzq.sprite = piezaIzq;
        v.nubeCentro.sprite = piezaCentro;
        v.nubeDer.sprite = piezaDer;
        if (piezaIzq != null)
        {
            v.nubeIzq.drawMode = SpriteDrawMode.Sliced;
            v.nubeDer.drawMode = SpriteDrawMode.Sliced;
        }
        MostrarPiezas(v, false);
        v.plato = NuevoRenderer("Plato", v.raiz.transform, ordenDibujo + 1);
        v.entradaSr = NuevoRenderer("Entrada", v.raiz.transform, ordenDibujo + 1);
        v.entradaSr.enabled = false;
        for (int i = 0; i < 3; i++)
        {
            SpriteRenderer sr = NuevoRenderer("Crema" + i, v.raiz.transform, ordenDibujo + 2);
            sr.enabled = false;
            v.cremasSr.Add(sr);
        }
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
            bool usarPiezas = esperando && piezaIzq != null;
            v.nube.enabled = !usarPiezas;
            MostrarPiezas(v, usarPiezas);
            v.plato.enabled = esperando;
            v.cambio = Time.time;
            if (!esperando)
            {
                v.entradaSr.enabled = false;
                foreach (SpriteRenderer sr in v.cremasSr) sr.enabled = false;
                v.platillo = null;
                v.entrada = null;
                v.cremas.Clear();
                v.armado = false;
                MoverBarra(v, 0f);
            }
        }

        if (esperando)
        {
            cremasTemp.Clear();
            if (GestorCremas.Instancia != null) GestorCremas.Instancia.CremasDeMesa(c.NumeroMesa, cremasTemp);
            if (!v.armado || v.platillo != c.PlatilloPedido || v.entrada != c.EntradaPedida || !MismasCremas(v.cremas, cremasTemp))
            {
                v.platillo = c.PlatilloPedido;
                v.entrada = c.EntradaPedida;
                v.cremas.Clear();
                v.cremas.AddRange(cremasTemp);
                v.armado = true;
                Armar(v);
            }
        }

        float resto = esperando ? RestoPlato(c) : RestoSentado(c);
        v.relleno.sprite = resto > verdeDesde ? barraVerde : (resto > naranjaDesde ? barraNaranja : barraRojo);
        v.relleno.enabled = resto > 0.001f;
        v.relleno.transform.localScale = new Vector3(resto * v.escalaBarra, 1f, 1f);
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

    void Armar(Vista v)
    {
        bool hayCremas = v.cremas.Count > 0;
        Sprite sEntrada = SpriteEntrada(v.entrada);
        bool hayEntrada = sEntrada != null;

        float fila = hayCremas ? alturaFilaConCremas : posicionPlato.y;
        float altoMax = hayCremas ? altoMaximoConCremas : altoMaximoPlato;

        float extra = hayEntrada && piezaIzq != null ? anchoPlato + separacionPlatoEntrada : 0f;
        AnchoNube(v, extra);
        MoverBarra(v, extra);

        float desplazamiento = hayEntrada ? (anchoPlato + separacionPlatoEntrada) * 0.5f : 0f;
        Colocar(v.plato, SpritePlato(v.platillo), new Vector2(posicionPlato.x - desplazamiento, fila), anchoPlato, altoMax);
        v.plato.enabled = true;

        v.entradaSr.enabled = hayEntrada;
        if (hayEntrada)
            Colocar(v.entradaSr, sEntrada, new Vector2(posicionPlato.x + desplazamiento, fila), anchoPlato, altoMax);

        GestorCremas gc = GestorCremas.Instancia;
        float inicio = -(v.cremas.Count - 1) * separacionCremas * 0.5f;
        for (int i = 0; i < v.cremasSr.Count; i++)
        {
            SpriteRenderer sr = v.cremasSr[i];
            Sprite pote = i < v.cremas.Count && gc != null ? gc.SpritePote(v.cremas[i]) : null;
            sr.enabled = pote != null;
            if (pote != null) Colocar(sr, pote, new Vector2(inicio + i * separacionCremas, alturaCremas), tamanoCrema, tamanoCrema);
        }
    }

    void HacerPiezasNube()
    {
        if (piezasHechas) return;
        piezasHechas = true;
        if (nubePedido == null) return;

        Rect r = nubePedido.rect;
        if (corteIzquierdoNube <= bordeNube || corteDerechoNube <= corteIzquierdoNube || r.width - corteDerechoNube <= bordeNube) return;

        float ppu = nubePedido.pixelsPerUnit;
        Texture2D tex = nubePedido.texture;
        piezaIzq = Sprite.Create(tex, new Rect(r.x, r.y, corteIzquierdoNube, r.height), new Vector2(1f, 0f), ppu, 0, SpriteMeshType.FullRect, new Vector4(bordeNube, 0f, 0f, 0f));
        piezaCentro = Sprite.Create(tex, new Rect(r.x + corteIzquierdoNube, r.y, corteDerechoNube - corteIzquierdoNube, r.height), Vector2.zero, ppu, 0, SpriteMeshType.FullRect);
        piezaDer = Sprite.Create(tex, new Rect(r.x + corteDerechoNube, r.y, r.width - corteDerechoNube, r.height), Vector2.zero, ppu, 0, SpriteMeshType.FullRect, new Vector4(0f, 0f, bordeNube, 0f));
        piezaIzq.name = "nube_izq";
        piezaCentro.name = "nube_centro";
        piezaDer.name = "nube_der";
    }

    void MostrarPiezas(Vista v, bool mostrar)
    {
        v.nubeIzq.enabled = mostrar;
        v.nubeCentro.enabled = mostrar;
        v.nubeDer.enabled = mostrar;
    }

    void AnchoNube(Vista v, float extra)
    {
        if (piezaIzq == null) return;
        float ppu = nubePedido.pixelsPerUnit;
        float pivoteX = nubePedido.pivot.x;
        float alto = nubePedido.rect.height / ppu;
        float xCorteIzq = (corteIzquierdoNube - pivoteX) / ppu;
        float xCorteDer = (corteDerechoNube - pivoteX) / ppu;

        v.nubeIzq.transform.localPosition = new Vector3(xCorteIzq, 0f, 0f);
        v.nubeIzq.size = new Vector2(corteIzquierdoNube / ppu + extra * 0.5f, alto);
        v.nubeCentro.transform.localPosition = new Vector3(xCorteIzq, 0f, 0f);
        v.nubeDer.transform.localPosition = new Vector3(xCorteDer, 0f, 0f);
        v.nubeDer.size = new Vector2((nubePedido.rect.width - corteDerechoNube) / ppu + extra * 0.5f, alto);
    }

    void MoverBarra(Vista v, float extra)
    {
        float ancho = barraFondo != null ? barraFondo.bounds.size.x : 0f;
        v.escalaBarra = ancho > 0.0001f ? (ancho + extra) / ancho : 1f;
        Vector2 inicio = posicionBarra - new Vector2(extra * 0.5f, 0f);
        v.fondo.transform.localPosition = inicio;
        v.fondo.transform.localScale = new Vector3(v.escalaBarra, 1f, 1f);
        v.relleno.transform.localPosition = inicio + new Vector2(bordeBarra * v.escalaBarra, 0f);
    }

    static void Colocar(SpriteRenderer sr, Sprite s, Vector2 centro, float ancho, float alto)
    {
        sr.sprite = s;
        if (s == null) return;
        Vector2 tam = s.bounds.size;
        float k = Mathf.Min(ancho / Mathf.Max(0.0001f, tam.x), alto / Mathf.Max(0.0001f, tam.y));
        sr.transform.localScale = Vector3.one * k;
        sr.transform.localPosition = centro - (Vector2)s.bounds.center * k;
    }

    static bool MismasCremas(List<TipoCrema> a, List<TipoCrema> b)
    {
        if (a.Count != b.Count) return false;
        for (int i = 0; i < a.Count; i++)
            if (a[i] != b[i]) return false;
        return true;
    }

    Sprite SpriteEntrada(Entrada e)
    {
        if (e == null) return null;
        if (spritesEntrada.TryGetValue(e, out Sprite s) && s != null) return s;
        s = null;
        foreach (Entrada otra in FindObjectsByType<Entrada>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (otra == e || otra.idEntrada != e.idEntrada || !otra.gameObject.scene.IsValid()) continue;
            SpriteRenderer osr = otra.GetComponentInChildren<SpriteRenderer>(true);
            if (osr != null && osr.sprite != null) { s = osr.sprite; break; }
        }
        if (s == null)
        {
            SpriteRenderer sr = e.GetComponentInChildren<SpriteRenderer>(true);
            s = sr != null ? sr.sprite : null;
        }
        if (s != null) spritesEntrada[e] = s;
        return s;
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
