using UnityEngine;
using UnityEngine.UI;

// Reproduce una lista de sprites en loop. Funciona con Image (UI) o SpriteRenderer.
public class TituloAnimado : MonoBehaviour
{
    public Sprite[] frames;
    [Tooltip("60 ms por frame, igual que en Aseprite")]
    public float segundosPorFrame = 0.06f;
    [Tooltip("Sigue animando aunque el juego esté en pausa (Time.timeScale = 0)")]
    public bool tiempoSinEscala = true;

    Image img;
    SpriteRenderer sr;
    int indice;
    float tiempo;

    void Awake()
    {
        img = GetComponent<Image>();
        sr = GetComponent<SpriteRenderer>();
    }

    void OnEnable()
    {
        indice = 0;
        tiempo = 0f;
        Aplicar();
    }

    void Update()
    {
        if (frames == null || frames.Length == 0 || segundosPorFrame <= 0f) return;
        tiempo += tiempoSinEscala ? Time.unscaledDeltaTime : Time.deltaTime;
        while (tiempo >= segundosPorFrame)
        {
            tiempo -= segundosPorFrame;
            indice = (indice + 1) % frames.Length;
            Aplicar();
        }
    }

    void Aplicar()
    {
        if (frames == null || frames.Length == 0) return;
        if (img) img.sprite = frames[indice];
        if (sr) sr.sprite = frames[indice];
    }
}
