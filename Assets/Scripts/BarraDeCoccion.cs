using UnityEngine;
using UnityEngine.UI;

public class BarraDeCoccion : MonoBehaviour
{
    public enum Estado { Apagado, Cocinando, Listo, Quemado }

    [SerializeField] private Slider sliderCoccion;
    [SerializeField, Range(0.5f, 3f)] private float tamano = 1.35f;
    [SerializeField] private bool escalaEnteraPixelPerfect = false;

    const float AnchoArte = 128f, AltoArte = 22f;
    const float PistaX0 = 22f, ZonaVerdeX0 = 84f, ZonaVerdeX1 = 100f, PistaX1 = 116f;
    const float CursorInicio = 25f, CursorFinCoccion = 82f, CursorQuemado = 108f;
    const float RellenoAncho = 61f;

    const float TRelleno = 0.11f, TListo = 0.14f, TQuemado = 0.09f, TEncender = 0.09f;

    public Estado EstadoActual { get; private set; } = Estado.Apagado;

    RectTransform raiz, contenedor;
    Image imgBase, imgRelleno, imgPerilla, imgCursor, imgHumo;
    readonly Image[] imgChispas = new Image[4];
    static readonly Vector2[] posChispas = { new Vector2(-7, 2), new Vector2(7, -1), new Vector2(-3, -4), new Vector2(5, 4) };
    static readonly float[] secuenciaTemblor = { 1f, -1f, 0f };
    static readonly int[] secuenciaChispa = { 0, 1, 2, 1, 0, -1, -1, -1 };

    Sprite sBase, sBaseVerde, sBaseRoja, sPerOff, sPerEnc, sPerOn, sPerBurn, sCursor, sCursorBrillo, sRellenoQuieto;
    Sprite[] sRelleno, sHumo, sChispa;

    bool construida;
    float unidad = 1f, reloj, tiempoEncendido;
    float cursorX = CursorInicio;
    int cuadro;

    void Awake() { Construir(); }


    public void ReiniciarProgreso()
    {
        Construir();
        CambiarEstado(Estado.Apagado);
        cursorX = CursorInicio;
        if (sliderCoccion != null) sliderCoccion.value = 0f;
        Refrescar();
    }

    public void ActualizarProgreso(float tiempoTranscurrido, float tiempoTotal)
    {
        Construir();
        float p = tiempoTotal <= 0f ? 1f : Mathf.Clamp01(tiempoTranscurrido / tiempoTotal);
        if (sliderCoccion != null) sliderCoccion.value = p;

        if (p >= 1f) { MarcarListo(); return; }
        if (EstadoActual != Estado.Cocinando) { CambiarEstado(Estado.Cocinando); tiempoEncendido = 0f; }
        cursorX = Mathf.Lerp(CursorInicio, CursorFinCoccion, p);
        Refrescar();
    }

    public void ActualizarEspera(float tiempoTranscurrido, float tiempoHastaQuemarse)
    {
        Construir();
        if (EstadoActual != Estado.Listo) CambiarEstado(Estado.Listo);
        float p = tiempoHastaQuemarse <= 0f ? 1f : Mathf.Clamp01(tiempoTranscurrido / tiempoHastaQuemarse);
        cursorX = Mathf.Lerp(ZonaVerdeX0 + 2f, ZonaVerdeX1 - 2f, p);
        Refrescar();
    }

    public void MarcarListo()
    {
        Construir();
        if (EstadoActual != Estado.Listo) CambiarEstado(Estado.Listo);
        cursorX = ZonaVerdeX0 + 2f;
        Refrescar();
    }

    public void MarcarQuemado()
    {
        Construir();
        CambiarEstado(Estado.Quemado);
        cursorX = CursorQuemado;
        Refrescar();
    }


    void Construir()
    {
        if (construida) return;
        construida = true;
        raiz = (RectTransform)transform;
        if (sliderCoccion == null) sliderCoccion = GetComponent<Slider>();

        foreach (Transform hijo in transform) hijo.gameObject.SetActive(false);

        string r = "BarraCoccion/";
        sBase = Cargar(r + "barra_base"); sBaseVerde = Cargar(r + "barra_base_verde_brillo"); sBaseRoja = Cargar(r + "barra_base_roja_brillo");
        sPerOff = Cargar(r + "perilla_off"); sPerEnc = Cargar(r + "perilla_encendiendo"); sPerOn = Cargar(r + "perilla_on"); sPerBurn = Cargar(r + "perilla_burn");
        sCursor = Cargar(r + "cursor"); sCursorBrillo = Cargar(r + "cursor_brillo"); sRellenoQuieto = Cargar(r + "relleno_quieto");
        sRelleno = new Sprite[9]; for (int i = 0; i < 9; i++) sRelleno[i] = Cargar(r + "relleno_" + (i + 1));
        sHumo = new Sprite[6]; for (int i = 0; i < 6; i++) sHumo[i] = Cargar(r + "humo_" + (i + 1));
        sChispa = new Sprite[3]; for (int i = 0; i < 3; i++) sChispa[i] = Cargar(r + "chispa_" + (i + 1));

        contenedor = new GameObject("BarraPixel", typeof(RectTransform)).GetComponent<RectTransform>();
        contenedor.SetParent(transform, false);
        contenedor.anchorMin = contenedor.anchorMax = contenedor.pivot = new Vector2(0.5f, 0.5f);

        imgBase = CrearImagen("Base", sBase);
        imgRelleno = CrearImagen("Relleno", sRelleno[0]);
        imgRelleno.type = Image.Type.Filled;
        imgRelleno.fillMethod = Image.FillMethod.Horizontal;
        imgRelleno.fillOrigin = (int)Image.OriginHorizontal.Left;
        imgPerilla = CrearImagen("Perilla", sPerOff);
        imgCursor = CrearImagen("Cursor", sCursor);
        for (int i = 0; i < imgChispas.Length; i++) imgChispas[i] = CrearImagen("Chispa" + i, sChispa[0]);
        imgHumo = CrearImagen("Humo", sHumo[0]);

        AjustarTamano();
        Refrescar();
    }

