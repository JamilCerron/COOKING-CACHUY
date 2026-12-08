using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class VolumenPausa : MonoBehaviour
{
    [Header("Dónde va")]
    public string nombreBotonesHUD = "Botones";
    public string nombreBotonMusica = "Button_Musica";
    public string nombreBotonSFX = "Button_SFX";
    public bool ocultarBotonesHUD = true;

    [Header("Iconos (vacío = los de los botones del HUD)")]
    public Sprite iconoMusica;
    public Sprite iconoSonido;
    public Sprite iconoMusicaApagada;
    public Sprite iconoSonidoApagado;

    [Header("Sprites del slider (vacío = bloques de color)")]
    public Sprite spriteFondo;
    public Sprite spriteRelleno;
    public Sprite spriteManija;

    [Header("Colores")]
    public Color colorFondo = new Color32(60, 44, 36, 255);
    public Color colorRelleno = new Color32(236, 170, 60, 255);
    public Color colorManija = new Color32(255, 244, 220, 255);
    public Color colorBorde = new Color32(30, 20, 16, 255);

    [Header("Tamaño y posición")]
    public Vector2 posicion = new Vector2(0f, -311f);
    public float separacionFilas = 95f;
    public float tamanoIcono = 80f;
    public Vector2 tamanoSlider = new Vector2(400f, 28f);
    public Vector2 tamanoManija = new Vector2(30f, 52f);
    public float espacioIconoSlider = 30f;

    static bool suscrito;

    static readonly FieldInfo campoOn =
        typeof(ToggleSpriteSwapController).GetField("normalOn", BindingFlags.Instance | BindingFlags.NonPublic);
    static readonly FieldInfo campoOff =
        typeof(ToggleSpriteSwapController).GetField("normalOff", BindingFlags.Instance | BindingFlags.NonPublic);

    Slider sliderMusica;
    Slider sliderSFX;
    Image imagenMusica;
    Image imagenSonido;
    ControladorVolumen controlador;
    bool construido;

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
        VolumenPausa existente = FindFirstObjectByType<VolumenPausa>(FindObjectsInactive.Include);
        if (existente != null)
        {
            existente.Construir();
            return;
        }

        RectTransform panel = null;
        foreach (RectTransform rt in FindObjectsByType<RectTransform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (rt.name == "Panel_Pausa (Nuevo)") { panel = rt; break; }
        if (panel == null) return;

        panel.gameObject.AddComponent<VolumenPausa>().Construir();
    }

    public void Construir()
    {
        if (construido) return;
        construido = true;

        Image botonMusica = BuscarBotonHUD(nombreBotonMusica);
        Image botonSFX = BuscarBotonHUD(nombreBotonSFX);
        if (iconoMusica == null) iconoMusica = SpriteDeBoton(botonMusica, campoOn);
        if (iconoSonido == null) iconoSonido = SpriteDeBoton(botonSFX, campoOn);
        if (iconoMusicaApagada == null) iconoMusicaApagada = SpriteDeBoton(botonMusica, campoOff);
        if (iconoSonidoApagado == null) iconoSonidoApagado = SpriteDeBoton(botonSFX, campoOff);

        if (ocultarBotonesHUD)
        {
            if (botonMusica != null) botonMusica.gameObject.SetActive(false);
            if (botonSFX != null) botonSFX.gameObject.SetActive(false);
        }

        RectTransform contenedor = NuevoRect("Volumen", transform);
        contenedor.anchorMin = contenedor.anchorMax = new Vector2(0.5f, 0.5f);
        contenedor.sizeDelta = new Vector2(tamanoIcono + espacioIconoSlider + tamanoSlider.x, separacionFilas * 2f);
        contenedor.anchoredPosition = posicion;

        sliderMusica = CrearFila("Musica", contenedor, iconoMusica, separacionFilas * 0.5f, out imagenMusica);
        sliderSFX = CrearFila("Sonido", contenedor, iconoSonido, -separacionFilas * 0.5f, out imagenSonido);

        sliderMusica.onValueChanged.AddListener(v =>
        {
            if (Controlador() != null) controlador.EstablecerVolumenMusica(v);
            ActualizarIconos();
        });
        sliderSFX.onValueChanged.AddListener(v =>
        {
            if (Controlador() != null) controlador.EstablecerVolumenSFX(v);
            ActualizarIconos();
        });

        Sincronizar();
    }

    void OnEnable()
    {
        if (construido) Sincronizar();
    }

    void Sincronizar()
    {
        if (Controlador() != null)
        {
            sliderMusica.SetValueWithoutNotify(controlador.NivelMusica);
            sliderSFX.SetValueWithoutNotify(controlador.NivelSFX);
        }
        ActualizarIconos();
    }

    void ActualizarIconos()
    {
        PonerIcono(imagenMusica, sliderMusica.value, iconoMusica, iconoMusicaApagada);
        PonerIcono(imagenSonido, sliderSFX.value, iconoSonido, iconoSonidoApagado);
    }

    static void PonerIcono(Image img, float valor, Sprite encendido, Sprite apagado)
    {
        if (img == null) return;
        Sprite s = valor <= 0.001f && apagado != null ? apagado : encendido;
        img.sprite = s;
        img.enabled = s != null;
    }

    static Sprite SpriteDeBoton(Image boton, FieldInfo campo)
    {
        if (boton == null) return null;
        ToggleSpriteSwapController t = boton.GetComponent<ToggleSpriteSwapController>();
        if (t != null && campo != null && campo.GetValue(t) is Sprite s && s != null) return s;
        return campo == campoOn ? boton.sprite : null;
    }

    ControladorVolumen Controlador()
    {
        if (controlador == null) controlador = FindFirstObjectByType<ControladorVolumen>(FindObjectsInactive.Include);
        return controlador;
    }

    Image BuscarBotonHUD(string nombre)
    {
        foreach (RectTransform rt in FindObjectsByType<RectTransform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (rt.name.Trim() != nombre) continue;
            if (rt.parent == null || rt.parent.name.Trim() != nombreBotonesHUD) continue;
            return rt.GetComponent<Image>();
        }
        return null;
    }

    Slider CrearFila(string nombre, RectTransform padre, Sprite icono, float y, out Image img)
    {
        float anchoTotal = tamanoIcono + espacioIconoSlider + tamanoSlider.x;

        RectTransform fila = NuevoRect(nombre, padre);
        fila.anchorMin = fila.anchorMax = new Vector2(0.5f, 0.5f);
        fila.sizeDelta = new Vector2(anchoTotal, Mathf.Max(tamanoIcono, tamanoManija.y));
        fila.anchoredPosition = new Vector2(0f, y);

        RectTransform rIcono = NuevoRect("Icono", fila);
        rIcono.anchorMin = rIcono.anchorMax = new Vector2(0f, 0.5f);
        rIcono.pivot = new Vector2(0f, 0.5f);
        rIcono.sizeDelta = Vector2.one * tamanoIcono;
        rIcono.anchoredPosition = Vector2.zero;
        img = rIcono.gameObject.AddComponent<Image>();
        img.sprite = icono;
        img.preserveAspect = true;
        img.raycastTarget = false;
        if (icono == null) img.enabled = false;

        RectTransform rSlider = NuevoRect("Slider", fila);
        rSlider.anchorMin = rSlider.anchorMax = new Vector2(0f, 0.5f);
        rSlider.pivot = new Vector2(0f, 0.5f);
        rSlider.sizeDelta = new Vector2(tamanoSlider.x, tamanoManija.y);
        rSlider.anchoredPosition = new Vector2(tamanoIcono + espacioIconoSlider, 0f);

        RectTransform borde = NuevoRect("Borde", rSlider);
        Estirar(borde, new Vector2(0f, 0.5f), new Vector2(1f, 0.5f));
        borde.sizeDelta = new Vector2(8f, tamanoSlider.y + 8f);
        Image iBorde = borde.gameObject.AddComponent<Image>();
        iBorde.color = colorBorde;
        iBorde.raycastTarget = false;
        if (spriteFondo != null) iBorde.enabled = false;

        RectTransform fondo = NuevoRect("Fondo", rSlider);
        Estirar(fondo, new Vector2(0f, 0.5f), new Vector2(1f, 0.5f));
        fondo.sizeDelta = new Vector2(0f, tamanoSlider.y);
        Image iFondo = fondo.gameObject.AddComponent<Image>();
        iFondo.sprite = spriteFondo;
        iFondo.color = spriteFondo != null ? Color.white : colorFondo;
        if (spriteFondo != null) iFondo.type = Image.Type.Sliced;

        RectTransform areaRelleno = NuevoRect("AreaRelleno", rSlider);
        Estirar(areaRelleno, new Vector2(0f, 0.5f), new Vector2(1f, 0.5f));
        areaRelleno.sizeDelta = new Vector2(0f, tamanoSlider.y);

        RectTransform relleno = NuevoRect("Relleno", areaRelleno);
        Estirar(relleno, Vector2.zero, Vector2.one);
        relleno.sizeDelta = Vector2.zero;
        Image iRelleno = relleno.gameObject.AddComponent<Image>();
        iRelleno.sprite = spriteRelleno;
        iRelleno.color = spriteRelleno != null ? Color.white : colorRelleno;
        iRelleno.raycastTarget = false;
        if (spriteRelleno != null) iRelleno.type = Image.Type.Sliced;

        RectTransform areaManija = NuevoRect("AreaManija", rSlider);
        Estirar(areaManija, Vector2.zero, Vector2.one);
        areaManija.sizeDelta = new Vector2(-tamanoManija.x, 0f);

        RectTransform manija = NuevoRect("Manija", areaManija);
        manija.anchorMin = new Vector2(0f, 0f);
        manija.anchorMax = new Vector2(0f, 1f);
        manija.sizeDelta = new Vector2(tamanoManija.x, 0f);
        Image iManija = manija.gameObject.AddComponent<Image>();
        iManija.sprite = spriteManija;
        iManija.color = spriteManija != null ? Color.white : colorManija;
        iManija.preserveAspect = spriteManija != null;

        if (spriteManija == null)
        {
            Outline o = manija.gameObject.AddComponent<Outline>();
            o.effectColor = colorBorde;
            o.effectDistance = new Vector2(4f, -4f);
        }

        Slider slider = rSlider.gameObject.AddComponent<Slider>();
        slider.fillRect = relleno;
        slider.handleRect = manija;
        slider.targetGraphic = iManija;
        slider.direction = Slider.Direction.LeftToRight;
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = 1f;
        Navigation nav = slider.navigation;
        nav.mode = Navigation.Mode.None;
        slider.navigation = nav;
        return slider;
    }

    static RectTransform NuevoRect(string nombre, Transform padre)
    {
        GameObject go = new GameObject(nombre, typeof(RectTransform));
        go.layer = padre.gameObject.layer;
        RectTransform rt = (RectTransform)go.transform;
        rt.SetParent(padre, false);
        rt.localScale = Vector3.one;
        return rt;
    }

    static void Estirar(RectTransform rt, Vector2 min, Vector2 max)
    {
        rt.anchorMin = min;
        rt.anchorMax = max;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
    }
}
