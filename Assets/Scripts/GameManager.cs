using System;
using System.Collections;
using System.Collections.Generic;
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
    int nivelActual = 1;
    public enum EstadoJuego
    {
        MenuPrincipal,
        EnJuego,
        Pausado,
        Victoria,
        Derrota
    }

    public EstadoJuego estadoJuegoActual = EstadoJuego.EnJuego;
    [SerializeField] private GameObject menuPrincipalUI;
    [SerializeField] private int temporizadorNivel;
    [SerializeField] private List<Cliente> clienteActual= new List<Cliente>();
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
            UI.Instancia.ActivarPanelVD(0);
        }
        else if (estadoJuegoActual == EstadoJuego.Derrota)
        {
            UI.Instancia.ActivarPanelVD(1);
        }
        else if (estadoJuegoActual == EstadoJuego.EnJuego)
        {
            SistemaTemporizadorDeJuego.Instancia.ActivarTemporizador = true;
        }
    }
}
