using System;
using UnityEngine;

public class SistemaRecaudacion : MonoBehaviour
{
    private int cuotaDiaria = 50;
    private int dineroAcumulado = 0;
    public int DineroAcumulado => dineroAcumulado;
    public bool CuotaCumplida => dineroAcumulado >= cuotaDiaria;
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

    private void Start()
    {
        if (GameManager.Instancia != null)
        {
            GameManager.Instancia.OnNivelCargado += AplicarNivel;
            ActualizarCuotaDiaria(GameManager.Instancia.NivelActual.cuotaDiaria);
        }

        ReiniciarDineroAcumulado();
    }
    private void AplicarNivel(ConfiguracionNivel nivel)
    {
        ActualizarCuotaDiaria(nivel.cuotaDiaria);
        ReiniciarDineroAcumulado();
    }

    private void OnDestroy()
    {
        if (GameManager.Instancia != null)
            GameManager.Instancia.OnNivelCargado -= AplicarNivel;
    }

    public void CobrarCuotaDiaria()
    {
        Debug.Log(CuotaCumplida ? "Cuota diaria alcanzada." : "No se pudo alcanzar la cuota diaria.");
    }
}
