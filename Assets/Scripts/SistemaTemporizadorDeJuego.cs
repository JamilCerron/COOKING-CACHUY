using System;
using UnityEngine;

public class SistemaTemporizadorDeJuego : MonoBehaviour
{
    public static SistemaTemporizadorDeJuego Instancia;

    private void Awake()
    {
        if (Instancia == null)
        {
            Instancia = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    [HideInInspector] public float temporiadorALeer;
    public float tiempoRestante;
    public bool ActivarTemporizador = false;

    [Header("AUDIO")]
    [SerializeField] private ReproductorSFX reproductorSFX;
    [SerializeField] private AudioClip clip_ultimoCuarto;

    private bool mitadNotificada = false;
    private bool cuartoNotificado = false;

    public event Action OnTiempoAgotado;
    public event Action OnMitadTiempo;

    private void Start()
    {
        if (GameManager.Instancia != null)
        {
            GameManager.Instancia.OnNivelCargado += AplicarNivel;
            GameManager.Instancia.OnLimpiarPartida += DetenerSonidos;
        }
    }

    private void OnDestroy()
    {
        if (GameManager.Instancia != null)
        {
            GameManager.Instancia.OnNivelCargado -= AplicarNivel;
            GameManager.Instancia.OnLimpiarPartida -= DetenerSonidos;
        }
    }

    private void DetenerSonidos()
    {
        if (reproductorSFX != null)
            reproductorSFX.DetenerTodosLosSFX();
    }

    private void Update()
    {
        Temporizador();
    }

    private void Temporizador()
    {
        if (!ActivarTemporizador) return;

        tiempoRestante -= Time.deltaTime;

        if (!mitadNotificada && tiempoRestante <= temporiadorALeer / 2f)
        {
            mitadNotificada = true;
            OnMitadTiempo?.Invoke();
        }

        if (!cuartoNotificado && tiempoRestante <= temporiadorALeer * 0.25f)
        {
            cuartoNotificado = true;

            if (reproductorSFX != null)
                reproductorSFX.ReproducirLoop_Temporizador(clip_ultimoCuarto);
        }

        if (tiempoRestante <= 0)
        {
            ActivarTemporizador = false;
            OnTiempoAgotado?.Invoke();
            Debug.Log("¡Tiempo agotado!");
        }
    }

    private void AplicarNivel(ConfiguracionNivel nivel)
    {
        temporiadorALeer = nivel.tiempoDelNivel;
        ReiniciarTemporizadorNivelActual();
    }

    public void ReiniciarTemporizadorNivelActual()
    {
        if (reproductorSFX != null)
            reproductorSFX.DetenerLoop_Temporizador();
        tiempoRestante = temporiadorALeer;
        mitadNotificada = false;
        cuartoNotificado = false;
        ActivarTemporizador = true;
    }
}