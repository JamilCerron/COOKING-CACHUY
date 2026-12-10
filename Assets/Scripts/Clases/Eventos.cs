using UnityEngine;

public class Eventos : MonoBehaviour
{
    [Header("SISTEMAS")]
    [SerializeField] private SistemaRecaudacion sistemaRecaudacion;
    [SerializeField] private SistemaTemporizadorDeJuego temporizador;
    [SerializeField] private HUD hud;

    private void OnEnable()
    {
        // EVENTOS HUD
        Cliente.OnDialogoClienteActualizado += hud.ActualizarUIClientes;
        sistemaRecaudacion.OnRecaudacionActualizada += hud.ActualizarUIRecaudacionAcumulada;
        sistemaRecaudacion.OnCuotaActualizada += hud.ActualizarUIRecaudacionDiaria;

        // EVENTOS ECONOMÍA Y TIEMPO
        Cliente.OnPlatilloEntregado += sistemaRecaudacion.EmpezarARecogerDinero;
        temporizador.OnTiempoAgotado += sistemaRecaudacion.CobrarCuotaDiaria;
    }

    private void OnDisable()
    {
        // EVENTOS HUD
        Cliente.OnDialogoClienteActualizado -= hud.ActualizarUIClientes;
        sistemaRecaudacion.OnRecaudacionActualizada -= hud.ActualizarUIRecaudacionAcumulada;
        sistemaRecaudacion.OnCuotaActualizada -= hud.ActualizarUIRecaudacionDiaria;

        // EVENTOS ECONOMÍA Y TIEMPO
        Cliente.OnPlatilloEntregado -= sistemaRecaudacion.EmpezarARecogerDinero;
        temporizador.OnTiempoAgotado -= sistemaRecaudacion.CobrarCuotaDiaria;
    }
}