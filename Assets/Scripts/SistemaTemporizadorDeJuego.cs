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

    // Tiempo total del nivel actual (lo asigna ConfiguracionNivel).
    [HideInInspector] public float temporiadorALeer;
    public float tiempoRestante;
    public bool ActivarTemporizador = false;

    public event Action OnTiempoAgotado;

    private void Start()
    {
        if (GameManager.Instancia != null)
            GameManager.Instancia.OnNivelCargado += AplicarNivel;
    }

    private void OnDestroy()
    {
        if (GameManager.Instancia != null)
            GameManager.Instancia.OnNivelCargado -= AplicarNivel;
    }

    private void Update()
    {
        Temporizador();
    }

    private void Temporizador()
    {
        if (!ActivarTemporizador) return;

        tiempoRestante -= Time.deltaTime;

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
        tiempoRestante = temporiadorALeer;
        ActivarTemporizador = true;
    }
}