    Sprite Cargar(string ruta)
    {
        Sprite s = Resources.Load<Sprite>(ruta);
        if (s == null) Debug.LogWarning($"[BarraDeCoccion] Falta el sprite Resources/{ruta}");
        return s;
    }

    Image CrearImagen(string nombre, Sprite sprite)
    {
        var go = new GameObject(nombre, typeof(RectTransform), typeof(Image));
        var rt = go.GetComponent<RectTransform>();
        rt.SetParent(contenedor, false);
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
        var img = go.GetComponent<Image>();
        img.sprite = sprite;
        img.raycastTarget = false;
        return img;
    }

    void Colocar(Image img, float x, float y, float w, float h)
    {
        var rt = img.rectTransform;
        rt.anchoredPosition = new Vector2(x * unidad, -y * unidad);
        rt.sizeDelta = new Vector2(w * unidad, h * unidad);
    }

    void AjustarTamano()
    {
        Rect r = raiz.rect;
        float u = Mathf.Min(r.width / AnchoArte, r.height / AltoArte) * tamano;
        if (escalaEnteraPixelPerfect) u = Mathf.Max(1f, Mathf.Floor(u));
        if (u <= 0f) u = 1f;
        unidad = u;
        contenedor.sizeDelta = new Vector2(AnchoArte * u, AltoArte * u);
        Colocar(imgBase, 0, 0, AnchoArte, AltoArte);
        Colocar(imgRelleno, PistaX0, 7, RellenoAncho, 8);
        Colocar(imgPerilla, 3, 4, 15, 15);
    }

    void OnValidate()
    {
        if (Application.isPlaying && construida && contenedor != null) { AjustarTamano(); Refrescar(); }
    }

    void OnRectTransformDimensionsChange()
    {
        if (construida && contenedor != null) { AjustarTamano(); Refrescar(); }
    }


    void CambiarEstado(Estado nuevo)
    {
        if (EstadoActual == nuevo) return;
        EstadoActual = nuevo;
        reloj = 0f; cuadro = 0;
    }

    void Update()
    {
        if (!construida) return;
        float paso = EstadoActual == Estado.Cocinando ? TRelleno
                   : EstadoActual == Estado.Listo ? TListo
                   : EstadoActual == Estado.Quemado ? TQuemado : 999f;
        tiempoEncendido += Time.deltaTime;
        reloj += Time.deltaTime;
        if (reloj >= paso) { reloj -= paso; cuadro++; Refrescar(); }
        else if (EstadoActual == Estado.Cocinando && tiempoEncendido < TEncender * 2f) Refrescar();
    }

    void Refrescar()
    {
        if (contenedor == null) return;
        bool par = cuadro % 2 == 0;

        imgBase.sprite = EstadoActual == Estado.Listo && !par ? sBaseVerde
                       : EstadoActual == Estado.Quemado && par ? sBaseRoja : sBase;

        imgPerilla.sprite = EstadoActual == Estado.Apagado ? sPerOff
                          : EstadoActual == Estado.Quemado ? sPerBurn
                          : (EstadoActual == Estado.Cocinando && tiempoEncendido < TEncender) ? sPerEnc : sPerOn;

        imgRelleno.enabled = EstadoActual != Estado.Apagado;
        imgRelleno.sprite = EstadoActual == Estado.Cocinando ? sRelleno[cuadro % sRelleno.Length] : sRellenoQuieto;
        imgRelleno.fillAmount = EstadoActual == Estado.Cocinando ? Mathf.Clamp01((cursorX - PistaX0) / RellenoAncho) : 1f;

        imgCursor.sprite = EstadoActual == Estado.Listo && !par ? sCursorBrillo : sCursor;
        Colocar(imgCursor, Mathf.Round(cursorX) - 3, 0, 7, 19);

        for (int i = 0; i < imgChispas.Length; i++)
        {
            int s = EstadoActual == Estado.Listo ? secuenciaChispa[(cuadro + i * 2) % secuenciaChispa.Length] : -1;
            imgChispas[i].enabled = s >= 0;
            if (s >= 0)
            {
                imgChispas[i].sprite = sChispa[s];
                Colocar(imgChispas[i], Mathf.Round(cursorX) + posChispas[i].x - 3, posChispas[i].y - 3, 7, 7);
            }
        }

        imgHumo.enabled = EstadoActual == Estado.Quemado;
        if (imgHumo.enabled)
        {
            imgHumo.sprite = sHumo[cuadro % sHumo.Length];
            Colocar(imgHumo, Mathf.Round(cursorX) - 8, 7 - 21, 17, 21);
        }

        float temblor = EstadoActual == Estado.Quemado ? secuenciaTemblor[cuadro % 3] : 0f;
        contenedor.anchoredPosition = new Vector2(temblor * unidad, 0f);
    }
}
