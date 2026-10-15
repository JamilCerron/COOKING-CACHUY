using System;
using UnityEngine;

public class SistemaRecaudacion : MonoBehaviour
{
    [SerializeField] int cuotaDiaria = 50;
    private int dineroAcumulado = 0;
    public int cuotaDiariaN2 = 75;
    public event Action<int> OnRecaudacionActualizada;
    public event Action<int> OnCuotaActualizada;

    public void ReiniciarDineroAcumulado()
    {
        dineroAcumulado = 0;
        OnRecaudacionActualizada?.Invoke(dineroAcumulado);
    }

    public void RecogerDinero(int cantidadRecogida)
    {
        dineroAcumulado += cantidadRecogida;
        OnRecaudacionActualizada?.Invoke(dineroAcumulado);
    }

    public void ActualizarCuotaDiaria(int nuevaCuota)
    {
        cuotaDiaria = nuevaCuota;
        OnCuotaActualizada?.Invoke(cuotaDiaria);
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
