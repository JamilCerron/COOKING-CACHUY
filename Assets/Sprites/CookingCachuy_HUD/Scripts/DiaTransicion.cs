using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Transición de inicio / fin del día de Cooking Cachuy.
/// Llamar desde tu GameManager:
///   transicion.MostrarInicio(dia, cuota);
///   transicion.MostrarFin(dia, cuota, recaudado, estrellasGanadas);
/// </summary>
public class DiaTransicion : MonoBehaviour
{
    [Header("Referencias (las llena el armador automático)")]
    public RectTransform contenido;
    public RectTransform movil;            // láminas + barra + candado
    public GameObject candado;
    public RectTransform cartelInicio;
    public RectTransform cartelFin;
    public Image diaImagen;
    public Sprite[] diaSprites;            // DÍA 1, DÍA 2, DÍA 3...
    public TMP_Text txtCuotaInicio;
    public TMP_Text txtCuotaFin;
    public TMP_Text txtRecaudado;
    public Button botonCocinar;
    [Tooltip("Arrastra aquí tu botón CONTINUAR (ponlo dentro de CartelFin/BotonContinuar_Slot)")]
    public Button botonContinuar;
    public Image[] estrellas;
    public Sprite estrellaOro, estrellaGris;

    [Header("Tiempos (segundos)")]
    public float tCaidaCartel = 0.55f;
    public float tSubidaCartel = 0.35f;
    public float tAbrir = 0.75f;
    public float tCerrar = 0.45f;
    public float tTemblor = 0.25f;
    public float tConteo = 0.9f;
    public float tEstrella = 0.28f;

    [Header("Medidas (unidades de canvas, arte x3)")]
    public float recorridoCortina = 411f;  // 137 px de arte * 3
    public float alturaOculto = 700f;
    public string prefijoMoneda = "";

    [Header("Al darle Play")]
    [Tooltip("Si está activo, el cartel de inicio cae solo al empezar la escena")]
    public bool mostrarInicioAlEmpezar = true;
    public int diaInicial = 1;
    public int cuotaInicial = 500;

    [Header("Eventos")]
    public UnityEvent alAbrirLocal;        // cuando la cortina terminó de subir
    public UnityEvent alContinuar;         // cuando presionan CONTINUAR en el fin

    float yInicio, yFin;
    bool presionado;
    bool esperandoClic;
    Coroutine actual;

    void Awake()
    {
        yInicio = cartelInicio.anchoredPosition.y;
        yFin = cartelFin.anchoredPosition.y;
        // si ya lo conectaste a mano en el OnClick del Inspector, no lo duplica
        if (botonCocinar && botonCocinar.onClick.GetPersistentEventCount() == 0) botonCocinar.onClick.AddListener(AlClicCocinar);
        if (botonContinuar == null && cartelFin) botonContinuar = cartelFin.GetComponentInChildren<Button>(true);
        if (botonContinuar && botonContinuar.onClick.GetPersistentEventCount() == 0) botonContinuar.onClick.AddListener(AlClicContinuar);
    }

    void Start()
    {
        if (mostrarInicioAlEmpezar) MostrarInicio(diaInicial, cuotaInicial);
    }

    public void AlClicCocinar()
    {
        Debug.Log("[DiaTransicion] clic en ¡A COCINAR!");
        if (esperandoClic) { presionado = true; return; }
        // nadie llamó a MostrarInicio: igual abrimos el local
        Reiniciar(); actual = StartCoroutine(AbrirLocal());
    }

    public void AlClicContinuar()
    {
        Debug.Log("[DiaTransicion] clic en CONTINUAR");
        presionado = true;
    }

    // ---------------- API ----------------
    public void MostrarInicio(int dia, int cuota)
    {
        Reiniciar(); actual = StartCoroutine(Inicio(dia, cuota));
    }

    public void MostrarFin(int dia, int cuota, int recaudado, int estrellasGanadas)
    {
        Reiniciar(); actual = StartCoroutine(Fin(dia, cuota, recaudado, estrellasGanadas));
    }

    [ContextMenu("Probar inicio (Play Mode)")] void ProbarInicio() => MostrarInicio(1, 500);
    [ContextMenu("Probar fin (Play Mode)")] void ProbarFin() => MostrarFin(1, 500, 532, 2);

    void Reiniciar()
    {
        if (actual != null) StopCoroutine(actual);
        esperandoClic = false;
        contenido.anchoredPosition = Vector2.zero;
    }

