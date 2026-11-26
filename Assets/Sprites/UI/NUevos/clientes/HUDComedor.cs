using System.Collections;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// HUD de la zona de clientes: cuota, ganancia y tiempo (con TextMeshPro),
/// y la animación de la moneda que vuela hasta la ganancia cuando un cliente paga.
/// No modifica ningún script del equipo: solo escucha Cliente.OnPlatilloEntregado
/// y lee el tiempo de SistemaTemporizadorDeJuego.
[RequireComponent(typeof(CanvasGroup))]
public class HUDComedor : MonoBehaviour
{
    public enum ModoZona { SiempreVisible, ObjetoActivo, CamaraDentroDeLaZona, Manual }

    [Header("Textos (TextMeshPro)")]
    public TMP_Text textoCuota;
    public TMP_Text textoGanancia;
    public TMP_Text textoTiempo;

    [Header("Cuota")]
    [Tooltip("Se usa si no se encuentra la cuota en ConfiguracionNivel.")]
    public int cuota = 100;
    [Tooltip("Busca sola un campo con 'cuota' o 'meta' en el nombre dentro de ConfiguracionNivel.")]
    public bool leerCuotaDelNivel = true;

    [Header("Moneda que vuela")]
    [Tooltip("A dónde llega la moneda (la moneda dibujada en el panel de ganancia).")]
    public RectTransform destinoMoneda;
    public Sprite spriteMoneda;
    [Tooltip("Opcional: billete que aparece y sube donde se cobró.")]
    public Sprite spriteBillete;
    public float tamanoMoneda = 56f;
    public float duracionVuelo = 0.9f;
    [Tooltip("Qué tan alto sube el arco del vuelo (en píxeles del Canvas).")]
    public float alturaArco = 160f;
    [Tooltip("Velocidad con la que suben los números de la ganancia (soles por segundo).")]
    public float velocidadConteo = 60f;

    [Header("Colores")]
    public Color colorTexto = new Color32(90, 46, 26, 255);
    public Color colorCuotaCumplida = new Color32(47, 138, 42, 255);
    public Color colorTiempoUrgente = new Color32(210, 58, 42, 255);
    [Tooltip("El reloj parpadea en rojo cuando quedan estos segundos.")]
    public float segundosUrgente = 15f;

    [Header("Zona de clientes")]
    public ModoZona modoZona = ModoZona.SiempreVisible;
    [Tooltip("ObjetoActivo: el HUD se ve cuando este objeto está activo.\n" +
             "CamaraDentroDeLaZona: el HUD se ve cuando la cámara está dentro de este objeto (usa sus sprites o colliders).")]
    public GameObject zonaClientes;
    public float velocidadMostrar = 8f;
    public float desplazamientoAlOcultar = 80f;

    // Estado
    private int ganancia;
    private float gananciaMostrada;
    private bool cuotaCumplida;
    private bool visibleManual = true;
    private float visible = 1f;

    private CanvasGroup grupo;
    private RectTransform rt;
    private Canvas canvas;
    private Vector2 posicionOriginal;
    private Bounds zonaBounds;
    private bool tieneZonaBounds;

    // ---------------- Ciclo de vida ----------------

    private void Awake()
    {
        grupo = GetComponent<CanvasGroup>();
        rt = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        if (rt != null) posicionOriginal = rt.anchoredPosition;
    }

    private void OnEnable()  { Cliente.OnPlatilloEntregado += AlCobrar; }
    private void OnDisable() { Cliente.OnPlatilloEntregado -= AlCobrar; }

    private void Start()
    {
        if (GameManager.Instancia != null)
            GameManager.Instancia.OnNivelCargado += AlCargarNivel;

        CalcularZona();
        ActualizarTextos(true);
    }

    private void OnDestroy()
    {
        if (GameManager.Instancia != null)
            GameManager.Instancia.OnNivelCargado -= AlCargarNivel;
    }

    private void Update()
    {
        // Ganancia que sube de a pocos
        if (gananciaMostrada < ganancia)
            gananciaMostrada = Mathf.MoveTowards(gananciaMostrada, ganancia, velocidadConteo * Time.deltaTime);

        ActualizarTextos(false);
        ActualizarVisibilidad();
    }

    // ---------------- Métodos públicos ----------------

    /// Para el modo Manual (o para llamarlo desde otro script al cambiar de estación).
    public void MostrarHUD(bool mostrar) { visibleManual = mostrar; }

    public void EstablecerCuota(int nuevaCuota)
    {
        cuota = nuevaCuota;
        cuotaCumplida = ganancia >= cuota;
    }

    public void ReiniciarGanancia()
    {
        ganancia = 0;
        gananciaMostrada = 0;
        cuotaCumplida = false;
    }

    // ---------------- Eventos ----------------

