using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class DiaTransicion : MonoBehaviour
{
    [Header("Referencias (las llena el armador automático)")]
    public RectTransform contenido;
    public RectTransform movil;
    public GameObject candado;
    public RectTransform cartelInicio;
    public RectTransform cartelFin;
    public Image diaImagen;
    public Sprite[] diaSprites;
    public TMP_Text txtCuotaInicio;
    public TMP_Text txtCuotaFin;
    public TMP_Text txtRecaudado;
    public Button botonCocinar;
    public Button botonContinuar;
    public Image[] estrellas;
    public Sprite estrellaOro, estrellaGris;

    [Header("Botón del cartel final")]
    public Sprite continuarNormal;
    public Sprite continuarHover;
    public Sprite continuarPresionado;
    public Sprite menuNormal;
    public Sprite menuHover;
    public Sprite menuPresionado;

    [Header("Audio")]
    [SerializeField] private AudioClip sfxEstrella;

    [Header("Tiempos (segundos)")]
    public float tCaidaCartel = 0.55f;
    public float tSubidaCartel = 0.35f;
    public float tAbrir = 0.75f;
    public float tCerrar = 0.45f;
    public float tTemblor = 0.25f;
    public float tConteo = 0.9f;
    public float tEstrella = 0.28f;

    [Header("Saltar animación del cartel final")]
    public bool permitirSaltarFin = true;

    [Header("Medidas (unidades de canvas, arte x3)")]
    public float recorridoCortina = 411f;
    public float alturaOculto = 700f;
    public string prefijoMoneda = "";

    [Header("Arranque")]
    public bool mostrarInicioAlEmpezar = true;
    public int diaDePrueba = 1;
    public int cuotaDePrueba = 500;

    [Header("Eventos")]
    public UnityEvent alAbrirLocal;
    public UnityEvent alContinuar;

    [Header("AUDIO")]
    [SerializeField] protected ReproductorSFX reproductor;
    [SerializeField] private AudioClip clip_abrir;
    [SerializeField] private AudioClip clip_candado;
    [SerializeField] private AudioClip clip_cerrar;

    float yInicio, yFin;
    bool presionado;
    Coroutine actual;
    bool animandoFin;
    bool saltar;


    void Awake()
    {
        yInicio = cartelInicio.anchoredPosition.y;
        yFin = cartelFin.anchoredPosition.y;
        if (botonCocinar) botonCocinar.onClick.AddListener(() => presionado = true);
        if (botonContinuar == null && cartelFin) botonContinuar = cartelFin.GetComponentInChildren<Button>(true);
        if (botonContinuar) botonContinuar.onClick.AddListener(() => { if (!animandoFin) presionado = true; });
    }

    void Update()
    {
        if (animandoFin && permitirSaltarFin && ToqueEsteFrame()) saltar = true;
    }

    static bool ToqueEsteFrame()
    {
#if ENABLE_INPUT_SYSTEM
        return Pointer.current != null && Pointer.current.press.wasPressedThisFrame;
#else
        return Input.GetMouseButtonDown(0);
#endif
    }

    static bool DedoAbajo()
    {
#if ENABLE_INPUT_SYSTEM
        return Pointer.current != null && Pointer.current.press.isPressed;
#else
        return Input.GetMouseButton(0);
#endif
    }

    void Start()
    {
        if (mostrarInicioAlEmpezar) MostrarInicio(diaDePrueba, cuotaDePrueba);
    }

    public void MostrarInicio(int dia, int cuota)
    {
        Reiniciar(); actual = StartCoroutine(Inicio(dia, cuota));
    }

    public void MostrarFin(int dia, int cuota, int recaudado, int estrellasGanadas)
    {
        MostrarFin(dia, cuota, recaudado, estrellasGanadas, recaudado < cuota);
    }

    public void MostrarFin(int dia, int cuota, int recaudado, int estrellasGanadas, bool irAlMenu)
    {
        Reiniciar();
        PrepararBotonFin(irAlMenu);
        actual = StartCoroutine(Fin(dia, cuota, recaudado, estrellasGanadas));
    }

    void PrepararBotonFin(bool irAlMenu)
    {
        if (botonContinuar == null) return;
        Sprite normal = irAlMenu ? menuNormal : continuarNormal;
        if (normal == null) return;
        Sprite hover = irAlMenu ? menuHover : continuarHover;
        Sprite presionado = irAlMenu ? menuPresionado : continuarPresionado;
        if (botonContinuar.image != null) botonContinuar.image.sprite = normal;
        var estados = botonContinuar.spriteState;
        estados.highlightedSprite = hover != null ? hover : normal;
        estados.pressedSprite = presionado != null ? presionado : normal;
        estados.selectedSprite = normal;
        estados.disabledSprite = normal;
        botonContinuar.spriteState = estados;
    }

    Sprite[] diasExtra;

    Sprite SpriteDia(int dia)
    {
        if (diaSprites != null && dia >= 1 && dia <= diaSprites.Length && diaSprites[dia - 1] != null)
            return diaSprites[dia - 1];
        if (diasExtra == null) diasExtra = Resources.LoadAll<Sprite>("Dias/dias");
        string nombre = "dia_" + dia;
        foreach (Sprite extra in diasExtra)
            if (extra != null && extra.name == nombre) return extra;
        if (diaSprites == null || diaSprites.Length == 0) return null;
        return diaSprites[Mathf.Clamp(dia - 1, 0, diaSprites.Length - 1)];
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        if (continuarNormal != null && menuNormal != null) return;
        string ruta = "Assets/Sprites/UI/NUevos/Menu/botones_spritesheet_3x6.png";
        bool cambio = false;
        foreach (UnityEngine.Object o in UnityEditor.AssetDatabase.LoadAllAssetsAtPath(ruta))
        {
            if (!(o is Sprite sp)) continue;
            switch (sp.name)
            {
                case "boton_continuar_normal": if (continuarNormal == null) { continuarNormal = sp; cambio = true; } break;
                case "boton_continuar_hover": if (continuarHover == null) { continuarHover = sp; cambio = true; } break;
                case "boton_continuar_pressed": if (continuarPresionado == null) { continuarPresionado = sp; cambio = true; } break;
                case "boton_menu_normal": if (menuNormal == null) { menuNormal = sp; cambio = true; } break;
                case "boton_menu_hover": if (menuHover == null) { menuHover = sp; cambio = true; } break;
                case "boton_menu_pressed": if (menuPresionado == null) { menuPresionado = sp; cambio = true; } break;
            }
        }
        if (cambio) UnityEditor.EditorUtility.SetDirty(this);
    }
#endif

    [ContextMenu("Probar inicio (Play Mode)")] void ProbarInicio() => MostrarInicio(1, 500);
    [ContextMenu("Probar fin (Play Mode)")] void ProbarFin() => MostrarFin(1, 500, 532, 2);

    void Reiniciar()
    {
        if (actual != null) StopCoroutine(actual);
        animandoFin = false;
        saltar = false;
        contenido.anchoredPosition = Vector2.zero;
    }

    IEnumerator Inicio(int dia, int cuota)
    {
        gameObject.SetActive(true);
        cartelFin.gameObject.SetActive(false);
        SetCortina(0f); candado.SetActive(true);
        
        if (clip_candado != null)
            reproductor.ReproducirSFX_Corto(clip_candado);

        Sprite spriteDia = SpriteDia(dia);
        if (spriteDia != null) diaImagen.sprite = spriteDia;
        txtCuotaInicio.text = prefijoMoneda + cuota;

        cartelInicio.gameObject.SetActive(true);
        botonCocinar.interactable = false;
        yield return Anim(tCaidaCartel, t => SetY(cartelInicio, Mathf.LerpUnclamped(yInicio + alturaOculto, yInicio, EaseOutBack(t))));
        botonCocinar.interactable = true;

        presionado = false;
        while (!presionado) yield return null;
        botonCocinar.interactable = false;

        yield return Anim(tSubidaCartel, t => SetY(cartelInicio, Mathf.Lerp(yInicio, yInicio + alturaOculto, EaseIn(t))));
        cartelInicio.gameObject.SetActive(false);

        candado.SetActive(false);
        if (clip_abrir != null)
        {
            Debug.Log("Reproduciendo abriendo local");
            reproductor.ReproducirSFX_Corto(clip_abrir);
        }

        yield return Temblor(0.15f, 6f);
        yield return Anim(tAbrir, t => SetCortina(EaseInOut(t)));
        alAbrirLocal?.Invoke();
    }

    IEnumerator Fin(int dia, int cuota, int recaudado, int ganadas)
    {
        gameObject.SetActive(true);
        cartelInicio.gameObject.SetActive(false);
        cartelFin.gameObject.SetActive(false);
        candado.SetActive(false);
        SetCortina(1f);

        if (clip_cerrar != null)
            reproductor.ReproducirSFX_Corto(clip_cerrar);

        yield return Anim(tCerrar, t => SetCortina(1f - EaseIn(t)));
        candado.SetActive(true);
        
        if (clip_candado != null)
            reproductor.ReproducirSFX_Corto(clip_candado);

        yield return Temblor(tTemblor, 9f);

        txtCuotaFin.text = prefijoMoneda + cuota;
        txtRecaudado.text = prefijoMoneda + "0";
        foreach (var e in estrellas) e.rectTransform.localScale = Vector3.zero;
        if (botonContinuar) botonContinuar.interactable = false;

        cartelFin.gameObject.SetActive(true);
        saltar = false;
        animandoFin = true;
        yield return Anim(tCaidaCartel, t => SetY(cartelFin, Mathf.LerpUnclamped(yFin + alturaOculto, yFin, EaseOutBack(t))));

        yield return Anim(tConteo, t => txtRecaudado.text = prefijoMoneda + Mathf.RoundToInt(recaudado * EaseOut(t)));

        for (int i = 0; i < estrellas.Length; i++)
        {
            estrellas[i].sprite = i < ganadas ? estrellaOro : estrellaGris;

            if (i < ganadas && sfxEstrella != null)
            {
                if (reproductor != null) reproductor.ReproducirSFX_UI(sfxEstrella);
                else if (Camera.main != null) AudioSource.PlayClipAtPoint(sfxEstrella, Camera.main.transform.position);
            }

            var rt = estrellas[i].rectTransform;

            yield return Anim(tEstrella, t =>
            {
                float s = t < 0.6f
                    ? Mathf.Lerp(0f, 1.3f, t / 0.6f)
                    : Mathf.Lerp(1.3f, 1f, (t - 0.6f) / 0.4f);

                rt.localScale = Vector3.one * s;
            });

            yield return Esperar(0.08f);
        }

        if (saltar) while (DedoAbajo()) yield return null;
        animandoFin = false;
        saltar = false;

        if (botonContinuar)
        {
            botonContinuar.interactable = true;
            presionado = false;
            while (!presionado) yield return null;
            botonContinuar.interactable = false;
        }
        alContinuar?.Invoke();
    }

    void SetCortina(float abierta) => SetY(movil, recorridoCortina * abierta);
    static void SetY(RectTransform rt, float y) { var p = rt.anchoredPosition; p.y = y; rt.anchoredPosition = p; }

    IEnumerator Anim(float dur, Action<float> paso)
    {
        float t = 0f;
        while (t < dur && !(animandoFin && saltar)) { paso(t / dur); t += Time.unscaledDeltaTime; yield return null; }
        paso(1f);
    }

    IEnumerator Temblor(float dur, float fuerza)
    {
        float t = 0f;
        while (t < dur)
        {
            float k = 1f - t / dur;
            float x = Mathf.Round(UnityEngine.Random.Range(-fuerza, fuerza) * k / 3f) * 3f;
            float y = Mathf.Round(UnityEngine.Random.Range(-fuerza, fuerza) * 0.4f * k / 3f) * 3f;
            contenido.anchoredPosition = new Vector2(x, y);
            t += Time.unscaledDeltaTime; yield return null;
        }
        contenido.anchoredPosition = Vector2.zero;
    }

    IEnumerator Esperar(float s) { float t = 0; while (t < s && !(animandoFin && saltar)) { t += Time.unscaledDeltaTime; yield return null; } }

    static float EaseIn(float t) => t * t * t;
    static float EaseOut(float t) => 1f - Mathf.Pow(1f - t, 3f);
    static float EaseInOut(float t) => t * t * (3f - 2f * t);
    static float EaseOutBack(float t, float s = 1.4f) { t -= 1f; return t * t * ((s + 1f) * t + s) + 1f; }
}
