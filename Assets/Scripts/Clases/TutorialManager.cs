using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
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
    private const string SufijoContinuar = "";
    private const string SufijoContinuarEnCualquierLugar = "";

    #endregion

    #region Enums

    public enum TipoSprite
    {
        Mesa1,
        Cliente1,
        Bloqueador,
        RecipienteCarne,
        RecipientePollo,
        RecipienteHigado,
        TablaDePicar,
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
        PlatilloHigadoPrefab,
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
        CocidoEnRejilla,
        PlatoIngrediente,
        TocarTimbre,
        CremaEnBandeja,
        EnviarVentanilla,
        IngredienteEnRejilla,
    }

    public enum Zona
    {
        Mesa,
        Ingrediente,
        CocinaPulsar,
        CocinaVaciar,
        CocinaRecoger,
        Plato,
        Timbre,
        Entrada,
        Crema,
        Ventanilla,
        Entrega,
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
    private readonly HashSet<AccionEsperada> accionesPendientes = new();
    private readonly HashSet<Zona> zonasPermitidas = new();
    private Transform ultimoCocinador;
    private Entrada entradaTutorial;

    public static bool Permite(Zona zona)
    {
        TutorialManager tutorial = Instancia;
        if (tutorial == null || !tutorial.enTutorial || tutorial.corrutinaTutorial == null)
            return true;
        return tutorial.zonasPermitidas.Contains(zona);
    }

    private void Permitir(params Zona[] zonas)
    {
        zonasPermitidas.Clear();
        foreach (Zona zona in zonas)
            zonasPermitidas.Add(zona);
    }

    public void RegistrarCocinador(Transform cocinador)
    {
        ultimoCocinador = cocinador;
    }

    public Entrada EntradaTutorial()
    {
        if (entradaTutorial != null)
            return entradaTutorial;

        int id = idEntradaTutorial != 0 ? idEntradaTutorial : 1;
        foreach (Entrada e in FindObjectsByType<Entrada>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (e.idEntrada != id)
                continue;
            GameObject datos = new GameObject("EntradaTutorial");
            datos.SetActive(false);
            datos.transform.SetParent(transform, false);
            entradaTutorial = datos.AddComponent<Entrada>();
            entradaTutorial.idEntrada = e.idEntrada;
            entradaTutorial.entradaActual = e.entradaActual;
            return entradaTutorial;
        }
        return null;
    }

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

    public void Iniciar()
    {
        if (corrutinaTutorial != null)
            return;

        ActivarCanvasTutorial();
        DesactivarGameObject(TipoGameObject.Bloqueador);
        DesactivarBotones();
        Permitir();
        corrutinaTutorial = StartCoroutine(IniciarTutorial());
        clienteSpwan.StartCoroutine(clienteSpwan.CambiarLimite());
    }

    public void EstablecerAccionesEsperadas(params AccionEsperada[] acciones)
    {
        accionesEsperadas.Clear();
        accionesEsperadas.AddRange(acciones);

        foreach (AccionEsperada accion in acciones)
        {
            if (accionesPendientes.Contains(accion))
            {
                continuar = true;
                break;
            }
        }

        accionesPendientes.Clear();
        if (continuar)
            accionesEsperadas.Clear();
    }

    public void VerificarContinuar(AccionEsperada accion)
    {
        if (!enTutorial || continuar)
            return;

        if (!accionesEsperadas.Contains(accion))
        {
            accionesPendientes.Add(accion);
            return;
        }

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
        accionesPendientes.Clear();
        zonasPermitidas.Clear();
        ultimoCocinador = null;
        OcultarCursor();
        siguientePedido = false;
        if (botonSiguiente != null)
            botonSiguiente.gameObject.SetActive(false);
        if (TMP != null)
            TMP.enabled = true;
        if (GameManager.Instancia != null)
            GameManager.Instancia.ActivarTodosLosBotones();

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

    private void ActivarBoton(GameManager.TipoBoton tipo)
    {
        GameManager.Instancia.ActivarBoton(tipo);
    }

    private void DesactivarBotones()
    {
        GameManager.Instancia.DesactivarTodosLosBotones();
    }

    #endregion

    #region Helpers de la corrutina

    private IEnumerator EsperarAccion()
    {
        yield return new WaitUntil(() => continuar);
        continuar = false;
    }

    private IEnumerator MostrarYEsperarClick(string mensaje, Transform origen, Transform destino, string texto)
    {
        MostrarCursor(origen, destino, texto);
        yield return MostrarYEsperarClick(mensaje);
        OcultarCursor();
    }

    private IEnumerator MostrarYEsperarClick(string mensaje, string sufijo = SufijoContinuar)
    {
        accionesPendientes.Clear();
        TMP.text = mensaje;
        yield return new WaitForSeconds(PausaAntesDeContinuar);

        TMP.text = mensaje + sufijo;
        EstablecerAccionesEsperadas(AccionEsperada.PulsarBloqueador);
        MostrarBotonSiguiente(true);
        yield return EsperarAccion();
        MostrarBotonSiguiente(false);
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
        Permitir();
        DesactivarGameObject(TipoGameObject.TMP_RecaudacionAcumulado);
        DesactivarGameObject(TipoGameObject.TMP_RecaudacionDiaria);
        DesactivarGameObject(TipoGameObject.TMP_Temporizador);
        TMP.text = "Espere a que llegue su primer cliente.";
        EstablecerAccionesEsperadas(AccionEsperada.Cliente_ListoParaOrdenar);
        yield return EsperarAccion();

        Permitir(Zona.Mesa);
        TMP.text = "Pulse la mesa para tomar el pedido.";
        yield return Esperar(ObjetivoSprite(TipoSprite.Mesa1), null, "Pulse", AccionEsperada.RegistrarPedido);

        Permitir();
        yield return MostrarYEsperarClick("El cliente pidió un plato principal, una entrada y una crema. Todo aparece en el Ticket.");
    }

    private IEnumerator TutorialEstacionCorte()
    {
        Permitir();
        TMP.text = "Vaya a la Estación de Corte.";
        ActivarBoton(GameManager.TipoBoton.BotonIrCorte);
        yield return Esperar(BotonEstacion(GameManager.TipoBoton.BotonIrCorte), null, "Pulse", AccionEsperada.PulsarBotonIrCorte);
        DesactivarBotones();

        Permitir(Zona.Ingrediente);
        yield return MostrarYEsperarClick("El Ticket dice qué ingredientes usar y si van a la olla o a la sartén.");

        TMP.text = "Mantenga pulsado un ingrediente del Ticket y arrástrelo sobre la Tabla de Picar.";
        yield return EsperarCondicion(ObjetivoSprite(TipoSprite.RecipienteHigado), TablaTransform(), "Arrastre", TablaConIngrediente);

        TMP.text = "Arrastre el cuchillo sobre el ingrediente para cortarlo.";
        yield return EsperarCondicion(ObjetivoSprite(TipoSprite.Cuchillo), TablaTransform(), "Arrastre", TablaConIngredienteCortado);

        yield return MostrarYEsperarClick("Si se equivoca de ingrediente, arrástrelo al Tacho para botarlo.",
            TablaTransform(), ObjetivoSprite(TipoSprite.TachoCorte), "Arrastre");

        TMP.text = "Ponga un ingrediente cortado en la Rejilla.";
        yield return EsperarGuiado(GuiaCorte, AccionEsperada.IngredienteEnRejilla);

        yield return MostrarYEsperarClick("La Rejilla lleva los ingredientes cortados a la Estación de Cocción.");
    }

    private IEnumerator TutorialEstacionCoccion()
    {
        Permitir(Zona.Ingrediente);
        TMP.text = "Corte el resto de ingredientes del Ticket. Cuando termine, vaya a la Estación de Cocción.";
        ActivarBoton(GameManager.TipoBoton.BotonIrCoccion);
        yield return Esperar(BotonEstacion(GameManager.TipoBoton.BotonIrCoccion), null, "Cuando termine, pulse", AccionEsperada.PulsarBotonIrCoccion);
        DesactivarBotones();

        Permitir(Zona.Ingrediente);
        TMP.text = "Arrastre un ingrediente a la Olla o a la Sartén, según el Ticket.";
        yield return Esperar(ObjetivoSprite(TipoSprite.Rejilla), ObjetivoSprite(TipoSprite.Olla), "Arrastre",
            AccionEsperada.ColocarIngredienteEnCocinador);

        Permitir(Zona.CocinaPulsar);
        TMP.text = "Pulse la Olla o la Sartén para empezar a cocinar.";
        yield return Esperar(CocinadorActual(), null, "Pulse", AccionEsperada.PulsarCocinador);

        Permitir(Zona.Ingrediente, Zona.CocinaPulsar, Zona.CocinaRecoger, Zona.CocinaVaciar, Zona.Plato);
        ActivarBoton(GameManager.TipoBoton.BotonIrCorte);
        ActivarBoton(GameManager.TipoBoton.BotonIrCoccion);
        yield return MostrarYEsperarClick("La Barra muestra el progreso. Si no recoge la comida a tiempo, se quema. " +
            "Si se quema, arrastre la Olla o la Sartén al Tacho para botarla y vuelva a Corte por otro ingrediente.",
            CocinadorActual(), ObjetivoSprite(TipoSprite.TachoCoccion), "Para botar");

        TMP.text = "Cuando la Barra se llene, pulse la Olla o la Sartén para pasar la comida a la Rejilla de cocidos.";
        yield return Esperar(CocinadorActual(), null, "Pulse al estar listo", AccionEsperada.CocidoEnRejilla);
        DesactivarBotones();

        Permitir(Zona.Ingrediente, Zona.CocinaPulsar, Zona.CocinaRecoger, Zona.CocinaVaciar, Zona.Plato);
        ActivarBoton(GameManager.TipoBoton.BotonIrCorte);
        ActivarBoton(GameManager.TipoBoton.BotonIrCoccion);
        ActivarBoton(GameManager.TipoBoton.BotonIrEmplatado);
        TMP.text = "Cocine todo lo del Ticket. Si le falta algo, vuelva a Corte. Cuando termine, vaya a Emplatado.";
        yield return Esperar(BotonEstacion(GameManager.TipoBoton.BotonIrEmplatado), null, "Cuando termine, pulse",
            AccionEsperada.PulsarBotonIrEmplatado);
        DesactivarBotones();
    }

    private IEnumerator TutorialEstacionEmplatado()
    {
        Permitir(Zona.Plato);
        TMP.text = "Arrastre la comida de la Rejilla de cocidos al plato.";
        yield return Esperar(RejillaCocidosTransform(), PlatoTransform(), "Arrastre", AccionEsperada.PlatoIngrediente);

        Permitir(Zona.Plato, Zona.Timbre, Zona.Ingrediente, Zona.CocinaPulsar, Zona.CocinaRecoger, Zona.CocinaVaciar);
        ActivarBoton(GameManager.TipoBoton.BotonIrCorte);
        ActivarBoton(GameManager.TipoBoton.BotonIrCoccion);
        ActivarBoton(GameManager.TipoBoton.BotonIrEmplatado);
        TMP.text = "Ponga en el plato todo lo del Ticket y pulse la Campana para servirlo.";
        yield return EsperarCondicion(TimbreTransform(), null, "Pulse", PlatoListo);
        DesactivarBotones();

        Permitir(Zona.Entrada);
        TMP.text = "Ahora la entrada: arrástrela a la bandeja. Si se equivoca, púlsela para quitarla.";
        yield return EsperarCondicion(EntradaEnEstante(), BandejaFinalTransform(), "Arrastre", EntradaCorrectaServida);

        TipoCrema crema = GestorCremas.Instancia != null ? GestorCremas.Instancia.cremaTutorial : TipoCrema.Mayonesa;
        Permitir(Zona.Crema);
        TMP.text = "El cliente también pidió " + GestorCremas.NombreCrema(crema) + ". Arrástrela a la bandeja.";
        yield return EsperarCondicion(FuenteCremaTransform(crema), ZonaBandejaTransform(), "Arrastre",
            () => GestorCremas.Instancia == null || GestorCremas.Instancia.Tiene(crema));

        Permitir(Zona.Ventanilla);
        TMP.text = "Pulse la ventanilla para enviar el pedido al comedor.";
        yield return Esperar(VentanillaEmplatadoTransform(), null, "Pulse", AccionEsperada.EnviarVentanilla);

        Permitir();
        TMP.text = "Vaya al Comedor.";
        ActivarBoton(GameManager.TipoBoton.BotonIrComedor);
        yield return Esperar(BotonEstacion(GameManager.TipoBoton.BotonIrComedor), null, "Pulse", AccionEsperada.PulsarBotonIrComedor);
        DesactivarBotones();
    }

    private IEnumerator TutorialEntrega()
    {
        Permitir(Zona.Entrega);
        TMP.text = "Arrastre el pedido de la ventanilla a la mesa del cliente.";
        yield return Esperar(PedidoVentanillaTransform(), ObjetivoSprite(TipoSprite.Mesa1), "Arrastre", AccionEsperada.EntregarPlatillo);

        Permitir();
        yield return MostrarYEsperarClick("¡Pedido entregado! Mientras más completo esté el pedido, mejor será la propina.");
    }

    private IEnumerator TutorialFinal()
    {
        yield return MostrarYEsperarClick("Tutorial completado.\nAlcance la cuota diaria antes de que se termine el tiempo.");

        PlayerPrefs.SetInt(ClaveTutorialCompletado, 1);
        PlayerPrefs.Save();

        enTutorial = false;
        zonasPermitidas.Clear();

        TMP.text = "";
        portaComandas.VaciarPortacomandas();
        ActivarGameObject(TipoGameObject.TMP_RecaudacionAcumulado);
        ActivarGameObject(TipoGameObject.TMP_RecaudacionDiaria);
        ActivarGameObject(TipoGameObject.TMP_Temporizador);
        DesactivarGameObject(TipoGameObject.Bloqueador);
        OcultarCursor();
        GameManager.Instancia.ActivarTodosLosBotones();
        GameManager.Instancia.CambiarEstadoJuego(GameManager.EstadoJuego.EnJuego);
    }

    private IEnumerator Esperar(Transform origen, Transform destino, string texto, params AccionEsperada[] acciones)
    {
        EstablecerAccionesEsperadas(acciones);
        MostrarCursor(origen, destino, texto);
        yield return EsperarAccion();
        OcultarCursor();
    }

    private IEnumerator EsperarGuiado(Func<(Transform, Transform, string)> guia, params AccionEsperada[] acciones)
    {
        EstablecerAccionesEsperadas(acciones);
        (Transform origen, Transform destino, string texto) = guia();
        MostrarCursor(origen, destino, texto);
        guiaDinamica = guia;
        yield return EsperarAccion();
        OcultarCursor();
    }

    private (Transform, Transform, string) GuiaCorte()
    {
        TablaDePicar tabla = Tabla();
        if (tabla == null || tabla.Ingrediente == null)
            return (ObjetivoSprite(TipoSprite.RecipienteHigado), TablaTransform(), "Saque otro");
        if (tabla.Ingrediente.ObtenerEstado() != Ingrediente.Estado.Cortado)
            return (ObjetivoSprite(TipoSprite.Cuchillo), TablaTransform(), "Corte");
        return (TablaTransform(), ObjetivoSprite(TipoSprite.Rejilla), "Arrastre");
    }

    private IEnumerator EsperarCondicion(Transform origen, Transform destino, string texto, Func<bool> condicion)
    {
        accionesPendientes.Clear();
        MostrarCursor(origen, destino, texto);
        yield return new WaitUntil(condicion);
        OcultarCursor();
    }

    private bool PlatoListo()
    {
        GestorDePlatillos gestor = GestorDePlatillos.Instancia;
        return gestor != null && gestor.platilloEnEmplatado != null;
    }

    private bool EntradaCorrectaServida()
    {
        GestorDePlatillos gestor = GestorDePlatillos.Instancia;
        Entrada pedida = EntradaTutorial();
        if (gestor == null || gestor.entradaEnEmplatado == null)
            return false;
        return pedida == null || gestor.entradaEnEmplatado.idEntrada == pedida.idEntrada;
    }

    private Transform ObjetivoSprite(TipoSprite tipo)
    {
        SpriteData dato = sprites.Find(s => s.tipoSprite == tipo);
        return dato != null && dato.spriteRenderer != null ? dato.spriteRenderer.transform : null;
    }

    private Transform BotonEstacion(GameManager.TipoBoton tipo)
    {
        return GameManager.Instancia.ObtenerTransformBoton(tipo);
    }

    private TablaDePicar Tabla()
    {
        return FindFirstObjectByType<TablaDePicar>();
    }

    private Transform TablaTransform()
    {
        TablaDePicar tabla = Tabla();
        return tabla != null ? tabla.transform : ObjetivoSprite(TipoSprite.TablaDePicar);
    }

    private bool TablaConIngrediente()
    {
        TablaDePicar tabla = Tabla();
        return tabla != null && tabla.Ingrediente != null;
    }

    private bool TablaConIngredienteCortado()
    {
        TablaDePicar tabla = Tabla();
        return tabla != null && tabla.Ingrediente != null && tabla.Ingrediente.ObtenerEstado() == Ingrediente.Estado.Cortado;
    }

    private Transform CocinadorActual()
    {
        return ultimoCocinador != null ? ultimoCocinador : ObjetivoSprite(TipoSprite.Olla);
    }

    private Transform RejillaCocidosTransform()
    {
        return RejillaCocidos.Instancia != null ? RejillaCocidos.Instancia.transform : null;
    }

    private Transform PlatoTransform()
    {
        return PlatoArmado.Instancia != null ? PlatoArmado.Instancia.transform : null;
    }

    private Transform TimbreTransform()
    {
        TimbreServicio timbre = FindFirstObjectByType<TimbreServicio>(FindObjectsInactive.Include);
        return timbre != null ? timbre.transform : null;
    }

    private Transform ZonaBandejaTransform()
    {
        return GestorCremas.Instancia != null && GestorCremas.Instancia.zonaBandeja != null
            ? GestorCremas.Instancia.zonaBandeja.transform
            : BandejaFinalTransform();
    }

    private Transform BandejaFinalTransform()
    {
        GameObject go = GameObject.FindWithTag("BandejaFinal");
        return go != null ? go.transform : null;
    }

    private Transform EntradaEnEstante()
    {
        Entrada pedida = EntradaTutorial();
        if (pedida == null)
            return null;
        foreach (Entrada e in FindObjectsByType<Entrada>(FindObjectsSortMode.None))
        {
            if (e != pedida && e.idEntrada == pedida.idEntrada)
                return e.transform;
        }
        return null;
    }

    private Transform FuenteCremaTransform(TipoCrema crema)
    {
        foreach (FuenteCrema fuente in FindObjectsByType<FuenteCrema>(FindObjectsSortMode.None))
        {
            if (fuente.tipo == crema)
                return fuente.transform;
        }
        return null;
    }

    private Transform VentanillaEmplatadoTransform()
    {
        GameObject go = GameObject.Find("Ventanilla_Emplatado");
        return go != null ? go.transform : null;
    }

    private Transform PedidoVentanillaTransform()
    {
        PedidoEnVentanilla pedido = FindFirstObjectByType<PedidoEnVentanilla>();
        if (pedido != null)
            return pedido.transform;
        GameObject go = GameObject.Find("Ventanilla_Pase");
        return go != null ? go.transform : null;
    }

    private RectTransform cursor;
    private RectTransform cursorMano;
    private TextMeshProUGUI cursorTexto;
    private Transform cursorOrigen;
    private Transform cursorDestino;
    private float cursorTiempo;
    private float cursorOcultoHasta;
    private CanvasGroup cursorGrupo;
    private Func<(Transform, Transform, string)> guiaDinamica;
    private bool siguientePedido;

    private void CrearCursor()
    {
        GameObject canvasCursor = new GameObject("CanvasCursorTutorial", typeof(Canvas));
        canvasCursor.transform.SetParent(transform, false);
        Canvas canvas = canvasCursor.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.overrideSorting = true;
        canvas.sortingOrder = 1000;

        GameObject raiz = new GameObject("CursorTutorial", typeof(RectTransform));
        raiz.transform.SetParent(canvas.transform, false);
        cursor = (RectTransform)raiz.transform;
        cursor.sizeDelta = Vector2.zero;
        cursorGrupo = raiz.AddComponent<CanvasGroup>();
        cursorGrupo.blocksRaycasts = false;
        cursorGrupo.interactable = false;

        Sprite sprite = CrearSpriteMano(out Vector2 punta);
        GameObject mano = new GameObject("Mano", typeof(RectTransform), typeof(Image));
        mano.transform.SetParent(raiz.transform, false);
        cursorMano = (RectTransform)mano.transform;
        cursorMano.pivot = punta;
        cursorMano.sizeDelta = new Vector2(80f, 104f);
        Image imagen = mano.GetComponent<Image>();
        imagen.sprite = sprite;
        imagen.raycastTarget = false;

        GameObject fondo = new GameObject("Etiqueta", typeof(RectTransform), typeof(Image));
        fondo.transform.SetParent(raiz.transform, false);
        RectTransform frt = (RectTransform)fondo.transform;
        frt.anchoredPosition = new Vector2(0f, -130f);
        frt.sizeDelta = new Vector2(320f, 52f);
        Image imagenFondo = fondo.GetComponent<Image>();
        imagenFondo.color = new Color(0f, 0f, 0f, 0.65f);
        imagenFondo.raycastTarget = false;

        GameObject texto = new GameObject("Texto", typeof(RectTransform), typeof(TextMeshProUGUI));
        texto.transform.SetParent(fondo.transform, false);
        RectTransform trt = (RectTransform)texto.transform;
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.offsetMin = new Vector2(8f, 4f);
        trt.offsetMax = new Vector2(-8f, -4f);
        cursorTexto = texto.GetComponent<TextMeshProUGUI>();
        cursorTexto.enableAutoSizing = true;
        cursorTexto.fontSizeMin = 16;
        cursorTexto.fontSizeMax = 30;
        cursorTexto.alignment = TextAlignmentOptions.Center;
        cursorTexto.color = Color.white;
        cursorTexto.raycastTarget = false;

        raiz.SetActive(false);
    }

    private static Sprite CrearSpriteMano(out Vector2 punta)
    {
        const int ancho = 20;
        const int alto = 26;
        bool[,] relleno = new bool[ancho, alto];

        void Pintar(int x0, int y0, int x1, int y1)
        {
            for (int x = x0; x <= x1; x++)
                for (int y = y0; y <= y1; y++)
                    relleno[x, y] = true;
        }

        Pintar(7, 12, 10, 23);
        Pintar(4, 2, 15, 13);
        Pintar(11, 10, 16, 15);
        Pintar(1, 7, 4, 11);
        Pintar(5, 1, 14, 1);
        relleno[7, 23] = false;
        relleno[10, 23] = false;
        relleno[16, 15] = false;
        relleno[16, 10] = false;
        relleno[1, 11] = false;
        relleno[1, 7] = false;
        relleno[4, 2] = false;
        relleno[15, 2] = false;

        Color borde = new Color(0.12f, 0.08f, 0.06f, 1f);
        Color piel = Color.white;
        Color sombra = new Color(0.82f, 0.84f, 0.9f, 1f);
        Texture2D tex = new Texture2D(ancho, alto, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;

        for (int x = 0; x < ancho; x++)
        {
            for (int y = 0; y < alto; y++)
            {
                Color color = Color.clear;
                if (relleno[x, y])
                {
                    color = x >= 13 || y <= 3 ? sombra : piel;
                }
                else
                {
                    bool vecino =
                        (x > 0 && relleno[x - 1, y]) || (x < ancho - 1 && relleno[x + 1, y]) ||
                        (y > 0 && relleno[x, y - 1]) || (y < alto - 1 && relleno[x, y + 1]);
                    if (vecino)
                        color = borde;
                }
                tex.SetPixel(x, y, color);
            }
        }

        for (int y = 11; y <= 14; y++)
            tex.SetPixel(11, y, borde);
        for (int y = 12; y <= 15; y++)
            tex.SetPixel(13, y, borde);
        for (int y = 8; y <= 10; y++)
            tex.SetPixel(5, y, borde);

        tex.Apply();
        punta = new Vector2(8.5f / ancho, 24.5f / alto);
        return Sprite.Create(tex, new Rect(0, 0, ancho, alto), punta, 100f);
    }

    private void MostrarCursor(Transform origen, Transform destino, string texto)
    {
        if (cursor == null)
            CrearCursor();

        cursorOrigen = origen;
        cursorDestino = destino;
        cursorTexto.text = texto;
        cursorTexto.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(texto));
        cursorTiempo = 0f;
        cursorOcultoHasta = 0f;
        cursorGrupo.alpha = 1f;
        cursor.gameObject.SetActive(origen != null);
    }

    private void OcultarCursor()
    {
        guiaDinamica = null;
        if (cursor != null)
            cursor.gameObject.SetActive(false);
    }

    private static Vector2 PuntoEnPantalla(Transform objetivo)
    {
        if (objetivo is RectTransform)
        {
            Canvas canvas = objetivo.GetComponentInParent<Canvas>();
            if (canvas != null)
            {
                canvas = canvas.rootCanvas;
                Camera camaraCanvas = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
                return RectTransformUtility.WorldToScreenPoint(camaraCanvas, objetivo.position);
            }
        }

        Vector3 posicion = objetivo.position;
        Renderer renderer = objetivo.GetComponent<Renderer>();
        Collider2D colision = objetivo.GetComponent<Collider2D>();
        if (renderer != null)
            posicion = renderer.bounds.center;
        else if (colision != null)
            posicion = colision.bounds.center;

        Camera camara = Camera.main;
        return camara != null ? (Vector2)camara.WorldToScreenPoint(posicion) : (Vector2)posicion;
    }

    private void Update()
    {
        bool pausado = GameManager.Instancia != null && GameManager.Instancia.estadoJuegoActual == GameManager.EstadoJuego.Pausado;
        if (TMP != null && enTutorial && corrutinaTutorial != null)
            TMP.enabled = !pausado;
        if (botonSiguiente != null)
            botonSiguiente.gameObject.SetActive(siguientePedido && !pausado);

        if (guiaDinamica != null && cursor != null)
        {
            (Transform origen, Transform destino, string texto) = guiaDinamica();
            cursorOrigen = origen;
            cursorDestino = destino;
            if (cursorTexto.text != texto)
                cursorTexto.text = texto;
            if (origen != null && !cursor.gameObject.activeSelf)
                cursor.gameObject.SetActive(true);
        }

        if (cursor == null || !cursor.gameObject.activeSelf)
            return;

        if (pausado)
        {
            cursorGrupo.alpha = 0f;
            return;
        }

        if (cursorOrigen == null)
        {
            cursor.gameObject.SetActive(false);
            return;
        }

        UnityEngine.InputSystem.Pointer puntero = UnityEngine.InputSystem.Pointer.current;
        if (puntero != null && (puntero.press.wasPressedThisFrame || (puntero.press.isPressed && cursorOcultoHasta > Time.unscaledTime)))
            cursorOcultoHasta = Time.unscaledTime + 2.5f;

        bool oculto = Time.unscaledTime < cursorOcultoHasta;
        cursorGrupo.alpha = Mathf.MoveTowards(cursorGrupo.alpha, oculto ? 0f : 1f, Time.unscaledDeltaTime * 4f);
        if (oculto)
        {
            cursorTiempo = 0f;
            return;
        }

        cursorTiempo += Time.unscaledDeltaTime;
        Vector2 inicio = PuntoEnPantalla(cursorOrigen);

        if (cursorDestino != null)
        {
            Vector2 fin = PuntoEnPantalla(cursorDestino);
            float ciclo = (cursorTiempo * 0.55f) % 1f;
            float escala = 1f;
            Vector2 punto;

            if (ciclo < 0.2f)
            {
                punto = inicio;
                escala = Mathf.Lerp(1f, 0.85f, ciclo / 0.2f);
            }
            else if (ciclo < 0.8f)
            {
                float k = Mathf.SmoothStep(0f, 1f, (ciclo - 0.2f) / 0.6f);
                punto = Vector2.Lerp(inicio, fin, k);
                escala = 0.85f;
            }
            else
            {
                punto = fin;
                escala = Mathf.Lerp(0.85f, 1f, (ciclo - 0.8f) / 0.2f);
            }

            cursor.position = punto;
            cursorMano.localScale = Vector3.one * escala;
            cursorMano.anchoredPosition = Vector2.zero;
        }
        else
        {
            float golpe = Mathf.Abs(Mathf.Sin(cursorTiempo * 4f));
            cursor.position = inicio;
            cursorMano.anchoredPosition = new Vector2(0f, -12f * (1f - golpe));
            cursorMano.localScale = Vector3.one * Mathf.Lerp(0.88f, 1f, golpe);
        }
    }

    private Button botonSiguiente;

    private void ActivarCanvasTutorial()
    {
        TMP.raycastTarget = false;
        for (Transform t = TMP.transform; t != null; t = t.parent)
        {
            if (!t.gameObject.activeSelf)
                t.gameObject.SetActive(true);
        }
    }

    private void MostrarBotonSiguiente(bool mostrar)
    {
        if (botonSiguiente == null)
            botonSiguiente = CrearBotonSiguiente(TMP.transform.parent);
        siguientePedido = mostrar;
        botonSiguiente.gameObject.SetActive(mostrar);
    }

    private Button CrearBotonSiguiente(Transform padre)
    {
        GameObject go = new GameObject("BotonSiguiente", typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(padre, false);
        RectTransform rt = (RectTransform)go.transform;
        rt.anchorMin = new Vector2(1f, 0f);
        rt.anchorMax = new Vector2(1f, 0f);
        rt.pivot = new Vector2(1f, 0f);
        rt.anchoredPosition = new Vector2(-40f, 40f);
        rt.sizeDelta = new Vector2(280f, 100f);
        go.GetComponent<Image>().color = new Color(1f, 0.85f, 0.4f);
        Button boton = go.GetComponent<Button>();
        boton.onClick.AddListener(() => VerificarContinuar(AccionEsperada.PulsarBloqueador));

        GameObject texto = new GameObject("Texto", typeof(RectTransform), typeof(TextMeshProUGUI));
        texto.transform.SetParent(go.transform, false);
        RectTransform trt = (RectTransform)texto.transform;
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.offsetMin = Vector2.zero;
        trt.offsetMax = Vector2.zero;
        TextMeshProUGUI tmp = texto.GetComponent<TextMeshProUGUI>();
        tmp.text = "Siguiente";
        tmp.fontSize = 48;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.black;

        go.SetActive(false);
        return boton;
    }

    public void MarcarComoCompletado()
    {
        PlayerPrefs.SetInt(ClaveTutorialCompletado, 1);
        PlayerPrefs.Save();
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