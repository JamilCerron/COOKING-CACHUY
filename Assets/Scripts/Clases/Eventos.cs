using UnityEngine;

public class Eventos : MonoBehaviour
{
    [SerializeField] private SistemaRecaudacion sistemaRecaudacion;
    [SerializeField] private SistemaPedidos sistemaPedidos;
    [SerializeField] private SistemaTemporizadorDeJuego temporizador;
    [SerializeField] private HUD hud;
    private void OnEnable()
    {
        //EVENTOS HUD
        Cliente.OnDialogoClienteActualizado += hud.ActualizarUIClientes;
        sistemaRecaudacion.OnRecaudacionActualizada += hud.ActualizarUIRecaudacionAcumulada;
        sistemaRecaudacion.OnCuotaActualizada += hud.ActualizarUIRecaudacionDiaria;

        //EVENTOS GAME MANAGER
        GameManager.Instancia.OnNivelSuperado += sistemaRecaudacion.ReiniciarDineroAcumulado;
        GameManager.Instancia.OnNivelSuperado += ActualizarCuotaNivel2;

        //EVENTOS RESTO
        Cliente.OnPlatilloEntregado += sistemaRecaudacion.RecogerDinero;
        temporizador.OnTiempoAgotado += sistemaRecaudacion.CobrarCuotaDiaria;

    }
    private void OnDisable()
    {
        //EVENTOS HUD
        Cliente.OnDialogoClienteActualizado -= hud.ActualizarUIClientes;
        sistemaRecaudacion.OnRecaudacionActualizada -= hud.ActualizarUIRecaudacionAcumulada;
        sistemaRecaudacion.OnCuotaActualizada += hud.ActualizarUIRecaudacionDiaria;

        //EVENTOS GAME MANAGER
        GameManager.Instancia.OnNivelSuperado -= sistemaRecaudacion.ReiniciarDineroAcumulado;
        GameManager.Instancia.OnNivelSuperado -= ActualizarCuotaNivel2;

        //EVENTOS RESTO
        Cliente.OnPlatilloEntregado -= sistemaRecaudacion.RecogerDinero;
        temporizador.OnTiempoAgotado -= sistemaRecaudacion.CobrarCuotaDiaria;
    }

    private void ActualizarCuotaNivel2()
    {
        sistemaRecaudacion.ActualizarCuotaDiaria(sistemaRecaudacion.cuotaDiariaN2);
    }
}