    private void AlCargarNivel(ConfiguracionNivel nivel)
    {
        ReiniciarGanancia();
        if (leerCuotaDelNivel)
        {
            int? leida = LeerCuota(nivel);
            if (leida.HasValue) cuota = leida.Value;
        }
    }

    private void AlCobrar(int precio)
    {
        // El cobro pasa al hacer clic en la mesa, así que la moneda sale de donde está el puntero.
        StartCoroutine(VueloMoneda(PosicionPuntero(), precio));
    }

    // ---------------- Animación de la moneda ----------------

    private IEnumerator VueloMoneda(Vector2 pantallaInicio, int precio)
    {
        if (spriteMoneda == null || destinoMoneda == null || canvas == null)
        {
            SumarGanancia(precio);
            yield break;
        }

        RectTransform raiz = canvas.transform as RectTransform;
        Camera camUI = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(raiz, pantallaInicio, camUI, out Vector2 inicio);

        if (spriteBillete != null)
            StartCoroutine(Billete(raiz, inicio + new Vector2(-28f, 0f)));

        RectTransform moneda = CrearImagen("MonedaVolando", raiz, spriteMoneda, tamanoMoneda);

        // 1) Saltito en la mesa
        float t = 0f, duracionSalto = 0.18f;
        while (t < duracionSalto)
        {
            t += Time.deltaTime;
            float k = 1f - Mathf.Pow(1f - Mathf.Clamp01(t / duracionSalto), 3f);
            moneda.anchoredPosition = inicio + Vector2.up * 30f * k;
            Girar(moneda, 1f);
            yield return null;
        }

        // 2) Vuelo en arco hasta la moneda del panel
        Vector2 desde = moneda.anchoredPosition;
        t = 0f;
        while (t < duracionVuelo)
        {
            t += Time.deltaTime;
            float q = Mathf.Clamp01(t / duracionVuelo);
            q = q < 0.5f ? 4f * q * q * q : 1f - Mathf.Pow(-2f * q + 2f, 3f) / 2f; // suave al salir y al llegar

            Vector2 hasta = PosicionLocal(raiz, destinoMoneda, camUI); // se recalcula por si el HUD se mueve
            Vector2 control = (desde + hasta) * 0.5f + Vector2.up * alturaArco;
            Vector2 p = (1 - q) * (1 - q) * desde + 2 * (1 - q) * q * control + q * q * hasta;

            moneda.anchoredPosition = p;
            Girar(moneda, Mathf.Lerp(1.15f, 0.9f, q));
            yield return null;
        }

        Destroy(moneda.gameObject);
        SumarGanancia(precio);
        StartCoroutine(Rebote(destinoMoneda));
        if (textoGanancia != null) StartCoroutine(Rebote(textoGanancia.rectTransform));
    }

