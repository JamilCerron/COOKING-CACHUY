using System;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    int nivelActual = 1;
    enum EstadoJuego
    {
        MenuPrincipal,
        EnJuego,
        Pausado,
        GameOver
    }

    private EstadoJuego estadoActual = EstadoJuego.MenuPrincipal;
    [SerializeField] private GameObject menuPrincipalUI;
    [SerializeField] private List<Cliente> clienteActual= new List<Cliente>();


    // Update is called once per frame
    void Update()
    {
        
    }
}
