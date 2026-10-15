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
    public float temporiadorALeer = 300;
    public float temporiadorALeerN2 = 275;
    public float tiempoRestante; 
    public bool ActivarTemporizador = false;

    public event Action OnTiempoAgotado;
    void Update()
    {
        Temporizador();
    }
    void Temporizador()
    {
        if(!ActivarTemporizador) return;
        
        tiempoRestante -= Time.deltaTime;

        if(tiempoRestante <= 0)
        {
            ActivarTemporizador = false;
            OnTiempoAgotado?.Invoke();
            Debug.Log("¡Tiempo agotado!");
        }
    }

    public void ReiniciarTemporizadorNivelActual()
    {
        tiempoRestante = temporiadorALeer;
        ActivarTemporizador = true;
    }
}
