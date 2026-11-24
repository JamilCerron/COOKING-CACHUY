using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    #region Singleton y constantes

    public static GameManager Instancia;

    private const string ClaveNivelGuardado = "NivelGuardado";

    #endregion

    #region Enums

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
    private bool forzarCargaNivel = false;

    public ConfiguracionNivel NivelActual => niveles[nivelActual - 1];

    /// <summary>True si hay un nivel guardado (útil para habilitar el botón "Continuar").</summary>
    public static bool HayPartidaGuardada => PlayerPrefs.HasKey(ClaveNivelGuardado);

    // Cada sistema se suscribe a este evento y se configura a sí mismo.
    public event Action<ConfiguracionNivel> OnNivelCargado;

    // Se dispara antes de reiniciar nivel, continuar o volver al menú para limpiar objetos/estados en escena.
    public event Action OnLimpiarPartida;

    // Se mantiene por compatibilidad con quien ya lo escuchaba.
    public event Action OnNivelSuperado;

    public int TotalNiveles => niveles.Count;

    #endregion
    /// <summary>Terminó todos los niveles: borra el progreso y vuelve al menú.</summary>
    public void TerminarJuego()
    {
        BorrarProgreso();
        VolverAlMenuPrincipal();
    }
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
                sistemaTemporizadorDeJuego.ActivarTemporizador = false;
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

                // Si solo se reanuda desde la pausa (sin reinicio forzado), no se vuelve a cargar el nivel.
                if (forzarCargaNivel || estadoPrevio != EstadoJuego.Pausado)
                {
                    forzarCargaNivel = false;
                    VerificarSiPasoNivel(pasoNivel);
                }
                break;

            case EstadoJuego.Pausado:
                Time.timeScale = 0;
                sistemaTemporizadorDeJuego.ActivarTemporizador = false;
                navegadorDePaneles.CambiarPanel(NavegadorDePaneles.TipoPanel.Pausa);
                break;

            case EstadoJuego.Victoria:
                Time.timeScale = 0;
                sistemaTemporizadorDeJuego.ActivarTemporizador = false;
                navegadorDePaneles.CambiarPanel(NavegadorDePaneles.TipoPanel.Victoria);
                break;

            case EstadoJuego.Derrota:
                Time.timeScale = 0;
                sistemaTemporizadorDeJuego.ActivarTemporizador = false;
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
            BorrarProgreso(); // El juego se completó: ya no hay nada que continuar.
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

        GuardarProgreso();
        OnNivelCargado?.Invoke(NivelActual);
        Time.timeScale = 1;
    }

    #endregion

    #region Reinicio, menú y continuación (para OnClick)

    /// <summary>OnClick: empieza de cero el nivel actual sin recargar la escena.</summary>
    public void ReiniciarNivelActual()
    {
        pasoNivel = false;
        sistemaTemporizadorDeJuego.ActivarTemporizador = false;

        OnLimpiarPartida?.Invoke();

        forzarCargaNivel = true;
        VerificarSiPasarEstadoTutorial();
    }

    /// <summary>OnClick: limpia la partida actual y regresa al menú principal sin recargar la escena.</summary>
    public void VolverAlMenuPrincipal()
    {
        pasoNivel = false;
        forzarCargaNivel = false;
        sistemaTemporizadorDeJuego.ActivarTemporizador = false;

        if (TutorialManager.Instancia != null)
            TutorialManager.Instancia.enTutorial = false;

        OnLimpiarPartida?.Invoke();
        CambiarEstadoJuego(EstadoJuego.MenuPrincipal);
    }
    public void IniciarNuevaPartida()
    {
        nivelActual = 1;
        pasoNivel = false;
        sistemaTemporizadorDeJuego.ActivarTemporizador = false;

        OnLimpiarPartida?.Invoke();

        forzarCargaNivel = true;
        VerificarSiPasarEstadoTutorial();
    }
    /// <summary>
    /// OnClick: continúa desde el último nivel guardado sin recargar la escena.
    /// </summary>
    public void ContinuarNivel()
    {
        nivelActual = Mathf.Clamp(PlayerPrefs.GetInt(ClaveNivelGuardado, 1), 1, Mathf.Max(1, niveles.Count));
        pasoNivel = false;
        sistemaTemporizadorDeJuego.ActivarTemporizador = false;

        OnLimpiarPartida?.Invoke();

        forzarCargaNivel = true;
        VerificarSiPasarEstadoTutorial();
    }

    private void GuardarProgreso()
    {
        // El nivel 1 no se guarda: así "Continuar" solo está disponible con progreso real.
        if (nivelActual <= 1)
            return;

        PlayerPrefs.SetInt(ClaveNivelGuardado, nivelActual);
        PlayerPrefs.Save();
    }

    private void BorrarProgreso()
    {
        PlayerPrefs.DeleteKey(ClaveNivelGuardado);
        PlayerPrefs.Save();
    }

    #endregion

    #region Utilidades de aplicación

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