    private IEnumerator Billete(RectTransform raiz, Vector2 pos)
    {
        float alto = tamanoMoneda * 0.75f;
        RectTransform b = CrearImagen("Billete", raiz, spriteBillete, alto);
        Image img = b.GetComponent<Image>();
        float t = 0f, dur = 1.3f;
        while (t < dur)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / dur);
            b.anchoredPosition = pos + Vector2.up * 40f * (1f - Mathf.Pow(1f - k, 3f));
            img.color = new Color(1f, 1f, 1f, 1f - Mathf.Clamp01((k - 0.5f) / 0.5f));
            yield return null;
        }
        Destroy(b.gameObject);
    }

    private IEnumerator Rebote(RectTransform objetivo)
    {
        if (objetivo == null) yield break;
        Vector3 escala = Vector3.one;
        float t = 0f, dur = 0.25f;
        while (t < dur)
        {
            t += Time.deltaTime;
            float s = 1f + Mathf.Sin(Mathf.Clamp01(t / dur) * Mathf.PI) * 0.25f;
            objetivo.localScale = escala * s;
            yield return null;
        }
        objetivo.localScale = escala;
    }

    private void Girar(RectTransform moneda, float escala)
    {
        float giro = Mathf.Abs(Mathf.Cos(Time.time * 13f)) * 0.85f + 0.15f; // efecto de moneda girando
        moneda.localScale = new Vector3(giro * escala, escala, 1f);
    }

    private void SumarGanancia(int precio)
    {
        ganancia += precio;
        if (!cuotaCumplida && ganancia >= cuota)
        {
            cuotaCumplida = true;
            if (textoCuota != null) StartCoroutine(Rebote(textoCuota.rectTransform));
        }
    }

    // ---------------- Textos ----------------

    private void ActualizarTextos(bool forzar)
    {
        if (textoCuota != null) textoCuota.text = "S/" + cuota;

        if (textoGanancia != null)
        {
            textoGanancia.text = "S/" + Mathf.FloorToInt(gananciaMostrada);
            textoGanancia.color = cuotaCumplida ? colorCuotaCumplida : colorTexto;
        }

        if (textoTiempo != null)
        {
            var temporizador = SistemaTemporizadorDeJuego.Instancia;
            if (temporizador == null) return;

            int restante = Mathf.Max(0, Mathf.CeilToInt(temporizador.tiempoRestante));
            textoTiempo.text = (restante / 60) + ":" + (restante % 60).ToString("00");

            bool urgente = temporizador.ActivarTemporizador && restante <= segundosUrgente;
            bool parpadeo = urgente && Mathf.FloorToInt(Time.time * 4f) % 2 == 0;
            textoTiempo.color = parpadeo ? colorTiempoUrgente : colorTexto;
        }
    }

    // ---------------- Visibilidad por zona ----------------

    private void ActualizarVisibilidad()
    {
        bool mostrar = true;
        switch (modoZona)
        {
            case ModoZona.ObjetoActivo:
                mostrar = zonaClientes != null && zonaClientes.activeInHierarchy;
                break;
            case ModoZona.CamaraDentroDeLaZona:
                var cam = Camera.main;
                if (cam != null && tieneZonaBounds)
                {
                    Vector3 c = cam.transform.position;
                    mostrar = c.x >= zonaBounds.min.x && c.x <= zonaBounds.max.x &&
                              c.y >= zonaBounds.min.y && c.y <= zonaBounds.max.y;
                }
                break;
            case ModoZona.Manual:
                mostrar = visibleManual;
                break;
        }

        visible = Mathf.MoveTowards(visible, mostrar ? 1f : 0f, velocidadMostrar * Time.deltaTime);
        float suave = visible * visible * (3f - 2f * visible);
        grupo.alpha = suave;
        grupo.blocksRaycasts = suave > 0.5f;
        if (rt != null) rt.anchoredPosition = posicionOriginal + Vector2.up * desplazamientoAlOcultar * (1f - suave);
    }

    private void CalcularZona()
    {
        tieneZonaBounds = false;
        if (zonaClientes == null) return;

        foreach (var r in zonaClientes.GetComponentsInChildren<Renderer>(true))
        {
            if (!tieneZonaBounds) { zonaBounds = r.bounds; tieneZonaBounds = true; }
            else zonaBounds.Encapsulate(r.bounds);
        }
        foreach (var c in zonaClientes.GetComponentsInChildren<Collider2D>(true))
        {
            if (!tieneZonaBounds) { zonaBounds = c.bounds; tieneZonaBounds = true; }
            else zonaBounds.Encapsulate(c.bounds);
        }
    }

    // ---------------- Ayudantes ----------------

    private RectTransform CrearImagen(string nombre, RectTransform padre, Sprite sprite, float alto)
    {
        var go = new GameObject(nombre, typeof(RectTransform), typeof(Image));
        var r = go.GetComponent<RectTransform>();
        r.SetParent(padre, false);
        r.SetAsLastSibling();
        r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f);
        float aspecto = sprite.rect.width / sprite.rect.height;
        r.sizeDelta = new Vector2(alto * aspecto, alto);
        var img = go.GetComponent<Image>();
        img.sprite = sprite;
        img.raycastTarget = false;
        img.preserveAspect = true;
        return r;
    }

    private static Vector2 PosicionLocal(RectTransform raiz, RectTransform objetivo, Camera camUI)
    {
        Vector2 pantalla = RectTransformUtility.WorldToScreenPoint(camUI, objetivo.position);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(raiz, pantalla, camUI, out Vector2 local);
        return local;
    }

    private static Vector2 PosicionPuntero()
    {
#if ENABLE_INPUT_SYSTEM
        if (Mouse.current != null) return Mouse.current.position.ReadValue();
        if (Touchscreen.current != null) return Touchscreen.current.primaryTouch.position.ReadValue();
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        return Input.mousePosition;
#else
        return new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
#endif
    }

    // Busca en ConfiguracionNivel un número cuyo nombre tenga "cuota" o "meta".
    private static int? LeerCuota(object nivel)
    {
        if (nivel == null) return null;
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        foreach (var f in nivel.GetType().GetFields(flags))
        {
            string n = f.Name.ToLowerInvariant();
            if (!n.Contains("cuota") && !n.Contains("meta")) continue;
            object v = f.GetValue(nivel);
            if (v is int i) return i;
            if (v is float fl) return Mathf.RoundToInt(fl);
        }
        foreach (var p in nivel.GetType().GetProperties(flags))
        {
            string n = p.Name.ToLowerInvariant();
            if ((!n.Contains("cuota") && !n.Contains("meta")) || !p.CanRead || p.GetIndexParameters().Length > 0) continue;
            object v = p.GetValue(nivel);
            if (v is int i) return i;
            if (v is float fl) return Mathf.RoundToInt(fl);
        }
        return null;
    }
}
