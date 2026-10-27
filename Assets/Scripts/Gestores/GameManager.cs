using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("REFERENCIAS")]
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
        Tutorial,
        EnJuego,
        Pausado,
        Victoria,
        Derrota,
    }

    public EstadoJuego estadoJuegoActual = EstadoJuego.MenuPrincipal;
    [SerializeField] private List<Cliente> clientesActualesEscena = new List<Cliente>();
    [SerializeField] private List<Cliente> clientesPorNivel = new List<Cliente>();



    [Header("SOLO LECTURA 1")]
    public int nivelActual = 1;
    public bool pasoNivel = false;

    public event Action OnNivelSuperado;


    private void Start()
    {
        IniciarEstadoJuego();
        Bloqueador = bloqueador.GetComponent<Bloqueador>();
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
        if (estadoJuegoActual == EstadoJuego.MenuPrincipal)
        {
            Time.timeScale = 0;
            navegadorDePaneles.CambiarPanel(0);
        }
        else if (estadoJuegoActual == EstadoJuego.Tutorial)
        {
            Time.timeScale = 1;
            navegadorDePaneles.CambiarPanel(NavegadorDePaneles.TipoPanel.HUD);
            StartCoroutine(IniciarTutorial());
        }
        else if (estadoJuegoActual == EstadoJuego.EnJuego)
        {
            Time.timeScale = 1;
            sistemaTemporizadorDeJuego.ActivarTemporizador = true;
            navegadorDePaneles.CambiarPanel(NavegadorDePaneles.TipoPanel.HUD);
            //VerificarSiPasoNivel(pasoNivel);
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

    #region Tutorial


    public enum TipoSprite
    {
        Cliente,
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
    }

    [Serializable]
    private class SpriteData
    {
        public TipoSprite tipoSprite;
        public SpriteRenderer spriteRenderer;
    }
    public enum TipoGameObject
    {
        Bloqueador,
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
    }
    [Header("CONFIGURACIÓN")]
    [SerializeField] private List<SpriteData> sprites;
    [SerializeField] private List<GameObjectData> gameObjects;
    [SerializeField] private List<ButtonData> buttons;
    [SerializeField] private List<CanvasData> canvases;
    [SerializeField] private TextMeshProUGUI TMP;
    [SerializeField] private GameObject bloqueador;

    public enum AccionEsperada
    {
        Cliente_ListoParaOrdenar,
        PulsarCliente,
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
        SpriteRenderer spriteSeleccionado = null;

        foreach (SpriteData spriteData in sprites)
        {
            if (spriteData.tipoSprite == tipoSeleccionado)
            {
                spriteSeleccionado = spriteData.spriteRenderer;
                spriteSeleccionado.sortingOrder = 100;
                break;
            }
        }
    }
    public void DesactivarSprite(TipoSprite tipoSeleccionado)
    {
        SpriteRenderer spriteSeleccionado = null;

        foreach (SpriteData spriteData in sprites)
        {
            if (spriteData.tipoSprite == tipoSeleccionado)
            {
                spriteSeleccionado = spriteData.spriteRenderer;
                spriteSeleccionado.sortingOrder = 3;
                break;
            }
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
        EstablecerAccionesEsperadas(AccionEsperada.Cliente_ListoParaOrdenar);

        yield return new WaitUntil(() => continuar);
        continuar = false;


        TMP.text = $"Pulse sobre el cliente para atender el pedido";
        ActivarGameObject(TipoGameObject.Bloqueador);
        ActivarSprite(TipoSprite.Cliente);
        EstablecerAccionesEsperadas(AccionEsperada.PulsarCliente);

        yield return new WaitUntil(() => continuar);
        continuar = false;

        TMP.text = $"Vaya a la estación de corte";
        ActivarBoton(TipoBoton.BotonIrCorte);
        EstablecerAccionesEsperadas(AccionEsperada.PulsarBotonIrCorte);

        yield return new WaitUntil(() => continuar);
        continuar = false;

        TMP.text = $"El ticket muestra los ingredientes y su tipo preparación";
        //ActivarSprite(TipoSprite.Ticket);
        ActivarGameObject(TipoGameObject.Bloqueador);
        yield return new WaitForSeconds(1.5f);
        TMP.text = $"El ticket muestra los ingredientes y su tipo preparación\n(PRESIONE EN CUALQUIER LUGAR PARA CONTINUAR)";
        EstablecerAccionesEsperadas(AccionEsperada.PulsarBloqueador);

        yield return new WaitUntil(() => continuar);
        continuar = false;

        TMP.text = $"Mantenga pulsado sobre los recipientes para extraer su contenido";
        ActivarSprite(TipoSprite.RecipienteCarne);
        ActivarSprite(TipoSprite.RecipientePollo);
        ActivarSprite(TipoSprite.RecipienteHigado);
        EstablecerAccionesEsperadas(AccionEsperada.PulsarRecipienteCarne, AccionEsperada.PulsarRecipientePollo, AccionEsperada.PulsarRecipienteHigado);


        yield return new WaitUntil(() => continuar);
        continuar = false;

        TMP.text = $"Coloque el ingrediente extraído sobre la tabla de picar";
        ActivarSprite(TipoSprite.TablaDePicar);
        EstablecerAccionesEsperadas(AccionEsperada.SoltarIngredienteSobreTabla);

        yield return new WaitUntil(() => continuar);
        continuar = false;


        TMP.text = $"Arrastre el cuchillo sobre el ingrediente para cortarlo";
        ActivarSprite(TipoSprite.Cuchillo);
        EstablecerAccionesEsperadas(AccionEsperada.SoltarCuchilloSobreIngrediente);

        yield return new WaitUntil(() => continuar);
        continuar = false;

        TMP.text = $"Si usted se ha equivocado al cortar, siempre puede arrastrar el ingrediente al tacho";
        ActivarSprite(TipoSprite.TachoCorte);
        yield return new WaitForSeconds(2f);
        TMP.text = $"Si usted se ha equivocado al cortar, siempre puede arrastrar el ingrediente al tacho\n(PRESIONE PARA CONTINUAR)";
        EstablecerAccionesEsperadas(AccionEsperada.PulsarBloqueador);

        yield return new WaitUntil(() => continuar);
        continuar = false;


        TMP.text = $"La rejilla almacena y transporta los ingredientes cortados";
        ActivarSprite(TipoSprite.Rejilla);
        yield return new WaitForSeconds(1.5f);
        TMP.text = $"La rejilla almacena y transporta los ingredientes cortados\n(PRESIONE PARA CONTINUAR)";
        EstablecerAccionesEsperadas(AccionEsperada.PulsarBloqueador);

        yield return new WaitUntil(() => continuar);
        continuar = false;

        TMP.text = $"Termine de cortar los ingredientes requeridos y póngalos sobre la rejilla";
        yield return new WaitForSeconds(1.5f);
        TMP.text = $"Termine de cortar los ingredientes requeridos y póngalos sobre la rejilla\n(PRESIONE PARA CONTINUAR)";
        EstablecerAccionesEsperadas(AccionEsperada.PulsarBloqueador);

        yield return new WaitUntil(() => continuar);
        continuar = false;

        TMP.text = $"";
        DesactivarGameObject(TipoGameObject.Bloqueador);
        DesactivarSprite(TipoSprite.TablaDePicar);
        DesactivarSprite(TipoSprite.Rejilla);
        DesactivarSprite(TipoSprite.Cuchillo);
        DesactivarSprite(TipoSprite.RecipienteCarne);
        DesactivarSprite(TipoSprite.RecipienteHigado);
        DesactivarSprite(TipoSprite.RecipientePollo);
        EstablecerAccionesEsperadas(AccionEsperada.LlenarRejilla);

        yield return new WaitUntil(() => continuar);
        continuar = false;

        TMP.text = $"Vaya a la estación de cocción";
        ActivarGameObject(TipoGameObject.Bloqueador);
        ActivarBoton(TipoBoton.BotonIrCoccion);
        EstablecerAccionesEsperadas(AccionEsperada.PulsarBotonIrCoccion);

        yield return new WaitUntil(() => continuar);
        continuar = false;


        TMP.text = $"Cocine los ingredientes colocándolos en la sarten o en la olla ";
        ActivarSprite(TipoSprite.Olla);
        ActivarSprite(TipoSprite.Sarten);
        EstablecerAccionesEsperadas(AccionEsperada.ColocarIngredienteEnCocinador);

        yield return new WaitUntil(() => continuar);
        continuar = false;

        TMP.text = $"Presione para empezar la cocción";
        EstablecerAccionesEsperadas(AccionEsperada.PulsarCocinador);

        yield return new WaitUntil(() => continuar);
        continuar = false;

        TMP.text = $"La barra indica el progreso de cocción";
        DesactivarSprite(TipoSprite.Olla);
        DesactivarSprite(TipoSprite.Sarten);
        ActivarCanvas(TipoCanvas.BarraDeCoccion);
        EstablecerAccionesEsperadas(AccionEsperada.QuemarIngrediente);

        yield return new WaitUntil(() => continuar);
        continuar = false;

        TMP.text = $"Los ingredientes se queman pasados cierto tiempo sino los presiona para recogerlos";
        yield return new WaitForSeconds(1.5f);
        TMP.text = $"Los ingredientes se queman pasados cierto tiempo sino los presiona para recogerlos\n(PRESIONE PARA CONTINUAR)";
        EstablecerAccionesEsperadas(AccionEsperada.PulsarBloqueador);

        yield return new WaitUntil(() => continuar);
        continuar = false;

        TMP.text = $"Arrastre la olla o la sartén quemados hacia el tacho para vaciarlos";
        ActivarSprite(TipoSprite.TachoCoccion);
        ActivarSprite(TipoSprite.Olla);
        ActivarSprite(TipoSprite.Sarten);
        EstablecerAccionesEsperadas(AccionEsperada.VaciarCocinador);

        yield return new WaitUntil(() => continuar);
        continuar = false;

        TMP.text = $"Cuando recoga los ingredientes cocinados, estos esperaran en el mezclador";
        ActivarSprite(TipoSprite.Mezclador);
        yield return new WaitForSeconds(1.5f);
        TMP.text = $"Cuando recoga los ingredientes cocinados, estos esperaran en el mezclador\n(PRESIONE PARA CONTINUAR)";
        EstablecerAccionesEsperadas(AccionEsperada.PulsarBloqueador);

        yield return new WaitUntil(() => continuar);
        continuar = false;

        TMP.text = $"Podrá pulsar sobre el mezclador para validar el platillo preparado,pero si el platillo no es el correcto se eliminará";
        yield return new WaitForSeconds(1.5f);
        TMP.text = $"Podrá pulsar sobre el mezclador para validar el platillo preparado,pero si el platillo no es el correcto se eliminará\n(PRESIONE PARA CONTINUAR)";
        EstablecerAccionesEsperadas(AccionEsperada.PulsarBloqueador);

        yield return new WaitUntil(() => continuar);
        continuar = false;

        TMP.text = $"Termine de cocinar los ingredientes requeridos y póngalos sobre el mezclador";        
        yield return new WaitForSeconds(1.5f);
        TMP.text = $"Termine de cocinar los ingredientes requeridos y póngalos sobre el mezclador\n(PRESIONE PARA CONTINUAR)";
        EstablecerAccionesEsperadas(AccionEsperada.PulsarBloqueador);

        yield return new WaitUntil(() => continuar);
        continuar = false;

        TMP.text = $"";
        DesactivarSprite(TipoSprite.TachoCoccion);
        DesactivarSprite(TipoSprite.Mezclador);
        DesactivarGameObject(TipoGameObject.Bloqueador);
        EstablecerAccionesEsperadas(AccionEsperada.VaciarCocinador);

        yield return new WaitUntil(() => continuar);
        continuar = false;

        TMP.text = $"Termine de cocinar los ingredientes requeridos\n(PRESIONE PARA CONTINUAR)";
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
}
