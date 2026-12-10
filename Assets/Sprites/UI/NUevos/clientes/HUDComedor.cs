using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(CanvasGroup))]
public class HUDComedor : MonoBehaviour
{
    public enum ModoZona { SiempreVisible, ObjetoActivo, CamaraDentroDeLaZona, Manual }

    [Header("Textos (TextMeshPro)")]
    public TMP_Text textoCuota;
    public TMP_Text textoGanancia;
    public TMP_Text textoTiempo;

    [Header("Cuota")]
    public int cuota = 100;
    public bool leerCuotaDelNivel = true;

    [Header("Moneda que vuela")]
    public RectTransform destinoMoneda;
    public Sprite spriteMoneda;
    public Sprite spriteBillete;
    public float tamanoMoneda = 56f;
    public float duracionVuelo = 0.9f;
    public float alturaArco = 160f;
    public float velocidadConteo = 60f;

    [Header("Colores")]
    public Color colorTexto = new Color32(90, 46, 26, 255);
    public Color colorCuotaCumplida = new Color32(47, 138, 42, 255);
    public Color colorTiempoUrgente = new Color32(210, 58, 42, 255);
    public float segundosUrgente = 15f;

    [Header("Zona de clientes")]
    public ModoZona modoZona = ModoZona.SiempreVisible;
    [Tooltip("ObjetoActivo: el HUD se ve cuando este objeto está activo.\n" +
             "CamaraDentroDeLaZona: el HUD se ve cuando la cámara está dentro de este objeto (usa sus sprites o colliders).")]
    public GameObject zonaClientes;
    public float velocidadMostrar = 8f;
    public float desplazamientoAlOcultar = 80f;

    private int ganancia;
    private float gananciaMostrada;
    private int generacion;

    private class Vuelo
    {
        public GameObject objeto;
        public int precio;
        public int generacion;
    }

    private readonly List<Vuelo> enVuelo = new List<Vuelo>();
    private readonly List<GameObject> temporales = new List<GameObject>();
    private bool cuotaCumplida;
    private bool visibleManual = true;
    private float visible = 1f;

    private CanvasGroup grupo;
    private RectTransform rt;
    private Canvas canvas;
    private Vector2 posicionOriginal;
    private Bounds zonaBounds;
    private bool tieneZonaBounds;

    private void Awake()
    {
        grupo = GetComponent<CanvasGroup>();
        rt = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        if (rt != null) posicionOriginal = rt.anchoredPosition;
    }

    private void OnEnable()  { Cliente.OnPlatilloEntregado += AlCobrar; }
    private void OnDisable()
    {
        Cliente.OnPlatilloEntregado -= AlCobrar;
        TerminarAnimaciones();
    }

    private void TerminarAnimaciones()
    {
        StopAllCoroutines();
        foreach (Vuelo v in enVuelo)
        {
            if (v.objeto != null) Destroy(v.objeto);
            if (v.generacion == generacion) SumarGanancia(v.precio);
        }
        enVuelo.Clear();
        foreach (GameObject go in temporales)
            if (go != null) Destroy(go);
        temporales.Clear();
        if (destinoMoneda != null) destinoMoneda.localScale = Vector3.one;
        if (textoGanancia != null) textoGanancia.rectTransform.localScale = Vector3.one;
    }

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
        if (gananciaMostrada < ganancia)
            gananciaMostrada = Mathf.MoveTowards(gananciaMostrada, ganancia, velocidadConteo * Time.deltaTime);

