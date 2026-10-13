using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instancia;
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
    public enum EstadoJuego
    {
        MenuPrincipal,
        EnJuego,
        Pausado,
        Victoria,
        Derrota
    }

    public EstadoJuego estadoJuegoActual = EstadoJuego.EnJuego;
    [SerializeField] private List<Cliente> clientesActualesEscena= new List<Cliente>();
    [SerializeField] private List<Cliente> clientesPorNivel = new List<Cliente>();
    public int nivelActual = 1;
    public bool pasoNivel = false;
    private void Start()
    {
        IniciarEstadoJuego();
    }
    public void CambiarEstadoJuego(EstadoJuego estadoJuego )
    {
        estadoJuegoActual = estadoJuego;
        IniciarEstadoJuego();
    }

    public void IniciarEstadoJuego()
    {
        if (estadoJuegoActual == EstadoJuego.Victoria)
        {
            Time.timeScale = 0;
            UI.Instancia.ActivarPanelVD(0);
        }
        else if (estadoJuegoActual == EstadoJuego.Derrota)
        {
            Time.timeScale = 0;
            UI.Instancia.ActivarPanelVD(1);
        }
        else if (estadoJuegoActual == EstadoJuego.EnJuego)
        {
            VerificarSiPasoNivel(pasoNivel);
        }
    }

    public void InicializarClientes()
    {
        List<TextMeshProUGUI> TMPClientes = new List<TextMeshProUGUI>();

        for (int i = 0; i < clientesActualesEscena.Count; i++)
        {
            TextMeshProUGUI textoEncontrado = clientesActualesEscena[i].gameObject.GetComponentInChildren<TextMeshProUGUI>();
            TMPClientes.Add(textoEncontrado);
        }

        for (int i = 0; i < clientesActualesEscena.Count; i++)
        {
            clientesActualesEscena[i].CopiarDatosPrefab(clientesPorNivel[nivelActual - 1]);
        }
        
        UI.Instancia.ActualizarDialogosDeClientesDelNuevoNivel(TMPClientes);
    }

    void VerificarSiPasoNivel(bool pasoNivel)
    {
        if (pasoNivel)
        {
            CargarCondicionesSiguienteNivel();
        }
        
        else
        {
            RecargarCondicionesNivelActual();
        } 
            
         pasoNivel = false;

    }
    public void CargarCondicionesSiguienteNivel()
    {
        nivelActual++;
        GestorInventario.Instancia.ReiniciarTodoTicket();
        SistemaTemporizadorDeJuego.Instancia.temporiadorALeer = SistemaTemporizadorDeJuego.Instancia.temporiadorALeerN2;
        SistemaTemporizadorDeJuego.Instancia.tiempoRestante = SistemaTemporizadorDeJuego.Instancia.temporiadorALeerN2;
        SistemaTemporizadorDeJuego.Instancia.ActivarTemporizador = true;
        SistemaRecaudacion.Instancia.ReiniciarDineroAcumulado();
        SistemaRecaudacion.Instancia.ActualizarCuotaDiaria(SistemaRecaudacion.Instancia.cuotaDiariaN2);

        InicializarClientes();
        Time.timeScale = 1; 
    }

    public void RecargarCondicionesNivelActual()
    {
        SistemaTemporizadorDeJuego.Instancia.ReiniciarTemporizadorNivelActual();
        InicializarClientes();
        Time.timeScale = 1; 
    }

}