    // ---------------- secuencias ----------------
    IEnumerator Inicio(int dia, int cuota)
    {
        gameObject.SetActive(true);
        cartelFin.gameObject.SetActive(false);
        SetCortina(0f); candado.SetActive(true);

        if (diaSprites != null && diaSprites.Length > 0)
        {
            diaImagen.sprite = diaSprites[Mathf.Clamp(dia - 1, 0, diaSprites.Length - 1)];
        }
        txtCuotaInicio.text = prefijoMoneda + cuota;

        cartelInicio.gameObject.SetActive(true);
        botonCocinar.interactable = false;
        yield return Anim(tCaidaCartel, t => SetY(cartelInicio, Mathf.LerpUnclamped(yInicio + alturaOculto, yInicio, EaseOutBack(t))));
        botonCocinar.interactable = true;

        presionado = false; esperandoClic = true;
        while (!presionado) yield return null;
        esperandoClic = false;
        yield return AbrirLocal();
    }

    IEnumerator AbrirLocal()
    {
        botonCocinar.interactable = false;
        yield return Anim(tSubidaCartel, t => SetY(cartelInicio, Mathf.Lerp(yInicio, yInicio + alturaOculto, EaseIn(t))));
        cartelInicio.gameObject.SetActive(false);

        candado.SetActive(false);
        yield return Temblor(0.15f, 6f);                 // destraba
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

        yield return Anim(tCerrar, t => SetCortina(1f - EaseIn(t)));
        candado.SetActive(true);
        yield return Temblor(tTemblor, 9f);              // golpe al cerrar

        txtCuotaFin.text = prefijoMoneda + cuota;
        txtRecaudado.text = prefijoMoneda + "0";
        foreach (var e in estrellas) e.rectTransform.localScale = Vector3.zero;
        if (botonContinuar) botonContinuar.interactable = false;

        cartelFin.gameObject.SetActive(true);
        yield return Anim(tCaidaCartel, t => SetY(cartelFin, Mathf.LerpUnclamped(yFin + alturaOculto, yFin, EaseOutBack(t))));

        yield return Anim(tConteo, t => txtRecaudado.text = prefijoMoneda + Mathf.RoundToInt(recaudado * EaseOut(t)));

        for (int i = 0; i < estrellas.Length; i++)
        {
            estrellas[i].sprite = i < ganadas ? estrellaOro : estrellaGris;
            var rt = estrellas[i].rectTransform;
            yield return Anim(tEstrella, t =>
            {
                float s = t < 0.6f ? Mathf.Lerp(0f, 1.3f, t / 0.6f) : Mathf.Lerp(1.3f, 1f, (t - 0.6f) / 0.4f);
                rt.localScale = Vector3.one * s;
            });
            yield return Esperar(0.08f);
        }

        if (botonContinuar)
        {
            botonContinuar.interactable = true;
            presionado = false;
            while (!presionado) yield return null;
            botonContinuar.interactable = false;
        }
        alContinuar?.Invoke();
    }

    // ---------------- utilidades ----------------
    void SetCortina(float abierta) => SetY(movil, recorridoCortina * abierta);   // 0 cerrada, 1 abierta
    static void SetY(RectTransform rt, float y) { var p = rt.anchoredPosition; p.y = y; rt.anchoredPosition = p; }

    IEnumerator Anim(float dur, Action<float> paso)
    {
        float t = 0f;
        while (t < dur) { paso(t / dur); t += Time.unscaledDeltaTime; yield return null; }
        paso(1f);
    }

    IEnumerator Temblor(float dur, float fuerza)
    {
        float t = 0f;
        while (t < dur)
        {
            float k = 1f - t / dur;
            // pasos de 3 unidades = 1 pixel de arte, para que no se vea borroso
            float x = Mathf.Round(UnityEngine.Random.Range(-fuerza, fuerza) * k / 3f) * 3f;
            float y = Mathf.Round(UnityEngine.Random.Range(-fuerza, fuerza) * 0.4f * k / 3f) * 3f;
            contenido.anchoredPosition = new Vector2(x, y);
            t += Time.unscaledDeltaTime; yield return null;
        }
        contenido.anchoredPosition = Vector2.zero;
    }

    IEnumerator Esperar(float s) { float t = 0; while (t < s) { t += Time.unscaledDeltaTime; yield return null; } }

    static float EaseIn(float t) => t * t * t;
    static float EaseOut(float t) => 1f - Mathf.Pow(1f - t, 3f);
    static float EaseInOut(float t) => t * t * (3f - 2f * t);
    static float EaseOutBack(float t, float s = 1.4f) { t -= 1f; return t * t * ((s + 1f) * t + s) + 1f; }
}
