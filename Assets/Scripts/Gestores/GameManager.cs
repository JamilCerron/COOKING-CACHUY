using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("REFERENCIAS")]
    [SerializeField] private NavegadorDePaneles navegadorDePaneles;
    [SerializeField] private SistemaTemporizadorDeJuego sistemaTemporizadorDeJuego;
    [SerializeField] private HUD hud;
    [SerializeField] private ClienteSpwan clienteSpwan;
    public static GameManager Instancia;
    private const string ClaveTutorialCompletado = "TutorialCompletado";
    private void Awake()
    {
        if (Instancia == null)
        {
            Instancia = this;
            foreach (SpriteData spriteData in sprites)
            {
                if (spriteData.spriteRenderer != null)
                    spriteData.sortingOrderOriginal = spriteData.spriteRenderer.sortingOrder;
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public enum EstadoJuego
    {
        MenuPrincipal,
        Tutorial,
        EnJuego,
        Pausado,
        Victoria,
        Derrota,
    }

    public EstadoJuego estadoJuegoActual = EstadoJuego.MenuPrincipal;
    private EstadoJuego estadoDeJuegoAnterior;
    [SerializeField] private List<Cliente> clientesActualesEscena = new List<Cliente>();
    [SerializeField] private List<Cliente> clientesPorNivel = new List<Cliente>();



    [Header("SOLO LECTURA 1")]
    public int nivelActual = 1;
    public bool pasoNivel = false;

    public event Action OnNivelSuperado;


    private void Start()
    {
        estadoDeJuegoAnterior = estadoJuegoActual;
        IniciarEstadoJuego();
        Bloqueador = bloqueador.GetComponent<Bloqueador>();
    }
    public void CambiarEstadoJuego(EstadoJuego estadoNuevo)
    {
        if (estadoNuevo == EstadoJuego.EnJuego && enTutorial)
        {
            estadoNuevo = EstadoJuego.Tutorial;
        }

        estadoJuegoActual = estadoNuevo;
        IniciarEstadoJuego();
    }
    public void CambiarEstadoJuegoPorIndice(int indice)
    {
        CambiarEstadoJuego((EstadoJuego)indice);
    }
    public void IniciarEstadoJuego()
    {
        if (estadoJuegoActual == EstadoJuego.Tutorial && PlayerPrefs.GetInt(ClaveTutorialCompletado, 0) == 1)
        {
            enTutorial = false;
            estadoJuegoActual = EstadoJuego.EnJuego;
        }

        if (estadoJuegoActual == EstadoJuego.MenuPrincipal)
        {
            Time.timeScale = 0;
            navegadorDePaneles.CambiarPanel(0);
        }
        else if (estadoJuegoActual == EstadoJuego.Tutorial)
        {
            Time.timeScale = 1;
            navegadorDePaneles.CambiarPanel(NavegadorDePaneles.TipoPanel.HUD);
            if (corrutinaTutorial == null)
            {
                corrutinaTutorial = StartCoroutine(IniciarTutorial());
                clienteSpwan.StartCoroutine(clienteSpwan.CambiarLimite());
            }
        }
        else if (estadoJuegoActual == EstadoJuego.EnJuego)
        {
            ActivarBoton(TipoBoton.BotonIrCorte);
            ActivarBoton(TipoBoton.BotonIrCoccion);
            ActivarBoton(TipoBoton.BotonIrEmplatado);
            Time.timeScale = 1;
            sistemaTemporizadorDeJuego.ActivarTemporizador = true;
            navegadorDePaneles.CambiarPanel(NavegadorDePaneles.TipoPanel.HUD);
            VerificarSiPasoNivel(pasoNivel);
        }
        else if (estadoJuegoActual == EstadoJuego.Pausado)
        {
            Time.timeScale = 0;
            sistemaTemporizadorDeJuego.ActivarTemporizador = false;
            navegadorDePaneles.CambiarPanel(NavegadorDePaneles.TipoPanel.Pausa);
        }
        if (estadoJuegoActual == EstadoJuego.Victoria)
        {
            Time.timeScale = 0;
            navegadorDePaneles.CambiarPanel(NavegadorDePaneles.TipoPanel.Victoria);
        }
        else if (estadoJuegoActual == EstadoJuego.Derrota)
        {
            Time.timeScale = 0;
            navegadorDePaneles.CambiarPanel(NavegadorDePaneles.TipoPanel.Derrota);
        }
    }

    //public void InicializarClientes()
    //{
    //    List<TextMeshProUGUI> TMPClientes = new List<TextMeshProUGUI>();

    //    for (int i = 0; i < clientesActualesEscena.Count; i++)
    //    {
    //        TextMeshProUGUI textoEncontrado = clientesActualesEscena[i].gameObject.GetComponentInChildren<TextMeshProUGUI>();
    //        TMPClientes.Add(textoEncontrado);
    //    }
    //    for (int i = 0; i < clientesActualesEscena.Count; i++)
    //    {
    //        clientesActualesEscena[i].ActivarAutoiniciable();
    //        clientesActualesEscena[i].CopiarDatosPrefab(clientesPorNivel[nivelActual - 1]);
    //    }
    //    hud.ActualizarDialogosDeClientesDelNuevoNivel(TMPClientes);
    //}

    void VerificarSiPasoNivel(bool pasoNivel)
    {
        this.pasoNivel = false;

        if (pasoNivel)
        {
            CargarCondicionesSiguienteNivel();
        }
        else
        {
            RecargarCondicionesNivelActual();
        }
    }
    public void CargarCondicionesSiguienteNivel()
    {
        if (nivelActual >= clientesPorNivel.Count)
        {
            this.pasoNivel = false;
            CambiarEstadoJuego(EstadoJuego.Victoria);
            Debug.Log("Se completaron todos los niveles configurados.");
            return;
        }

        nivelActual++;

        GestorInventario.Instancia.ReiniciarTodoTicket();

        SistemaTemporizadorDeJuego.Instancia.temporiadorALeer = SistemaTemporizadorDeJuego.Instancia.temporiadorALeerN2;
        SistemaTemporizadorDeJuego.Instancia.tiempoRestante = SistemaTemporizadorDeJuego.Instancia.temporiadorALeerN2;
        SistemaTemporizadorDeJuego.Instancia.ActivarTemporizador = true;

        OnNivelSuperado?.Invoke();
        //InicializarClientes();
        Time.timeScale = 1;
    }

    public void RecargarCondicionesNivelActual()
    {
        SistemaTemporizadorDeJuego.Instancia.ReiniciarTemporizadorNivelActual();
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

#if UNITY_EDITOR
    [ContextMenu("Reiniciar progreso del tutorial")]
    private void ReiniciarProgresoTutorial()
    {
        PlayerPrefs.DeleteKey(ClaveTutorialCompletado);
        PlayerPrefs.Save();

        Debug.Log("Progreso del tutorial reiniciado.");
    }
#endif

    #region Tutorial


    public enum TipoSprite
    {
        Mesa1,
        Cliente1,
        Bloqueador,
        RecipienteCarne,
        RecipientePollo,
        RecipienteHigado,
        TablaDePicar,
        //Ticket, NO SE NECESITA, EN CAMBIO, SE HACE POR SU SORTING LAYER
        Cuchillo,
        TachoCorte,
        Rejilla,
        Olla,
        Sarten,
        TachoCoccion,
        Mezclador,
        Bandeja,
        PlatoDeBandeja,
        BandejaTiket,
        Carne,
        Pollo,
        Higado,
        Tiket1,
        Tiket2,
        Papa,
        PlatilloHigadoPrefab, //SE AGREGA DESDE GESTOR DE PLATILLOS
    }

    [Serializable]
    private class SpriteData
    {
        public TipoSprite tipoSprite;
        public SpriteRenderer spriteRenderer;

        [NonSerialized] public int sortingOrderOriginal;
    }
    public enum TipoGameObject
    {
        Bloqueador,
        TMP_Temporizador,
        TMP_RecaudacionDiaria,
        TMP_RecaudacionAcumulado,

    }
    [Serializable]
    private class GameObjectData
    {
        public TipoGameObject tipoGameObject;
        public GameObject objeto;
    }

    [Serializable]
    private class ButtonData
    {
        public TipoBoton tipoBoton;
        public Button boton;
    }

    public enum TipoBoton
    {
        BotonIrCorte,
        BotonIrCoccion,
        BotonIrEmplatado,
        BotonIrComedor,
    }

    [System.Serializable]
    public class CanvasData
    {
        public TipoCanvas tipoCanvas;
        public Canvas canvas;
    }
    public enum TipoCanvas
    {
        BarraDeCoccion,
        TextoTiket1,
        TextoTiket2,
    }
    [Header("CONFIGURACIÓN")]
    [SerializeField] private List<SpriteData> sprites;
    [SerializeField] private List<GameObjectData> gameObjects;
    [SerializeField] private List<ButtonData> buttons;
    [SerializeField] private List<CanvasData> canvases;
    [SerializeField] private TextMeshProUGUI TMP;
    [SerializeField] private GameObject bloqueador;
    [SerializeField] private TransicionDeEstaciones transicionDeEstaciones;
    [SerializeField] private PortaComandas portaComandas;
    private Coroutine corrutinaTutorial;

    public enum AccionEsperada
    {
        Cliente_ListoParaOrdenar,
        RegistrarPedido,
        PulsarBotonIrCorte,
        PulsarBloqueador,
        PulsarRecipienteCarne,
        PulsarRecipientePollo,
        PulsarRecipienteHigado,
        SoltarIngredienteSobreTabla,
        SoltarCuchilloSobreIngrediente,
        LlenarRejilla,
        PulsarBotonIrCoccion,
        ColocarIngredienteEnCocinador,
        PulsarCocinador,
        QuemarIngrediente,
        VaciarCocinador,
        AprobarMezcla,
        PulsarBotonIrEmplatado,
        ColocarTiketActivo,
        PulsarBotonIrComedor,
        EntregarPlatillo,
        TiketAnadido,
        CambiarEntreTikets,
    }

    private Bloqueador Bloqueador;
    private List<UnityEngine.Object> pulsablesEsperados = new();

    [Header("SOLO LECTURA 2")]
    public bool enTutorial = true;
    public bool continuar = false;

    public void ActivarCanvas(TipoCanvas tipoSeleccionado)
    {
        foreach (CanvasData canvasData in canvases)
        {
            if (canvasData.tipoCanvas == tipoSeleccionado)
            {
                canvasData.canvas.sortingOrder = 100;
                break;
            }
        }
    }
    public void DesactivarCanvas(TipoCanvas tipoSeleccionado)
    {
        foreach (CanvasData canvasData in canvases)
        {
            if (canvasData.tipoCanvas == tipoSeleccionado)
            {
                canvasData.canvas.sortingOrder = 5;
                break;
            }
        }
    }
    public void ActivarSprite(TipoSprite tipoSeleccionado)
    {
        foreach (SpriteData spriteData in sprites)
        {
            if (spriteData.tipoSprite != tipoSeleccionado)
                continue;

            Debug.Log(
                $"[ActivarSprite] Tipo: {tipoSeleccionado} | " +
                $"Referencia destruida o nula: " +
                $"{spriteData.spriteRenderer == null}"
            );

            if (spriteData.spriteRenderer == null)
            {
                Debug.LogError(
                    $"[ActivarSprite] La referencia de {tipoSeleccionado} " +
                    "está destruida."
                );
                return;
            }

            spriteData.spriteRenderer.sortingOrder =
     spriteData.sortingOrderOriginal * 10;
            return;
        }

        Debug.LogWarning(
            $"[ActivarSprite] No existe el registro de {tipoSeleccionado}."
        );
    }
    public void DesactivarSprite(TipoSprite tipoSeleccionado)
    {
        foreach (SpriteData spriteData in sprites)
        {
            if (spriteData.tipoSprite != tipoSeleccionado)
                continue;

            if (spriteData.spriteRenderer == null)
                return;

            spriteData.spriteRenderer.sortingOrder =
                spriteData.sortingOrderOriginal;

            return;
        }
    }

    public void ActivarGameObject(TipoGameObject tipoSeleccionado)
    {
        GameObject gameObjectSeleccionado = null;

        foreach (GameObjectData gameObjectData in gameObjects)
        {
            if (gameObjectData.tipoGameObject == tipoSeleccionado)
            {
                gameObjectSeleccionado = gameObjectData.objeto;
                gameObjectSeleccionado.SetActive(true);
            }
        }
    }
    public void DesactivarGameObject(TipoGameObject tipoSeleccionado)
    {
        GameObject gameObjectSeleccionado = null;

        foreach (GameObjectData gameObjectData in gameObjects)
        {
            if (gameObjectData.tipoGameObject == tipoSeleccionado)
            {
                gameObjectSeleccionado = gameObjectData.objeto;
                gameObjectSeleccionado.SetActive(false);
            }
        }
    }

    public void ActivarBoton(TipoBoton tipoSeleccionado)
    {
        Button botonSeleccionado = null;

        foreach (ButtonData buttonData in buttons)
        {
            if (buttonData.tipoBoton == tipoSeleccionado)
            {
                botonSeleccionado = buttonData.boton;
                botonSeleccionado.interactable = true;
                break;
            }
        }
    }
    public IEnumerator IniciarTutorial()
    {
        DesactivarGameObject(TipoGameObject.TMP_RecaudacionAcumulado);
        DesactivarGameObject(TipoGameObject.TMP_RecaudacionDiaria);
        DesactivarGameObject(TipoGameObject.TMP_Temporizador);
        EstablecerAccionesEsperadas(AccionEsperada.Cliente_ListoParaOrdenar);

        yield return new WaitUntil(() => continuar);
        continuar = false;


        TMP.text = $"Pulse sobre la mesa para atender el pedido.";
        ActivarGameObject(TipoGameObject.Bloqueador);
        ActivarSprite(TipoSprite.Mesa1);
        //ActivarSprite(TipoSprite.Cliente1);
        EstablecerAccionesEsperadas(AccionEsperada.RegistrarPedido);

        yield return new WaitUntil(() => continuar);
        continuar = false;

        TMP.text = $"Vaya a la Estación de Corte.";
        ActivarBoton(TipoBoton.BotonIrCorte);
        EstablecerAccionesEsperadas(AccionEsperada.PulsarBotonIrCorte);

        yield return new WaitUntil(() => continuar);
        continuar = false;

        TMP.text = $"El Tiket muestra los ingredientes y su tipo preparación.";
        ActivarSprite(TipoSprite.Tiket1);
        ActivarCanvas(TipoCanvas.TextoTiket1);
        ActivarGameObject(TipoGameObject.Bloqueador);
        yield return new WaitForSeconds(1.5f);
        TMP.text = $"El Tiket muestra los ingredientes y su tipo preparación.\n(PRESIONE EN CUALQUIER LUGAR PARA CONTINUAR)";
        EstablecerAccionesEsperadas(AccionEsperada.PulsarBloqueador);

        yield return new WaitUntil(() => continuar);
        continuar = false;

        TMP.text = $"Mantenga pulsado sobre los recipientes para extraer su contenido.";
        ActivarSprite(TipoSprite.Carne);
        ActivarSprite(TipoSprite.Pollo);
        ActivarSprite(TipoSprite.Higado);
        ActivarSprite(TipoSprite.RecipienteCarne);
        ActivarSprite(TipoSprite.RecipientePollo);
        ActivarSprite(TipoSprite.RecipienteHigado);
        EstablecerAccionesEsperadas(AccionEsperada.PulsarRecipienteCarne, AccionEsperada.PulsarRecipientePollo, AccionEsperada.PulsarRecipienteHigado);


        yield return new WaitUntil(() => continuar);
        continuar = false;

        TMP.text = $"Coloque el ingrediente extraído sobre la Tabla de Picar.";
        ActivarSprite(TipoSprite.TablaDePicar);
        EstablecerAccionesEsperadas(AccionEsperada.SoltarIngredienteSobreTabla);

        yield return new WaitUntil(() => continuar);
        continuar = false;


        TMP.text = $"Arrastre el cuchillo sobre el ingrediente para cortarlo.";
        ActivarSprite(TipoSprite.Cuchillo);
        EstablecerAccionesEsperadas(AccionEsperada.SoltarCuchilloSobreIngrediente);

        yield return new WaitUntil(() => continuar);
        continuar = false;

        TMP.text = $"Si usted se ha equivocado al cortar, siempre puede arrastrar el ingrediente al Tacho.";
        ActivarSprite(TipoSprite.TachoCorte);
        yield return new WaitForSeconds(1.5f);
        TMP.text = $"Si usted se ha equivocado al cortar, siempre puede arrastrar el ingrediente al Tacho.\n(PRESIONE PARA CONTINUAR)";
        EstablecerAccionesEsperadas(AccionEsperada.PulsarBloqueador);

        yield return new WaitUntil(() => continuar);
        continuar = false;


        TMP.text = $"La Rejilla almacena y transporta los ingredientes cortados.";
        ActivarSprite(TipoSprite.Rejilla);
        yield return new WaitForSeconds(1.5f);
        TMP.text = $"La Rejilla almacena y transporta los ingredientes cortados.\n(PRESIONE PARA CONTINUAR)";
        EstablecerAccionesEsperadas(AccionEsperada.PulsarBloqueador);

        yield return new WaitUntil(() => continuar);
        continuar = false;

        TMP.text = $"Termine de cortar los ingredientes requeridos y póngalos sobre la Rejilla.";
        yield return new WaitForSeconds(1.5f);
        TMP.text = $"Termine de cortar los ingredientes requeridos y póngalos sobre la Rejilla.\n(PRESIONE PARA CONTINUAR)";
        EstablecerAccionesEsperadas(AccionEsperada.PulsarBloqueador);

        yield return new WaitUntil(() => continuar);
        continuar = false;

        TMP.text = $"";
        DesactivarGameObject(TipoGameObject.Bloqueador);
        DesactivarSprite(TipoSprite.TachoCorte);
        DesactivarSprite(TipoSprite.Tiket1);
        DesactivarCanvas(TipoCanvas.TextoTiket1);
        DesactivarSprite(TipoSprite.Carne);
        DesactivarSprite(TipoSprite.Pollo);
        DesactivarSprite(TipoSprite.Higado);
        DesactivarSprite(TipoSprite.TablaDePicar);
        DesactivarSprite(TipoSprite.Rejilla);
        DesactivarSprite(TipoSprite.Cuchillo);
        DesactivarSprite(TipoSprite.RecipienteCarne);
        DesactivarSprite(TipoSprite.RecipienteHigado);
        DesactivarSprite(TipoSprite.RecipientePollo);
        EstablecerAccionesEsperadas(AccionEsperada.LlenarRejilla);

        yield return new WaitUntil(() => continuar);
        continuar = false;

        TMP.text = $"Vaya a la Estación de Cocción.";
        DesactivarSprite(TipoSprite.Higado);
        DesactivarSprite(TipoSprite.Papa);
        ActivarGameObject(TipoGameObject.Bloqueador);
        ActivarBoton(TipoBoton.BotonIrCoccion);
        EstablecerAccionesEsperadas(AccionEsperada.PulsarBotonIrCoccion);

        yield return new WaitUntil(() => continuar);
        continuar = false;


        TMP.text = $"Cocine los ingredientes colocándolos en la Olla o en la Sartén.";
        ActivarSprite(TipoSprite.Rejilla);
        ActivarSprite(TipoSprite.Carne);
        ActivarSprite(TipoSprite.Pollo);
        ActivarSprite(TipoSprite.Higado);
        ActivarSprite(TipoSprite.Papa);
        ActivarSprite(TipoSprite.Olla);
        ActivarSprite(TipoSprite.Sarten);
        EstablecerAccionesEsperadas(AccionEsperada.ColocarIngredienteEnCocinador);

        yield return new WaitUntil(() => continuar);
        continuar = false;

        TMP.text = $"Presione sobre ellos para empezar la cocción.";
        DesactivarSprite(TipoSprite.Rejilla);
        DesactivarSprite(TipoSprite.Papa);
        DesactivarSprite(TipoSprite.Higado);
        EstablecerAccionesEsperadas(AccionEsperada.PulsarCocinador);

        yield return new WaitUntil(() => continuar);
        continuar = false;

        TMP.text = $"La Barra indica el progreso de cocción.";
        DesactivarSprite(TipoSprite.Olla);
        DesactivarSprite(TipoSprite.Sarten);
        ActivarCanvas(TipoCanvas.BarraDeCoccion);
        EstablecerAccionesEsperadas(AccionEsperada.QuemarIngrediente);

        yield return new WaitUntil(() => continuar);
        continuar = false;

        TMP.text = $"Los ingredientes se queman pasados cierto tiempo sino los presiona para recogerlos.";
        yield return new WaitForSeconds(1.5f);
        TMP.text = $"Los ingredientes se queman pasados cierto tiempo sino los presiona para recogerlos.\n(PRESIONE PARA CONTINUAR)";
        EstablecerAccionesEsperadas(AccionEsperada.PulsarBloqueador);

        yield return new WaitUntil(() => continuar);
        continuar = false;

        TMP.text = $"Siempre podrá arrastrar la Olla o la Sartén hacia el Tacho para vaciarla.\nInténtelo ahora con la que contiene el ingrediente quemado.";
        ActivarSprite(TipoSprite.TachoCoccion);
        ActivarSprite(TipoSprite.Olla);
        ActivarSprite(TipoSprite.Sarten);
        EstablecerAccionesEsperadas(AccionEsperada.VaciarCocinador);

        yield return new WaitUntil(() => continuar);
        continuar = false;

        TMP.text = $"Recoger los ingredientes cocinados, los moverá al Mezclador.";
        DesactivarSprite(TipoSprite.TachoCoccion);
        DesactivarSprite(TipoSprite.Olla);
        DesactivarSprite(TipoSprite.Sarten);
        ActivarSprite(TipoSprite.Mezclador);
        yield return new WaitForSeconds(1.5f);
        TMP.text = $"Recoger los ingredientes cocinados, los moverá al Mezclador.\n(PRESIONE PARA CONTINUAR)";
        EstablecerAccionesEsperadas(AccionEsperada.PulsarBloqueador);

        yield return new WaitUntil(() => continuar);
        continuar = false;

        TMP.text = $"Pulsar sobre el Mezclador validará el platillo preparado, pero si el platillo no es el correcto se eliminará.";
        yield return new WaitForSeconds(1.5f);
        TMP.text = $"Pulsar sobre el Mezclador validará el platillo preparado, pero si el platillo no es el correcto se eliminará.\n(PRESIONE PARA CONTINUAR)";
        EstablecerAccionesEsperadas(AccionEsperada.PulsarBloqueador);

        yield return new WaitUntil(() => continuar);
        continuar = false;

        TMP.text = $"Termine de cocinar los ingredientes requeridos y póngalos sobre el Mezclador.";
        DesactivarCanvas(TipoCanvas.BarraDeCoccion);
        yield return new WaitForSeconds(1.5f);
        TMP.text = $"Termine de cocinar los ingredientes requeridos y póngalos sobre el Mezclador.\n(PRESIONE PARA CONTINUAR)";
        EstablecerAccionesEsperadas(AccionEsperada.PulsarBloqueador);

        yield return new WaitUntil(() => continuar);
        continuar = false;

        TMP.text = $"";
        DesactivarSprite(TipoSprite.Mezclador);
        DesactivarGameObject(TipoGameObject.Bloqueador);
        EstablecerAccionesEsperadas(AccionEsperada.AprobarMezcla);

        yield return new WaitUntil(() => continuar);
        continuar = false;

        TMP.text = $"Vaya a la Estación de Emplatado.";
        ActivarBoton(TipoBoton.BotonIrEmplatado);
        ActivarGameObject(TipoGameObject.Bloqueador);
        EstablecerAccionesEsperadas(AccionEsperada.PulsarBotonIrEmplatado);

        yield return new WaitUntil(() => continuar);
        continuar = false;

        TMP.text = $"El platillo necesita ser aprobado.";
        ActivarSprite(TipoSprite.PlatilloHigadoPrefab);
        ActivarSprite(TipoSprite.Bandeja);
        ActivarSprite(TipoSprite.PlatoDeBandeja);
        yield return new WaitForSeconds(1.5f);
        TMP.text = $"El platillo necesita ser aprobado.\n(PRESIONE PARA CONTINUAR)";
        EstablecerAccionesEsperadas(AccionEsperada.PulsarBloqueador);

        yield return new WaitUntil(() => continuar);
        continuar = false;

        TMP.text = $"Arrastre cualquier Ticket de la cola hacia la derecha para convertirlo en el Ticket Activo.";
        DesactivarSprite(TipoSprite.BandejaTiket);
        DesactivarSprite(TipoSprite.PlatilloHigadoPrefab);
        DesactivarSprite(TipoSprite.Bandeja);
        DesactivarSprite(TipoSprite.PlatoDeBandeja);
        ActivarSprite(TipoSprite.Tiket1);
        ActivarCanvas(TipoCanvas.TextoTiket1);
        InsertarTiketTuto();
        ActivarSprite(TipoSprite.Tiket2);
        ActivarCanvas(TipoCanvas.TextoTiket2);
        EstablecerAccionesEsperadas(AccionEsperada.CambiarEntreTikets);

        yield return new WaitUntil(() => continuar);
        continuar = false;

        TMP.text = $"Arrastre el Ticket Activo correspondiente hacia la bandeja para validarlo.";
        ActivarSprite(TipoSprite.BandejaTiket);
        EstablecerAccionesEsperadas(AccionEsperada.ColocarTiketActivo);

        yield return new WaitUntil(() => continuar);
        continuar = false;

        TMP.text = $"El platillo ha sido recogido, ahora vaya al comedor.";
        EstablecerAccionesEsperadas(AccionEsperada.PulsarBotonIrComedor);

        yield return new WaitUntil(() => continuar);
        continuar = false;

        DesactivarSprite(TipoSprite.BandejaTiket);
        DesactivarSprite(TipoSprite.Bandeja);
        TMP.text = $"Pulse sobre la mesa correspondiente para entrega el platillo.";
        EstablecerAccionesEsperadas(AccionEsperada.EntregarPlatillo);

        yield return new WaitUntil(() => continuar);
        continuar = false;

        TMP.text = $"¡Platillo entregado con éxito!";
        DesactivarSprite(TipoSprite.Cliente1);
        DesactivarSprite(TipoSprite.Mesa1);
        yield return new WaitForSeconds(1.5f);
        TMP.text = $"¡Platillo entregado con éxito!\n(PRESIONE PARA CONTINUAR)";

        EstablecerAccionesEsperadas(AccionEsperada.PulsarBloqueador);

        yield return new WaitUntil(() => continuar);
        continuar = false;

        TMP.text = $"Tutorial completado.\nAlcance la cuota diaria, antes que se termine el tiempo.";
        yield return new WaitForSeconds(1.5f);
        TMP.text = $"Tutorial completado.\nAlcance la cuota diaria, antes que se termine el tiempo.\n(PRESIONE PARA CONTINUAR)";

        EstablecerAccionesEsperadas(AccionEsperada.PulsarBloqueador);
        yield return new WaitUntil(() => continuar);
        continuar = false;

        PlayerPrefs.SetInt(ClaveTutorialCompletado, 1);
        PlayerPrefs.Save();

        enTutorial = false;

        TMP.text = $"";
        portaComandas.Limpiar();
        ActivarGameObject(TipoGameObject.TMP_RecaudacionAcumulado);
        ActivarGameObject(TipoGameObject.TMP_RecaudacionDiaria);
        ActivarGameObject(TipoGameObject.TMP_Temporizador);
        DesactivarGameObject(TipoGameObject.Bloqueador);
        CambiarEstadoJuego(EstadoJuego.EnJuego);
    }

    private readonly List<AccionEsperada> accionesEsperadas = new();

    public void EstablecerAccionesEsperadas(params AccionEsperada[] acciones)
    {
        accionesEsperadas.Clear();
        accionesEsperadas.AddRange(acciones);
    }

    public void VerificarContinuar(AccionEsperada accion)
    {
        if (!enTutorial || continuar || !accionesEsperadas.Contains(accion))
            return;

        continuar = true;
        accionesEsperadas.Clear();
    }
    #endregion

    public void AsignarSprite(TipoSprite tipoSeleccionado, SpriteRenderer spriteRenderer)
    {
        foreach (SpriteData spriteData in sprites)
        {
            if (spriteData.tipoSprite == tipoSeleccionado)
            {
                if (spriteData.spriteRenderer != spriteRenderer)
                {
                    spriteData.spriteRenderer = spriteRenderer;

                    spriteData.sortingOrderOriginal = spriteRenderer != null ? spriteRenderer.sortingOrder : 0;
                }

                return;
            }
        }

        sprites.Add(new SpriteData
        {
            tipoSprite = tipoSeleccionado,
            spriteRenderer = spriteRenderer,
            sortingOrderOriginal =
             spriteRenderer != null ? spriteRenderer.sortingOrder : 0
        });
    }
    public void AsignarCanvas(TipoCanvas tipoSeleccionado, Canvas canvas)
    {
        foreach (CanvasData canvasData in canvases)
        {
            if (canvasData.tipoCanvas == tipoSeleccionado)
            {
                canvasData.canvas = canvas;
                return;
            }
        }

        canvases.Add(new CanvasData
        {
            tipoCanvas = tipoSeleccionado,
            canvas = canvas
        });
    }

    [SerializeField] private Ticket prefabTicket;
    [SerializeField] private int idPlatilloTutorial;
    [SerializeField] private int idEntradaTutorial;
    [SerializeField] private int mesaAsignadaTutorial;

    public void InsertarTiketTuto()
    {
        if (!enTutorial) return;
        Ticket nuevoTicket = Instantiate(prefabTicket);

        int? idEntrada = idEntradaTutorial == 0
                         ? null
                         : idEntradaTutorial;

        nuevoTicket.Inicializar(idPlatilloTutorial, idEntrada, mesaAsignadaTutorial);

        SpriteRenderer spriteTicket = nuevoTicket.GetComponentInChildren<SpriteRenderer>(true);
        Canvas canvasTicket = nuevoTicket.GetComponentInChildren<Canvas>(true);


        if (spriteTicket == null || canvasTicket == null)
        {
            Debug.LogWarning("El ticket no tiene SpriteRenderer o Canvas.");
            Destroy(nuevoTicket.gameObject);
            return;
        }

        if (!portaComandas.EvaluarAnadir(nuevoTicket.transform))
        {
            Debug.LogWarning("No hay espacio para añadir el ticket.");
            Destroy(nuevoTicket.gameObject);
            return;
        }

        AsignarSprite(TipoSprite.Tiket2, spriteTicket);
        AsignarCanvas(TipoCanvas.TextoTiket2, canvasTicket);
    }

    public void VerificarSiPasarEstadoTutorial()
    {
        if (PlayerPrefs.GetInt(ClaveTutorialCompletado, 0) == 1)
        {
            enTutorial = false;
            CambiarEstadoJuego(EstadoJuego.EnJuego);
        }
        else
        {
            enTutorial = true;
            CambiarEstadoJuego(EstadoJuego.Tutorial);
        }
    }

#if UNITY_EDITOR
    [ContextMenu("Completar tutorial")]
    private void CompletarTutorial()
    {
        PlayerPrefs.SetInt(ClaveTutorialCompletado, 1);
        PlayerPrefs.Save();

        Debug.Log("Tutorial marcado como completado.");
    }
#endif
}
