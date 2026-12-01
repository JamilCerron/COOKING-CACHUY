using UnityEngine;
using UnityEngine.UI;

public class BarraDiaNoche : MonoBehaviour
{
    [Header("Referencias")]
    public RectTransform barra;

    public RectTransform marcador;

    public Image imagenMarcador;

    [Header("Recorrido")]
    [Range(0f, 0.5f)] public float margenIzquierdo = 0.03f;
    [Range(0f, 0.5f)] public float margenDerecho = 0.03f;

    public float suavizado = 8f;

    [Header("Cambio sol → luna (opcional)")]
    public Sprite spriteDia;
    public Sprite spriteNoche;
    [Range(0f, 1f)] public float momentoNoche = 0.75f;

    [Header("Animación del marcador (opcional)")]
    public float alturaFlotar = 2f;
    public float velocidadFlotar = 3f;

    [Header("Aviso de poco tiempo (opcional)")]
    public float segundosAviso = 10f;
    public RectTransform lunaFinal;
    public float fuerzaLatido = 0.12f;
    public float velocidadLatido = 6f;

    private float progresoVisual;
    private Vector3 escalaLunaOriginal = Vector3.one;

    private void Awake()
    {
        if (barra == null) barra = GetComponent<RectTransform>();
        if (marcador != null && imagenMarcador == null)
            imagenMarcador = marcador.GetComponent<Image>();
        if (lunaFinal != null)
            escalaLunaOriginal = lunaFinal.localScale;
    }

    private void Update()
    {
        var temporizador = SistemaTemporizadorDeJuego.Instancia;
        if (temporizador == null || marcador == null) return;

        float total = temporizador.temporiadorALeer;
        if (total <= 0f) return;

        float progreso = Mathf.Clamp01(1f - temporizador.tiempoRestante / total);

        if (suavizado <= 0f || progreso < progresoVisual - 0.05f)
            progresoVisual = progreso;
        else
            progresoVisual = Mathf.Lerp(progresoVisual, progreso, Time.deltaTime * suavizado);

        MoverMarcador(progresoVisual);
        CambiarSprite(progresoVisual);
        LatidoLuna(temporizador);
    }

    private void MoverMarcador(float t)
    {
        float x = Mathf.Lerp(margenIzquierdo, 1f - margenDerecho, t);
        marcador.anchorMin = new Vector2(x, 0.5f);
        marcador.anchorMax = new Vector2(x, 0.5f);

        float y = alturaFlotar > 0f ? Mathf.Sin(Time.time * velocidadFlotar) * alturaFlotar : 0f;
        marcador.anchoredPosition = new Vector2(0f, y);
    }

    private void CambiarSprite(float t)
    {
        if (imagenMarcador == null || spriteDia == null || spriteNoche == null) return;

        Sprite deseado = t >= momentoNoche ? spriteNoche : spriteDia;
        if (imagenMarcador.sprite != deseado)
            imagenMarcador.sprite = deseado;
    }

    private void LatidoLuna(SistemaTemporizadorDeJuego temporizador)
    {
        if (lunaFinal == null || segundosAviso <= 0f) return;

        bool poquitoTiempo = temporizador.ActivarTemporizador
                             && temporizador.tiempoRestante <= segundosAviso;

        if (poquitoTiempo)
        {
            float latido = 1f + Mathf.Abs(Mathf.Sin(Time.time * velocidadLatido)) * fuerzaLatido;
            lunaFinal.localScale = escalaLunaOriginal * latido;
        }
        else
        {
            lunaFinal.localScale = escalaLunaOriginal;
        }
    }
}
