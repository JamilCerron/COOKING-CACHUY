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
    public float tiempoRestante = 225; 
    public bool ActivarTemporizador = false;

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
            tiempoRestante = 0;
            SistemaRecaudacion.Instancia.CobrarCuotaDiaria();
            Debug.Log("¡Tiempo agotado!");
        }
    }
}
