using UnityEngine;

public class SistemaRecaudacion : MonoBehaviour
{
    public static SistemaRecaudacion Instancia;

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

    int dineroAcumulado = 0;
    int cuotaDiaria = 100; // Cuota diaria de recaudación

    void ReiniciarDineroAcumulado()
    {
        dineroAcumulado = 0;
        UI.Instancia.ActualizarRecaudacionAcumulada(0);
    }

    public void RecogerDinero(int cantidadRecogida)
    {
        dineroAcumulado += cantidadRecogida;
        UI.Instancia.ActualizarRecaudacionAcumulada(dineroAcumulado);
    }


    void ActualizarCuotaDiaria(int nuevaCuota)
    {
        cuotaDiaria = nuevaCuota;
        UI.Instancia.ActualizarCuotaDiaria(cuotaDiaria);
    }

    void Start()
    {
        ActualizarCuotaDiaria(cuotaDiaria);
        ReiniciarDineroAcumulado();
    }
        
    public void CobrarCuotaDiaria()
    {
        if(dineroAcumulado >= cuotaDiaria)
        {
            GameManager.Instancia.CambiarEstadoJuego(GameManager.EstadoJuego.Victoria);
        }
        else
        {
            GameManager.Instancia.CambiarEstadoJuego(GameManager.EstadoJuego.Derrota);
            Debug.Log("No se pudo alcanzar la cuota diaria.");
        }
    }
}