        ActualizarTextos(false);
        ActualizarVisibilidad();
    }

    public void MostrarHUD(bool mostrar) { visibleManual = mostrar; }

    public void EstablecerCuota(int nuevaCuota)
    {
        cuota = nuevaCuota;
        cuotaCumplida = ganancia >= cuota;
    }

    public void ReiniciarGanancia()
    {
        generacion++;
        TerminarAnimaciones();
        ganancia = 0;
        gananciaMostrada = 0;
        cuotaCumplida = false;
        ActualizarTextos(true);
    }

    private void AlCargarNivel(ConfiguracionNivel nivel)
    {
        ReiniciarGanancia();
        if (leerCuotaDelNivel && nivel != null) EstablecerCuota(nivel.cuotaDiaria);
    }

    private void SincronizarCuotaConGameManager()
    {
        if (!leerCuotaDelNivel) return;
        var gm = GameManager.Instancia;
        if (gm == null || gm.TotalNiveles == 0) return;
        int oficial = gm.NivelActual.cuotaDiaria;
        if (oficial != cuota) EstablecerCuota(oficial);
    }

    private void AlCobrar(int precio)
    {
        StartCoroutine(VueloMoneda(PosicionPuntero(), precio));
    }

    private IEnumerator VueloMoneda(Vector2 pantallaInicio, int precio)
    {
        int miGeneracion = generacion;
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
        Vuelo vuelo = new Vuelo { objeto = moneda.gameObject, precio = precio, generacion = miGeneracion };
        enVuelo.Add(vuelo);

        float t = 0f, duracionSalto = 0.18f;
        while (t < duracionSalto)
        {
            t += Time.unscaledDeltaTime;
            float k = 1f - Mathf.Pow(1f - Mathf.Clamp01(t / duracionSalto), 3f);
            moneda.anchoredPosition = inicio + Vector2.up * 30f * k;
            Girar(moneda, 1f);
            yield return null;
        }

        Vector2 desde = moneda.anchoredPosition;
        t = 0f;
        while (t < duracionVuelo)
        {
            t += Time.unscaledDeltaTime;
            float q = Mathf.Clamp01(t / duracionVuelo);
            q = q < 0.5f ? 4f * q * q * q : 1f - Mathf.Pow(-2f * q + 2f, 3f) / 2f;

            Vector2 hasta = PosicionLocal(raiz, destinoMoneda, camUI);
            Vector2 control = (desde + hasta) * 0.5f + Vector2.up * alturaArco;
            Vector2 p = (1 - q) * (1 - q) * desde + 2 * (1 - q) * q * control + q * q * hasta;

            moneda.anchoredPosition = p;
            Girar(moneda, Mathf.Lerp(1.15f, 0.9f, q));
            yield return null;
        }

        enVuelo.Remove(vuelo);
        Destroy(moneda.gameObject);
        if (miGeneracion != generacion) yield break;
        SumarGanancia(precio);
        StartCoroutine(Rebote(destinoMoneda));
        if (textoGanancia != null) StartCoroutine(Rebote(textoGanancia.rectTransform));
    }

    private IEnumerator Billete(RectTransform raiz, Vector2 pos)
    {
        float alto = tamanoMoneda * 0.75f;
        RectTransform b = CrearImagen("Billete", raiz, spriteBillete, alto);
        temporales.Add(b.gameObject);
        Image img = b.GetComponent<Image>();
        float t = 0f, dur = 1.3f;
        while (t < dur)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / dur);
            b.anchoredPosition = pos + Vector2.up * 40f * (1f - Mathf.Pow(1f - k, 3f));
            img.color = new Color(1f, 1f, 1f, 1f - Mathf.Clamp01((k - 0.5f) / 0.5f));
            yield return null;
        }
        temporales.Remove(b.gameObject);
        Destroy(b.gameObject);
    }

    private IEnumerator Rebote(RectTransform objetivo)
    {
        if (objetivo == null) yield break;
        Vector3 escala = Vector3.one;
        float t = 0f, dur = 0.25f;
        while (t < dur)
        {
            t += Time.unscaledDeltaTime;
            float s = 1f + Mathf.Sin(Mathf.Clamp01(t / dur) * Mathf.PI) * 0.25f;
            objetivo.localScale = escala * s;
            yield return null;
        }
        objetivo.localScale = escala;
    }

    private void Girar(RectTransform moneda, float escala)
    {
        float giro = Mathf.Abs(Mathf.Cos(Time.time * 13f)) * 0.85f + 0.15f;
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

    private void ActualizarTextos(bool forzar)
    {
        SincronizarCuotaConGameManager();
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
}
