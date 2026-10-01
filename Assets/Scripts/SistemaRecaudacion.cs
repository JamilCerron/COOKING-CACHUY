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
    [SerializeField] int cuotaDiaria = 50;
    public int cuotaDiariaN2 = 75;
    public void ReiniciarDineroAcumulado()
    {
        dineroAcumulado = 0;
        UI.Instancia.ActualizarRecaudacionAcumulada(0);
    }

    public void RecogerDinero(int cantidadRecogida)
    {
        dineroAcumulado += cantidadRecogida;
        UI.Instancia.ActualizarRecaudacionAcumulada(dineroAcumulado);
    }


    public void ActualizarCuotaDiaria(int nuevaCuota)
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
            GameManager.Instancia.pasoNivel = true;
        }
        else
        {
            GameManager.Instancia.CambiarEstadoJuego(GameManager.EstadoJuego.Derrota);
            Debug.Log("No se pudo alcanzar la cuota diaria.");
        }
    }
}
