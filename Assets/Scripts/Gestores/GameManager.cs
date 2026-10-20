using System;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private NavegadorDePaneles navegadorDePaneles;
    [SerializeField] private SistemaTemporizadorDeJuego sistemaTemporizadorDeJuego;
    [SerializeField] private HUD hud;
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

    public EstadoJuego estadoJuegoActual = EstadoJuego.MenuPrincipal;
    [SerializeField] private List<Cliente> clientesActualesEscena = new List<Cliente>();
    [SerializeField] private List<Cliente> clientesPorNivel = new List<Cliente>();
    public int nivelActual = 1;
    public bool pasoNivel = false;

    public event Action OnNivelSuperado;


    private void Start()
    {
        IniciarEstadoJuego();
    }
    public void CambiarEstadoJuego(EstadoJuego estadoJuego)
    {
        estadoJuegoActual = estadoJuego;
        IniciarEstadoJuego();
    }
    public void CambiarEstadoJuegoPorIndice(int indice)
    {
        CambiarEstadoJuego((EstadoJuego)indice);
    }
    public void IniciarEstadoJuego()
    {
        if (estadoJuegoActual == EstadoJuego.Victoria)
        {
            Time.timeScale = 0;
            navegadorDePaneles.CambiarPanel(4);
        }
        else if (estadoJuegoActual == EstadoJuego.Derrota)
        {
            Time.timeScale = 0;
            navegadorDePaneles.CambiarPanel(5);
        }
        else if (estadoJuegoActual == EstadoJuego.EnJuego)
        {
            Time.timeScale = 1;
            sistemaTemporizadorDeJuego.ActivarTemporizador = true;
            navegadorDePaneles.CambiarPanel(2);
            //VerificarSiPasoNivel(pasoNivel);
        }
        else if (estadoJuegoActual == EstadoJuego.MenuPrincipal)
        {
            Time.timeScale = 0;
            navegadorDePaneles.CambiarPanel(0);

        }
        else if (estadoJuegoActual == EstadoJuego.Pausado)
        {
            Time.timeScale = 0;
            sistemaTemporizadorDeJuego.ActivarTemporizador = false;
            navegadorDePaneles.CambiarPanel(3);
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

        hud.ActualizarDialogosDeClientesDelNuevoNivel(TMPClientes);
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

        OnNivelSuperado?.Invoke(); //ESTA INCOMPLETO, ACTUALIZAR DESPUES (EN LA CLASE "EVENTOS")

        InicializarClientes();
        Time.timeScale = 1;
    }

    public void RecargarCondicionesNivelActual()
    {
        SistemaTemporizadorDeJuego.Instancia.ReiniciarTemporizadorNivelActual();
        InicializarClientes();
        Time.timeScale = 1;
    }

    public void RecargarEscena()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void SalirDelJuego()
    {
        Application.Quit();
        
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

}
