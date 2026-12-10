using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class VentanillaPase : MonoBehaviour
{
    public static VentanillaPase Instancia;
    public static event System.Action OnPedidoEnVentanilla;

    public static bool Activa =>
        Instancia != null && Instancia.isActiveAndEnabled;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Iniciar()
    {
        SceneManager.sceneLoaded -= AlCargarEscena;
        SceneManager.sceneLoaded += AlCargarEscena;
        Crear();
    }

    static void AlCargarEscena(Scene escena, LoadSceneMode modo) => Crear();

    static void Crear()
    {
        if (FindFirstObjectByType<VentanillaPase>(FindObjectsInactive.Include) != null) return;
        if (FindFirstObjectByType<TransicionDeEstaciones>() == null) return;
        new GameObject("VentanillaPase").AddComponent<VentanillaPase>();
    }

    [Header("Sprite (vacío = provisional)")]
    public Sprite spriteVentanilla;
    public Vector2 tamanoVentanilla = new Vector2(4f, 1.4f);

    [Header("Posición respecto al centro de cada estación")]
    public Vector2 posicionEnCocina = new Vector2(-6f, 3.1f);
    public Vector2 posicionEnComedor = new Vector2(0f, 3.6f);
    public int ordenDibujo = 40;

    [Header("Ventanillas colocadas en la escena")]
    public string nombreVentanillaEscena = "Ventanilla_Pase";
    [Range(0f, 1f)] public float alturaRepisa = 0.23f;
    public string nombreVentanillaEmplatado = "Ventanilla_Emplatado";
    [Range(0f, 1f)] public float alturaRepisaEmplatado = 0.22f;

    [Header("Pedido en la ventanilla")]
    public float anchoPlato = 1.4f;
    public float anchoEntrada = 0.75f;
    public float anchoCrema = 0.3f;

    [Header("Bandeja (vacío = la del emplatado)")]
    public Sprite spriteBandeja;
    public string nombreSpriteBandeja = "emp_bandeja";
    public float margenBandeja = 0.25f;
    [Range(0f, 1f)] public float apoyoEnBandeja = 0.3f;

    [Header("Pago")]
    public int descuentoEntrada = 3;

    class Pedido
    {
        public Platillo platillo;
        public int? idEntrada;
        public Sprite spriteEntrada;
        public List<TipoCrema> cremas = new List<TipoCrema>();
    }

    Pedido pedido;
    Transform ventanaCocina, ventanaComedor;
    GameObject visualCocina, visualComedor;

    static readonly Color Rojo = new Color(0.9f, 0.2f, 0.2f);
    static readonly Color Verde = new Color(0.2f, 0.75f, 0.25f);

    void Awake()
    {
        if (Instancia != null && Instancia != this) { Destroy(this); return; }
        Instancia = this;
    }

    void Start()
    {
        var transicion = FindFirstObjectByType<TransicionDeEstaciones>();
        if (transicion == null || transicion.AnclaEnsamblado == null || transicion.AnclaComedor == null)
        {
            Debug.LogWarning("VentanillaPase: no encontré las anclas de Emplatado y Comedor.", this);
            enabled = false;
            return;
        }

        Sprite sprite = spriteVentanilla != null ? spriteVentanilla : CrearSpriteProvisional();
        GameObject cocinaEscena = Buscar(nombreVentanillaEmplatado);

        if (cocinaEscena != null)
        {
            ventanaCocina = cocinaEscena.transform;

            if (cocinaEscena.GetComponent<Collider2D>() == null)
                cocinaEscena.AddComponent<BoxCollider2D>();
        }
        else
        {
            ventanaCocina = CrearVentana(
                "Ventanilla_Cocina",
                sprite,
                Posicion(transicion.AnclaEnsamblado, posicionEnCocina),
                true
            );
        }

        // Obtener o agregar el detector de clicks
        var vc = ventanaCocina.GetComponent<VentanillaCocina>();

        if (vc == null)
            vc = ventanaCocina.gameObject.AddComponent<VentanillaCocina>();

        vc.ventanilla = this;

        // Configurar audio
        var gc = GestorCremas.Instancia;

        if (gc != null)
            vc.ConfigurarAudio(gc.reproductor, gc.clip_TocarVentanilla);

        GameObject comedorEscena = Buscar(nombreVentanillaEscena);
        ventanaComedor = comedorEscena != null
            ? comedorEscena.transform
            : CrearVentana("Ventanilla_Comedor", sprite, Posicion(transicion.AnclaComedor, posicionEnComedor), false);

        if (GameManager.Instancia != null)
        {
            GameManager.Instancia.OnNivelCargado += AlCargarNivel;
            GameManager.Instancia.OnLimpiarPartida += Vaciar;
        }
    }

    void OnDestroy()
    {
        if (Instancia != this) return;
        Instancia = null;
        if (GameManager.Instancia != null)
        {
            GameManager.Instancia.OnNivelCargado -= AlCargarNivel;
            GameManager.Instancia.OnLimpiarPartida -= Vaciar;
        }
    }

    void AlCargarNivel(ConfiguracionNivel nivel) => Vaciar();

    void Update()
    {
        if (pedido == null) return;
        var g = GestorDePlatillos.Instancia;
        if (g == null) return;
        bool alguienLoQuiere = g.platillosActivos.Any(p => p != null && p.idPlatillo == pedido.platillo.idPlatillo);
        if (!alguienLoQuiere)
        {
            AvisoFlotante.Mostrar("Pedido descartado", PuntoDelPlato(ventanaComedor) + Vector3.up * 0.8f, Rojo);
            Vaciar();
        }
    }

    public void ClickCocina()
    {
        if (!Activa) return;

        if (pedido != null)
        {
            AvisoFlotante.Mostrar("¡Ventanilla ocupada!", PuntoDelPlato(ventanaCocina) + Vector3.down * 0.6f, Rojo);
            return;
        }

        var g = GestorDePlatillos.Instancia;
        if (g == null || g.platilloEnEmplatado == null) return;
        if (PlatoArmado.Instancia != null && PlatoArmado.Instancia.Ocupado) return;

        var nuevo = new Pedido { platillo = g.platilloEnEmplatado };
        if (g.entradaEnEmplatado != null)
        {
            nuevo.idEntrada = g.entradaEnEmplatado.idEntrada;
            var sr = g.EntradaFisica != null ? g.EntradaFisica.GetComponentInChildren<SpriteRenderer>() : null;
            nuevo.spriteEntrada = sr != null ? sr.sprite : null;
        }
        var cremas = GestorCremas.Instancia;
        if (cremas != null)
        {
            nuevo.cremas = cremas.CremasEnBandeja();
            cremas.VaciarBandeja();
        }

        g.DespacharBandeja();
        pedido = nuevo;
        MostrarPedido();
        OnPedidoEnVentanilla?.Invoke();
    }

    public bool IntentarEntregar(Vector2 punto)
    {
        if (pedido == null || !Activa) return false;

        Cliente cliente = ClienteEn(punto);
        if (cliente == null || cliente.ObtenerEstadoEspera() != Cliente.EstadoEspera.EsperandoPlatillo) return false;

        var g = GestorDePlatillos.Instancia;
        if (g == null) return false;

        int ajuste = 0;
        bool platoCorrecto = cliente.PlatilloPedido == pedido.platillo;
        if (platoCorrecto)
        {
            int? quiere = cliente.EntradaPedida != null ? cliente.EntradaPedida.idEntrada : (int?)null;
            if (quiere != pedido.idEntrada) ajuste -= descuentoEntrada;

            var cremas = GestorCremas.Instancia;
            if (cremas != null) ajuste += cremas.AjustePorCremas(cremas.TomarPedidoDeMesa(cliente.NumeroMesa), pedido.cremas);
        }

        g.platilloEnMano = pedido.platillo;
        cliente.ajusteDePago = ajuste;
        cliente.IntentarRecibirPedido();
        cliente.ajusteDePago = 0;
        g.platilloEnMano = null;

        bool aceptado = cliente.ObtenerEstadoEspera() != Cliente.EstadoEspera.EsperandoPlatillo;
        if (!aceptado) return false;

        if (PortaComandas.Instancia != null) PortaComandas.Instancia.EliminarTicket(cliente.NumeroMesa);
        if (ajuste != 0)
        {
            string texto = ajuste > 0 ? $"+S/{ajuste} propina" : $"-S/{-ajuste}";
            AvisoFlotante.Mostrar(texto, cliente.transform.position + Vector3.up * 1.6f, ajuste > 0 ? Verde : Rojo);
        }

        pedido = null;
        BorrarVisuales();
        return true;
    }

    public void Vaciar()
    {
        pedido = null;
        BorrarVisuales();
    }

    static Cliente ClienteEn(Vector2 punto)
    {
        foreach (var col in Physics2D.OverlapPointAll(punto))
        {
            var mesa = col.GetComponentInParent<Mesa>();
            if (mesa != null && mesa.cliente != null) return mesa.cliente;
            var cliente = col.GetComponentInParent<Cliente>();
            if (cliente != null) return cliente;
        }
        return null;
    }

    void MostrarPedido()
    {
        BorrarVisuales();
        visualCocina = CrearVisual(ventanaCocina, false);
        visualComedor = CrearVisual(ventanaComedor, true);
    }

    void BorrarVisuales()
    {
        if (visualCocina != null) Destroy(visualCocina);
        if (visualComedor != null) Destroy(visualComedor);
        visualCocina = visualComedor = null;
    }

    GameObject CrearVisual(Transform ventana, bool arrastrable)
    {
        var raiz = new GameObject(arrastrable ? "PedidoListo" : "PedidoListo_Cocina");
        raiz.transform.position = PuntoDelPlato(ventana);

        Sprite plato = SpriteDelPlatillo(pedido.platillo);
        if (plato != null) Parte(raiz.transform, plato, Vector2.zero, anchoPlato, ordenDibujo + 2);

        if (pedido.spriteEntrada != null)
            Parte(raiz.transform, pedido.spriteEntrada, new Vector2(-anchoPlato * 0.75f, -0.1f), anchoEntrada, ordenDibujo + 3);

        var gc = GestorCremas.Instancia;
        for (int i = 0; i < pedido.cremas.Count; i++)
        {
            Sprite pote = gc != null ? gc.SpritePote(pedido.cremas[i]) : null;
            if (pote == null) continue;
            Parte(raiz.transform, pote, new Vector2(anchoPlato * 0.6f + i * anchoCrema * 1.1f, -0.15f), anchoCrema, ordenDibujo + 3);
        }

        PonerBandeja(raiz.transform);

        if (arrastrable)
        {
            var renderers = raiz.GetComponentsInChildren<SpriteRenderer>();
            if (renderers.Length > 0)
            {
                Bounds b = renderers[0].bounds;
                foreach (var r in renderers) b.Encapsulate(r.bounds);
                var box = raiz.AddComponent<BoxCollider2D>();
                box.offset = b.center - raiz.transform.position;
                box.size = b.size;
            }
            raiz.AddComponent<PedidoEnVentanilla>().ventanilla = this;
        }
        return raiz;
    }

    void PonerBandeja(Transform raiz)
    {
        Sprite bandeja = SpriteBandeja();
        if (bandeja == null) return;
        var partes = raiz.GetComponentsInChildren<SpriteRenderer>();
        if (partes.Length == 0) return;

        Bounds b = partes[0].bounds;
        foreach (var r in partes) b.Encapsulate(r.bounds);

        float ancho = b.size.x + margenBandeja * 2f;
        float k = ancho / Mathf.Max(0.0001f, bandeja.bounds.size.x);
        float alto = bandeja.bounds.size.y * k;

        var go = new GameObject("Bandeja");
        go.transform.SetParent(raiz, false);
        go.transform.localScale = Vector3.one * k;
        Vector3 centro = new Vector3(b.center.x, b.min.y + alto * (0.5f - apoyoEnBandeja), raiz.position.z);
        go.transform.position = centro - Vector3.Scale(bandeja.bounds.center, go.transform.lossyScale);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = bandeja;
        sr.sortingOrder = ordenDibujo + 1;
    }

    Sprite SpriteBandeja()
    {
        if (spriteBandeja != null) return spriteBandeja;
        if (string.IsNullOrEmpty(nombreSpriteBandeja)) return null;
        foreach (var sr in FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (sr.sprite != null && sr.sprite.name.StartsWith(nombreSpriteBandeja)) { spriteBandeja = sr.sprite; return spriteBandeja; }
        foreach (var sp in Resources.FindObjectsOfTypeAll<Sprite>())
            if (sp != null && sp.name.StartsWith(nombreSpriteBandeja)) { spriteBandeja = sp; return spriteBandeja; }
        return null;
    }

    static GameObject Buscar(string nombre) => string.IsNullOrEmpty(nombre) ? null : GameObject.Find(nombre);

    Vector3 PuntoDelPlato(Transform ventana)
    {
        if (ventana != null && ventana.parent != transform)
        {
            var sr = ventana.GetComponent<SpriteRenderer>();
            if (sr != null && sr.sprite != null)
            {
                float altura = ventana == ventanaCocina ? alturaRepisaEmplatado : alturaRepisa;
                Bounds b = sr.bounds;
                return new Vector3(b.center.x, b.min.y + b.size.y * altura, ventana.position.z - 0.1f);
            }
        }
        return ventana.position + new Vector3(0f, 0.05f, -0.1f);
    }

    static void Parte(Transform padre, Sprite sprite, Vector2 posicion, float ancho, int orden)
    {
        var go = new GameObject(sprite.name);
        go.transform.SetParent(padre, false);
        go.transform.localPosition = posicion;
        go.transform.localScale = Vector3.one * (ancho / Mathf.Max(0.0001f, sprite.bounds.size.x));
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = orden;
    }

    static Sprite SpriteDelPlatillo(Platillo platillo)
    {
        if (platillo == null || platillo.prefabPlatilloVisual == null) return null;
        var sr = platillo.prefabPlatilloVisual.GetComponentInChildren<SpriteRenderer>(true);
        return sr != null ? sr.sprite : null;
    }

    static Vector3 Posicion(Transform ancla, Vector2 desplazamiento)
    {
        return new Vector3(ancla.position.x + desplazamiento.x, ancla.position.y + desplazamiento.y, 0f);
    }

    Transform CrearVentana(string nombre, Sprite sprite, Vector3 posicion, bool clickeable)
    {
        var go = new GameObject(nombre);
        go.transform.SetParent(transform, false);
        go.transform.position = posicion;
        go.transform.localScale = Vector3.one * (tamanoVentanilla.x / Mathf.Max(0.0001f, sprite.bounds.size.x));
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = ordenDibujo;
        if (clickeable)
        {
            go.AddComponent<BoxCollider2D>();
            go.AddComponent<VentanillaCocina>().ventanilla = this;
        }
        return go.transform;
    }

    Sprite CrearSpriteProvisional()
    {
        const int w = 80, h = 28;
        var tex = new Texture2D(w, h) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
        Color borde = new Color32(40, 40, 44, 255);
        Color marco = new Color32(138, 143, 150, 255);
        Color luz = new Color32(190, 195, 201, 255);
        Color fondo = new Color32(43, 47, 51, 255);
        Color repisa = new Color32(170, 175, 181, 255);
        Color barra = new Color32(70, 74, 80, 255);

        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                Color c;
                if (x < 2 || x >= w - 2 || y < 2 || y >= h - 2) c = borde;
                else if (y == h - 3) c = luz;
                else if (x < 5 || x >= w - 5 || y >= h - 5) c = marco;
                else if (y < 6) c = y == 5 ? luz : repisa;
                else if (y == 6) c = borde;
                else if ((x - 5) % 8 == 0) c = barra;
                else c = fondo;
                tex.SetPixel(x, y, c);
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 20f);
    }
}
