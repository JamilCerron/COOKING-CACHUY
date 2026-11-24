using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    #region Singleton y constantes

    public static TutorialManager Instancia;

    private const string ClaveTutorialCompletado = "TutorialCompletado";

    private const int OrdenCanvasResaltado = 100;
    private const int OrdenCanvasNormal = 5;
    private const int MultiplicadorOrdenSprite = 10;

    private const float PausaAntesDeContinuar = 1.5f;
    private const string SufijoContinuar = "\n(PRESIONE PARA CONTINUAR)";
    private const string SufijoContinuarEnCualquierLugar = "\n(PRESIONE PARA CONTINUAR)";

    #endregion

    #region Enums

    // IMPORTANTE: no cambiar el orden de los valores (se serializan por índice en el Inspector).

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
        Ticket1,
        Tiket2,
        Papa,
        PlatilloHigadoPrefab, //SE AGREGA DESDE GESTOR DE PLATILLOS
    }

    public enum TipoGameObject
    {
        Bloqueador,
        TMP_Temporizador,
        TMP_RecaudacionDiaria,
        TMP_RecaudacionAcumulado,
    }

    public enum TipoCanvas
    {
        BarraDeCoccion,
        TextoTicket1,
        TextoTiket2,
    }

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

    #endregion

    #region Clases de datos (registros del Inspector)

    [Serializable]
    private class SpriteData
    {
        public TipoSprite tipoSprite;
        public SpriteRenderer spriteRenderer;

        [NonSerialized] public int sortingOrderOriginal;
    }

    [Serializable]
    private class GameObjectData
    {
        public TipoGameObject tipoGameObject;
        public GameObject objeto;
    }

    [Serializable]
    public class CanvasData
    {
        public TipoCanvas tipoCanvas;
        public Canvas canvas;
    }

    #endregion

    #region Campos del Inspector

    [Header("REFERENCIAS")]
    [SerializeField] private PortaComandas portaComandas;
    [SerializeField] private ClienteSpwan clienteSpwan;
    [SerializeField] private TextMeshProUGUI TMP;

    [Header("REGISTROS")]
    [SerializeField] private List<SpriteData> sprites;
    [SerializeField] private List<GameObjectData> gameObjects;
    [SerializeField] private List<CanvasData> canvases;

    [Header("TICKET DEL TUTORIAL")]
    [SerializeField] private Ticket prefabTicket;
    [SerializeField] private int idPlatilloTutorial;
    [SerializeField] private int idEntradaTutorial;
    [SerializeField] private int mesaAsignadaTutorial;

    #endregion

    #region Estado

    [Header("SOLO LECTURA")]
    public bool enTutorial = true;
    public bool continuar = false;

    private Coroutine corrutinaTutorial;
    private readonly List<AccionEsperada> accionesEsperadas = new();

    /// <summary>Indica si el jugador ya completó el tutorial en una sesión anterior.</summary>
    public bool YaCompletado => PlayerPrefs.GetInt(ClaveTutorialCompletado, 0) == 1;

    #endregion

    #region Ciclo de vida de Unity

    private void Awake()
    {
        if (Instancia != null)
        {
            Destroy(this);
            return;
        }

        Instancia = this;

        foreach (SpriteData spriteData in sprites)
        {
            if (spriteData.spriteRenderer != null)
                spriteData.sortingOrderOriginal = spriteData.spriteRenderer.sortingOrder;
        }
    }
    private void Start()
    {
        if (GameManager.Instancia != null)
            GameManager.Instancia.OnLimpiarPartida += DetenerYLimpiar;
    }

    private void OnDestroy()
    {
        if (GameManager.Instancia != null)
            GameManager.Instancia.OnLimpiarPartida -= DetenerYLimpiar;
    }

    #endregion

    #region API pública: inicio y control del tutorial

    /// <summary>Lo llama el GameManager al entrar al estado Tutorial. Solo arranca una vez.</summary>
    public void Iniciar()
    {
        if (corrutinaTutorial != null)
            return;

        corrutinaTutorial = StartCoroutine(IniciarTutorial());
        clienteSpwan.StartCoroutine(clienteSpwan.CambiarLimite());
    }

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

    public void InsertarTiketTuto()
    {
        if (!enTutorial) return;

        Ticket nuevoTicket = Instantiate(prefabTicket);

        int? idEntrada = idEntradaTutorial == 0 ? null : idEntradaTutorial;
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
    private void DetenerYLimpiar()
    {
        if (corrutinaTutorial != null)
        {
            StopCoroutine(corrutinaTutorial);
            corrutinaTutorial = null;
        }

        continuar = false;
        accionesEsperadas.Clear();

        if (TMP != null)
            TMP.text = "";

        foreach (SpriteData data in sprites)
        {
            if (data.spriteRenderer != null)
                data.spriteRenderer.sortingOrder = data.sortingOrderOriginal;
        }

        foreach (CanvasData data in canvases)
        {
            if (data.canvas != null)
                data.canvas.sortingOrder = OrdenCanvasNormal;
        }

        if (portaComandas != null)
            portaComandas.VaciarPortacomandas();

        DesactivarGameObject(TipoGameObject.Bloqueador);
        ActivarGameObject(TipoGameObject.TMP_RecaudacionAcumulado);
        ActivarGameObject(TipoGameObject.TMP_RecaudacionDiaria);
        ActivarGameObject(TipoGameObject.TMP_Temporizador);
    }
    #endregion

    #region Registros: sprites, canvas y game objects

    // ---------- Sprites ----------

    public void ActivarSprite(TipoSprite tipoSeleccionado)
    {
        SpriteData data = BuscarSprite(tipoSeleccionado);

        if (data == null)
        {
            Debug.LogWarning($"[ActivarSprite] No existe el registro de {tipoSeleccionado}.");
            return;
        }

        if (data.spriteRenderer == null)
        {
            Debug.LogError($"[ActivarSprite] La referencia de {tipoSeleccionado} está destruida.");
            return;
        }

        data.spriteRenderer.sortingOrder = data.sortingOrderOriginal * MultiplicadorOrdenSprite;
    }

    public void DesactivarSprite(TipoSprite tipoSeleccionado)
    {
        SpriteData data = BuscarSprite(tipoSeleccionado);

        if (data == null || data.spriteRenderer == null)
            return;

        data.spriteRenderer.sortingOrder = data.sortingOrderOriginal;
    }

    public void AsignarSprite(TipoSprite tipoSeleccionado, SpriteRenderer spriteRenderer)
    {
        int ordenOriginal = spriteRenderer != null ? spriteRenderer.sortingOrder : 0;
        SpriteData data = BuscarSprite(tipoSeleccionado);

        if (data == null)
        {
            sprites.Add(new SpriteData
            {
                tipoSprite = tipoSeleccionado,
                spriteRenderer = spriteRenderer,
                sortingOrderOriginal = ordenOriginal
            });
            return;
        }

        if (data.spriteRenderer != spriteRenderer)
        {
            data.spriteRenderer = spriteRenderer;
            data.sortingOrderOriginal = ordenOriginal;
        }
    }

    private SpriteData BuscarSprite(TipoSprite tipo)
    {
        return sprites.Find(s => s.tipoSprite == tipo);
    }

    // ---------- Canvas ----------

    public void ActivarCanvas(TipoCanvas tipoSeleccionado)
    {
        CanvasData data = canvases.Find(c => c.tipoCanvas == tipoSeleccionado);
        if (data != null)
            data.canvas.sortingOrder = OrdenCanvasResaltado;
    }

    public void DesactivarCanvas(TipoCanvas tipoSeleccionado)
    {
        CanvasData data = canvases.Find(c => c.tipoCanvas == tipoSeleccionado);
        if (data != null)
            data.canvas.sortingOrder = OrdenCanvasNormal;
    }

    public void AsignarCanvas(TipoCanvas tipoSeleccionado, Canvas canvas)
    {
        CanvasData data = canvases.Find(c => c.tipoCanvas == tipoSeleccionado);

        if (data != null)
            data.canvas = canvas;
        else
            canvases.Add(new CanvasData { tipoCanvas = tipoSeleccionado, canvas = canvas });
    }

    // ---------- GameObjects ----------

    public void ActivarGameObject(TipoGameObject tipoSeleccionado)
    {
        CambiarActivoGameObject(tipoSeleccionado, true);
    }

    public void DesactivarGameObject(TipoGameObject tipoSeleccionado)
    {
        CambiarActivoGameObject(tipoSeleccionado, false);
    }

    private void CambiarActivoGameObject(TipoGameObject tipo, bool activo)
    {
        foreach (GameObjectData data in gameObjects)
        {
            if (data.tipoGameObject == tipo)
                data.objeto.SetActive(activo);
        }
    }

    // ---------- Botones (el registro vive en el GameManager) ----------

    private void ActivarBoton(GameManager.TipoBoton tipo)
    {
        GameManager.Instancia.ActivarBoton(tipo);
    }

    #endregion

    #region Helpers de la corrutina

    /// <summary>Espera a que el jugador cumpla la acción esperada y reinicia la bandera.</summary>
    private IEnumerator EsperarAccion()
    {
        yield return new WaitUntil(() => continuar);
        continuar = false;
    }

    /// <summary>
    /// Muestra un mensaje, espera una pausa corta, agrega el aviso "presione para continuar"
    /// y espera un clic sobre el bloqueador.
    /// </summary>
    private IEnumerator MostrarYEsperarClick(string mensaje, string sufijo = SufijoContinuar)
    {
        TMP.text = mensaje;
        yield return new WaitForSeconds(PausaAntesDeContinuar);

        TMP.text = mensaje + sufijo;
        EstablecerAccionesEsperadas(AccionEsperada.PulsarBloqueador);
        yield return EsperarAccion();
    }

    #endregion

    #region Secuencia del tutorial

    public IEnumerator IniciarTutorial()
    {
        yield return TutorialAtencionCliente();
        yield return TutorialEstacionCorte();
        yield return TutorialEstacionCoccion();
        yield return TutorialEstacionEmplatado();
        yield return TutorialEntrega();
        yield return TutorialFinal();
    }

    private IEnumerator TutorialAtencionCliente()
    {
        DesactivarGameObject(TipoGameObject.TMP_RecaudacionAcumulado);
        DesactivarGameObject(TipoGameObject.TMP_RecaudacionDiaria);
        DesactivarGameObject(TipoGameObject.TMP_Temporizador);
        EstablecerAccionesEsperadas(AccionEsperada.Cliente_ListoParaOrdenar);
        yield return EsperarAccion();

        TMP.text = "Pulse sobre la mesa para atender el pedido.";
        ActivarGameObject(TipoGameObject.Bloqueador);
        ActivarSprite(TipoSprite.Mesa1);
        EstablecerAccionesEsperadas(AccionEsperada.RegistrarPedido);
        yield return EsperarAccion();
    }

    private IEnumerator TutorialEstacionCorte()
    {
        TMP.text = "Vaya a la Estación de Corte.";
        ActivarBoton(GameManager.TipoBoton.BotonIrCorte);
        EstablecerAccionesEsperadas(AccionEsperada.PulsarBotonIrCorte);
        yield return EsperarAccion();

        ActivarSprite(TipoSprite.Ticket1);
        ActivarCanvas(TipoCanvas.TextoTicket1);
        ActivarGameObject(TipoGameObject.Bloqueador);
        yield return MostrarYEsperarClick(
            "El Ticket muestra los ingredientes y su tipo de preparación.",
            SufijoContinuarEnCualquierLugar);

        TMP.text = "Mantenga pulsado sobre los recipientes para extraer su contenido.";
        ActivarSprite(TipoSprite.Carne);
        ActivarSprite(TipoSprite.Pollo);
        ActivarSprite(TipoSprite.Higado);
        ActivarSprite(TipoSprite.RecipienteCarne);
        ActivarSprite(TipoSprite.RecipientePollo);
        ActivarSprite(TipoSprite.RecipienteHigado);
        EstablecerAccionesEsperadas(
            AccionEsperada.PulsarRecipienteCarne,
            AccionEsperada.PulsarRecipientePollo,
            AccionEsperada.PulsarRecipienteHigado);
        yield return EsperarAccion();

        TMP.text = "Coloque el ingrediente extraído sobre la Tabla de Picar.";
        ActivarSprite(TipoSprite.TablaDePicar);
        EstablecerAccionesEsperadas(AccionEsperada.SoltarIngredienteSobreTabla);
        yield return EsperarAccion();

        TMP.text = "Arrastre el cuchillo sobre el ingrediente para cortarlo.";
        ActivarSprite(TipoSprite.Cuchillo);
        EstablecerAccionesEsperadas(AccionEsperada.SoltarCuchilloSobreIngrediente);
        yield return EsperarAccion();

        ActivarSprite(TipoSprite.TachoCorte);
        yield return MostrarYEsperarClick(
            "Si usted se ha equivocado al cortar, siempre puede arrastrar el ingrediente al Tacho.");

        ActivarSprite(TipoSprite.Rejilla);
        yield return MostrarYEsperarClick(
            "La Rejilla almacena y transporta los ingredientes cortados.");

        yield return MostrarYEsperarClick(
            "Termine de cortar los ingredientes requeridos y póngalos sobre la Rejilla.");

        // Se limpia la estación de corte y se espera a que la rejilla esté llena.
        TMP.text = "";
        DesactivarGameObject(TipoGameObject.Bloqueador);
        DesactivarSprite(TipoSprite.TachoCorte);
        DesactivarSprite(TipoSprite.Ticket1);
        DesactivarCanvas(TipoCanvas.TextoTicket1);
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
        yield return EsperarAccion();
    }

    private IEnumerator TutorialEstacionCoccion()
    {
        TMP.text = "Vaya a la Estación de Cocción.";
        DesactivarSprite(TipoSprite.Higado);
        DesactivarSprite(TipoSprite.Papa);
        ActivarGameObject(TipoGameObject.Bloqueador);
        ActivarBoton(GameManager.TipoBoton.BotonIrCoccion);
        EstablecerAccionesEsperadas(AccionEsperada.PulsarBotonIrCoccion);
        yield return EsperarAccion();

        TMP.text = "Cocine los ingredientes colocándolos en la Olla o en la Sartén.";
        ActivarSprite(TipoSprite.Rejilla);
        ActivarSprite(TipoSprite.Carne);
        ActivarSprite(TipoSprite.Pollo);
        ActivarSprite(TipoSprite.Higado);
        ActivarSprite(TipoSprite.Papa);
        ActivarSprite(TipoSprite.Olla);
        ActivarSprite(TipoSprite.Sarten);
        EstablecerAccionesEsperadas(AccionEsperada.ColocarIngredienteEnCocinador);
        yield return EsperarAccion();

        TMP.text = "Presione sobre ellos para empezar la cocción.";
        DesactivarSprite(TipoSprite.Rejilla);
        DesactivarSprite(TipoSprite.Papa);
        DesactivarSprite(TipoSprite.Higado);
        EstablecerAccionesEsperadas(AccionEsperada.PulsarCocinador);
        yield return EsperarAccion();

        TMP.text = "La Barra indica el progreso de cocción.";
        DesactivarSprite(TipoSprite.Olla);
        DesactivarSprite(TipoSprite.Sarten);
        ActivarCanvas(TipoCanvas.BarraDeCoccion);
        EstablecerAccionesEsperadas(AccionEsperada.QuemarIngrediente);
        yield return EsperarAccion();

        yield return MostrarYEsperarClick(
            "Los ingredientes se queman pasado cierto tiempo si no los presiona para recogerlos.");

        TMP.text = "Siempre podrá arrastrar la Olla o la Sartén hacia el Tacho para vaciarla.\n" +
                   "Inténtelo ahora con la que contiene el ingrediente quemado.";
        ActivarSprite(TipoSprite.TachoCoccion);
        ActivarSprite(TipoSprite.Olla);
        ActivarSprite(TipoSprite.Sarten);
        EstablecerAccionesEsperadas(AccionEsperada.VaciarCocinador);
        yield return EsperarAccion();

        DesactivarSprite(TipoSprite.TachoCoccion);
        DesactivarSprite(TipoSprite.Olla);
        DesactivarSprite(TipoSprite.Sarten);
        ActivarSprite(TipoSprite.Mezclador);
        yield return MostrarYEsperarClick(
            "Recoger los ingredientes cocinados los moverá al Mezclador.");

        yield return MostrarYEsperarClick(
            "Pulsar sobre el Mezclador validará el platillo preparado, pero si el platillo no es el correcto se eliminará.");

        DesactivarCanvas(TipoCanvas.BarraDeCoccion);
        yield return MostrarYEsperarClick(
            "Termine de cocinar los ingredientes requeridos y póngalos sobre el Mezclador.");

        TMP.text = "";
        DesactivarSprite(TipoSprite.Mezclador);
        DesactivarGameObject(TipoGameObject.Bloqueador);
        EstablecerAccionesEsperadas(AccionEsperada.AprobarMezcla);
        yield return EsperarAccion();
    }

    private IEnumerator TutorialEstacionEmplatado()
    {
        TMP.text = "Vaya a la Estación de Emplatado.";
        ActivarBoton(GameManager.TipoBoton.BotonIrEmplatado);
        ActivarGameObject(TipoGameObject.Bloqueador);
        EstablecerAccionesEsperadas(AccionEsperada.PulsarBotonIrEmplatado);
        yield return EsperarAccion();

        ActivarSprite(TipoSprite.PlatilloHigadoPrefab);
        ActivarSprite(TipoSprite.Bandeja);
        ActivarSprite(TipoSprite.PlatoDeBandeja);
        yield return MostrarYEsperarClick("El platillo necesita ser aprobado.");

        TMP.text = "Arrastre cualquier Ticket de la cola hacia la derecha para convertirlo en el Ticket Activo.";
        DesactivarSprite(TipoSprite.BandejaTiket);
        DesactivarSprite(TipoSprite.PlatilloHigadoPrefab);
        DesactivarSprite(TipoSprite.Bandeja);
        DesactivarSprite(TipoSprite.PlatoDeBandeja);
        ActivarSprite(TipoSprite.Ticket1);
        ActivarCanvas(TipoCanvas.TextoTicket1);
        InsertarTiketTuto();
        ActivarSprite(TipoSprite.Tiket2);
        ActivarCanvas(TipoCanvas.TextoTiket2);
        EstablecerAccionesEsperadas(AccionEsperada.CambiarEntreTikets);
        yield return EsperarAccion();

        TMP.text = "Arrastre el Ticket Activo correspondiente hacia la bandeja para validarlo.";
        ActivarSprite(TipoSprite.BandejaTiket);
        EstablecerAccionesEsperadas(AccionEsperada.ColocarTiketActivo);
        yield return EsperarAccion();

        TMP.text = "El platillo ha sido recogido, ahora vaya al comedor.";
        EstablecerAccionesEsperadas(AccionEsperada.PulsarBotonIrComedor);
        yield return EsperarAccion();
    }

    private IEnumerator TutorialEntrega()
    {
        DesactivarSprite(TipoSprite.BandejaTiket);
        DesactivarSprite(TipoSprite.Bandeja);
        TMP.text = "Pulse sobre la mesa correspondiente para entregar el platillo.";
        EstablecerAccionesEsperadas(AccionEsperada.EntregarPlatillo);
        yield return EsperarAccion();

        yield return MostrarYEsperarClick("¡Platillo entregado con éxito!");
    }

    private IEnumerator TutorialFinal()
    {
        yield return MostrarYEsperarClick(
            "Tutorial completado.\nAlcance la cuota diaria, antes que se termine el tiempo.");

        PlayerPrefs.SetInt(ClaveTutorialCompletado, 1);
        PlayerPrefs.Save();

        enTutorial = false;

        TMP.text = "";
        DesactivarSprite(TipoSprite.Cliente1);
        DesactivarSprite(TipoSprite.Mesa1);
        portaComandas.VaciarPortacomandas();   
        ActivarGameObject(TipoGameObject.TMP_RecaudacionAcumulado);
        ActivarGameObject(TipoGameObject.TMP_RecaudacionDiaria);
        ActivarGameObject(TipoGameObject.TMP_Temporizador);
        DesactivarGameObject(TipoGameObject.Bloqueador);
        GameManager.Instancia.CambiarEstadoJuego(GameManager.EstadoJuego.EnJuego);
    }

    #endregion

    #region Herramientas de editor

#if UNITY_EDITOR
    [ContextMenu("Reiniciar progreso del tutorial")]
    private void ReiniciarProgresoTutorial()
    {
        PlayerPrefs.DeleteKey(ClaveTutorialCompletado);
        PlayerPrefs.Save();

        Debug.Log("Progreso del tutorial reiniciado.");
    }

    [ContextMenu("Completar tutorial")]
    private void CompletarTutorial()
    {
        PlayerPrefs.SetInt(ClaveTutorialCompletado, 1);
        PlayerPrefs.Save();

        Debug.Log("Tutorial marcado como completado.");
    }
#endif

    #endregion
}