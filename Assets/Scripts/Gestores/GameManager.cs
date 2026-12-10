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
    private SelectorModoInicio selectorModo;

    public ConfiguracionNivel NivelActual => niveles[nivelActual - 1];

    public static bool HayPartidaGuardada => PlayerPrefs.HasKey(ClaveNivelGuardado);

    public event Action<ConfiguracionNivel> OnNivelCargado;

    public event Action OnLimpiarPartida;

    public event Action OnNivelSuperado;

    public int TotalNiveles => niveles.Count;

    #endregion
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
            BorrarProgreso();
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

    public void ReiniciarNivelActual()
    {
        pasoNivel = false;
        sistemaTemporizadorDeJuego.ActivarTemporizador = false;

        LimpiarPartidaSegura();

        forzarCargaNivel = true;
        VerificarSiPasarEstadoTutorial();
    }

    public void VolverAlMenuPrincipal()
    {
        pasoNivel = false;
        forzarCargaNivel = false;
        sistemaTemporizadorDeJuego.ActivarTemporizador = false;

        if (TutorialManager.Instancia != null)
            TutorialManager.Instancia.enTutorial = false;

        LimpiarPartidaSegura();
        CambiarEstadoJuego(EstadoJuego.MenuPrincipal);
    }
    public void MostrarSelectorModo()
    {
        if (selectorModo == null)
            selectorModo = new GameObject("SelectorModoInicio").AddComponent<SelectorModoInicio>();
        selectorModo.Mostrar();
    }

    private void LimpiarPartidaSegura()
    {
        if (OnLimpiarPartida == null)
            return;

        foreach (Delegate manejador in OnLimpiarPartida.GetInvocationList())
        {
            try
            {
                ((Action)manejador)();
            }
            catch (Exception error)
            {
                Debug.LogException(error);
            }
        }
    }

    private bool modoElegido;

    public void IniciarConModoElegido()
    {
        modoElegido = true;
        IniciarNuevaPartida();
    }

    public void IniciarNuevaPartida()
    {
        if (!modoElegido)
        {
            MostrarSelectorModo();
            return;
        }
        modoElegido = false;
        nivelActual = 1;
        pasoNivel = false;
        sistemaTemporizadorDeJuego.ActivarTemporizador = false;

        LimpiarPartidaSegura();

        forzarCargaNivel = true;
        VerificarSiPasarEstadoTutorial();
    }
    public void ContinuarNivel()
    {
        nivelActual = Mathf.Clamp(PlayerPrefs.GetInt(ClaveNivelGuardado, 1), 1, Mathf.Max(1, niveles.Count));
        pasoNivel = false;
        sistemaTemporizadorDeJuego.ActivarTemporizador = false;

        LimpiarPartidaSegura();

        forzarCargaNivel = true;
        VerificarSiPasarEstadoTutorial();
    }

    private void GuardarProgreso()
    {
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

    public Transform ObtenerTransformBoton(TipoBoton tipo)
    {
        ButtonData data = buttons.Find(b => b.tipoBoton == tipo);
        return data != null && data.boton != null ? data.boton.transform : null;
    }

    private static readonly Color ColorBotonBloqueado = new Color(0.45f, 0.45f, 0.45f, 1f);

    private static void PintarBoton(Button boton, bool activo)
    {
        if (boton == null)
            return;
        boton.interactable = activo;
        foreach (Graphic grafico in boton.GetComponentsInChildren<Graphic>(true))
            grafico.canvasRenderer.SetColor(activo ? Color.white : ColorBotonBloqueado);
    }

    public void ActivarTodosLosBotones()
    {
        foreach (ButtonData data in buttons)
            PintarBoton(data.boton, true);
    }

    public void DesactivarTodosLosBotones()
    {
        foreach (ButtonData data in buttons)
            PintarBoton(data.boton, false);
    }

    public void ActivarBoton(TipoBoton tipoSeleccionado)
    {
        ButtonData data = buttons.Find(b => b.tipoBoton == tipoSeleccionado);
        if (data != null)
            PintarBoton(data.boton, true);
    }

    #endregion
}