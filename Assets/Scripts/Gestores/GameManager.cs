using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    #region Singleton

    public static GameManager Instancia;

    #endregion

    #region Enums

    // IMPORTANTE: no cambiar el orden de los valores (se usan por índice / serializados en el Inspector).

    public enum EstadoJuego
    {
        MenuPrincipal,
        Tutorial,
        EnJuego,
        Pausado,
        Victoria,
        Derrota,
    }

    public enum TipoBoton
    {
        BotonIrCorte,
        BotonIrCoccion,
        BotonIrEmplatado,
        BotonIrComedor,
    }

    #endregion

    #region Clases de datos (registros del Inspector)

    [Serializable]
    private class ButtonData
    {
        public TipoBoton tipoBoton;
        public Button boton;
    }

    #endregion

    #region Campos del Inspector

    [Header("REFERENCIAS")]
    [SerializeField] private NavegadorDePaneles navegadorDePaneles;
    [SerializeField] private SistemaTemporizadorDeJuego sistemaTemporizadorDeJuego;
    [SerializeField] private HUD hud;
    [SerializeField] private TransicionDeEstaciones transicionDeEstaciones;

    [Header("NIVELES (el índice 0 es el nivel 1)")]
    [SerializeField] private List<ConfiguracionNivel> niveles = new List<ConfiguracionNivel>();

    [Header("BOTONES DE ESTACIÓN")]
    [SerializeField] private List<ButtonData> buttons;

    #endregion

    #region Estado

    [Header("SOLO LECTURA")]
    public EstadoJuego estadoJuegoActual = EstadoJuego.MenuPrincipal;
    public int nivelActual = 1;
    public bool pasoNivel = false;

    private EstadoJuego estadoPrevio = EstadoJuego.MenuPrincipal;

    public ConfiguracionNivel NivelActual => niveles[nivelActual - 1];

    // Cada sistema se suscribe a este evento y se configura a sí mismo.
    public event Action<ConfiguracionNivel> OnNivelCargado;

    // Se mantiene por compatibilidad con quien ya lo escuchaba.
    public event Action OnNivelSuperado;

    #endregion

    #region Ciclo de vida de Unity

    private void Awake()
    {
        if (Instancia != null)
        {
            Destroy(gameObject);
            return;
        }

        Instancia = this;
    }

    private void Start()
    {
        IniciarEstadoJuego();
    }

    #endregion

    #region Máquina de estados

    public void CambiarEstadoJuego(EstadoJuego estadoNuevo)
    {
        if (estadoNuevo == EstadoJuego.EnJuego && TutorialManager.Instancia.enTutorial)
            estadoNuevo = EstadoJuego.Tutorial;

        estadoPrevio = estadoJuegoActual;
        estadoJuegoActual = estadoNuevo;
        IniciarEstadoJuego();
    }

    public void CambiarEstadoJuegoPorIndice(int indice)
    {
        CambiarEstadoJuego((EstadoJuego)indice);
    }

    /// <summary>Decide si se entra al tutorial o directo al juego según el progreso guardado.</summary>
    public void VerificarSiPasarEstadoTutorial()
    {
        TutorialManager tutorial = TutorialManager.Instancia;
        bool completado = tutorial.YaCompletado;

        tutorial.enTutorial = !completado;
        CambiarEstadoJuego(completado ? EstadoJuego.EnJuego : EstadoJuego.Tutorial);
    }

    public void IniciarEstadoJuego()
    {
        TutorialManager tutorial = TutorialManager.Instancia;

        // Si el tutorial ya se completó antes, se salta directamente al juego.
        if (estadoJuegoActual == EstadoJuego.Tutorial && tutorial.YaCompletado)
        {
            tutorial.enTutorial = false;
            estadoJuegoActual = EstadoJuego.EnJuego;
        }

        switch (estadoJuegoActual)
        {
            case EstadoJuego.MenuPrincipal:
                Time.timeScale = 0;
                navegadorDePaneles.CambiarPanel(0);
                break;

            case EstadoJuego.Tutorial:
                Time.timeScale = 1;
                navegadorDePaneles.CambiarPanel(NavegadorDePaneles.TipoPanel.HUD);
                tutorial.Iniciar();
                break;

            case EstadoJuego.EnJuego:
                ActivarBoton(TipoBoton.BotonIrCorte);
                ActivarBoton(TipoBoton.BotonIrCoccion);
                ActivarBoton(TipoBoton.BotonIrEmplatado);
                Time.timeScale = 1;
                sistemaTemporizadorDeJuego.ActivarTemporizador = true;
                navegadorDePaneles.CambiarPanel(NavegadorDePaneles.TipoPanel.HUD);

                // Si solo se reanuda desde la pausa, no se vuelve a cargar el nivel.
                if (estadoPrevio != EstadoJuego.Pausado)
                    VerificarSiPasoNivel(pasoNivel);
                break;

            case EstadoJuego.Pausado:
                Time.timeScale = 0;
                sistemaTemporizadorDeJuego.ActivarTemporizador = false;
                navegadorDePaneles.CambiarPanel(NavegadorDePaneles.TipoPanel.Pausa);
                break;

            case EstadoJuego.Victoria:
                Time.timeScale = 0;
                navegadorDePaneles.CambiarPanel(NavegadorDePaneles.TipoPanel.Victoria);
                break;

            case EstadoJuego.Derrota:
                Time.timeScale = 0;
                navegadorDePaneles.CambiarPanel(NavegadorDePaneles.TipoPanel.Derrota);
                break;
        }
    }

    #endregion

    #region Flujo de niveles

    private void VerificarSiPasoNivel(bool paso)
    {
        pasoNivel = false;

        if (paso)
            CargarCondicionesSiguienteNivel();
        else
            RecargarCondicionesNivelActual();
    }

    public void CargarCondicionesSiguienteNivel()
    {
        if (nivelActual >= niveles.Count)
        {
            pasoNivel = false;
            CambiarEstadoJuego(EstadoJuego.Victoria);
            Debug.Log("Se completaron todos los niveles configurados.");
            return;
        }

        nivelActual++;

        OnNivelSuperado?.Invoke();
        CargarNivel();
    }

    public void RecargarCondicionesNivelActual()
    {
        CargarNivel();
    }

    // Único punto de entrada: avanzar y reiniciar usan el mismo camino.
    private void CargarNivel()
    {
        if (niveles.Count == 0)
        {
            Debug.LogError("GameManager: la lista de niveles está vacía.", this);
            return;
        }

        OnNivelCargado?.Invoke(NivelActual);
        Time.timeScale = 1;
    }

    #endregion

    #region Utilidades de escena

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

    #endregion

    #region Botones de estación

    public void ActivarBoton(TipoBoton tipoSeleccionado)
    {
        ButtonData data = buttons.Find(b => b.tipoBoton == tipoSeleccionado);
        if (data != null)
            data.boton.interactable = true;
    }

    #endregion
}