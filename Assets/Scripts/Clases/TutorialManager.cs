using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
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

    [Header("AUDIO")]
    [SerializeField] protected ReproductorSFX reproductor;
    [SerializeField] private AudioClip clip_pasarTexto;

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
    private bool clienteListo;
    private bool introTerminada;

    public bool PermiteClientes => !enTutorial || corrutinaTutorial == null || introTerminada;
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
        if (accion == AccionEsperada.Cliente_ListoParaOrdenar)
            clienteListo = true;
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
        OcultarEtiquetasIngredientes();
        clienteListo = false;
        introTerminada = false;
        ReanudarTrasNota();
        OcultarMarco();
        OcultarCursor();
        ApagarFoco();
        siguientePedido = false;
        OcultarNota();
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

    private IEnumerator MostrarYEsperarClickVarios(string mensaje, string texto, params Transform[] objetivos)
    {
        MostrarMarco(objetivos[0], texto);
        marcoObjetivos.Clear();
        foreach (Transform objetivo in objetivos)
        {
            if (objetivo != null)
                marcoObjetivos.Add(objetivo);
        }
        if (marcoObjetivos.Count > 0)
            marco.gameObject.SetActive(true);
        yield return MostrarYEsperarClick(mensaje);
        reproductor.ReproducirSFX_Corto(clip_pasarTexto);
        OcultarMarco();
    }

    private IEnumerator MostrarYEsperarClick(string mensaje, Transform origen, Transform destino, string texto)
    {
        MostrarMarco(destino != null ? destino : origen, texto);
        yield return MostrarYEsperarClick(mensaje);
        reproductor.ReproducirSFX_Corto(clip_pasarTexto);
        OcultarMarco();
    }

    private RectTransform marco;
    private bool hayRectMarco;
    private Rect rectMarco;
    private RectTransform[] marcoLados;
    private TextMeshProUGUI marcoTexto;
    private Transform marcoObjetivo;
    private readonly List<Transform> marcoObjetivos = new List<Transform>();

    private void CrearMarco()
    {
        if (cursor == null)
            CrearCursor();

        GameObject raiz = new GameObject("MarcoTutorial", typeof(RectTransform));
        raiz.transform.SetParent(cursor.parent, false);
        marco = (RectTransform)raiz.transform;
        marco.anchorMin = Vector2.zero;
        marco.anchorMax = Vector2.zero;
        marco.pivot = Vector2.zero;

        marcoLados = new RectTransform[8];
        for (int i = 0; i < 8; i++)
        {
            GameObject lado = new GameObject("Lado", typeof(RectTransform), typeof(Image));
            lado.transform.SetParent(raiz.transform, false);
            Image imagen = lado.GetComponent<Image>();
            imagen.color = i < 4 ? new Color32(58, 31, 92, 255) : new Color32(255, 214, 74, 255);
            imagen.raycastTarget = false;
            marcoLados[i] = (RectTransform)lado.transform;
        }

        GameObject fondo = new GameObject("Etiqueta", typeof(RectTransform), typeof(Image));
        fondo.transform.SetParent(raiz.transform, false);
        RectTransform frt = (RectTransform)fondo.transform;
        frt.anchorMin = new Vector2(0.5f, 0f);
        frt.anchorMax = new Vector2(0.5f, 0f);
        frt.pivot = new Vector2(0.5f, 1f);
        frt.anchoredPosition = new Vector2(0f, -14f);
        frt.sizeDelta = new Vector2(240f, 48f);
        Image imagenFondo = fondo.GetComponent<Image>();
        imagenFondo.color = new Color(0.1f, 0.07f, 0.05f, 0.85f);
        imagenFondo.raycastTarget = false;
        marcoTexto = CrearTextoNota(fondo.transform, cursorTexto != null ? cursorTexto.font : null, new Color32(255, 214, 74, 255), 16f, 28f, new Vector2(8f, 4f));

        raiz.SetActive(false);
    }

    private void MostrarMarco(Transform objetivo, string texto)
    {
        if (marco == null)
            CrearMarco();
        marcoObjetivo = objetivo;
        marcoObjetivos.Clear();
        if (objetivo != null)
            marcoObjetivos.Add(objetivo);
        marcoTexto.text = texto;
        marcoTexto.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(texto));
        marco.gameObject.SetActive(objetivo != null);
    }

    private void OcultarMarco()
    {
        hayRectMarco = false;
        marcoObjetivo = null;
        marcoObjetivos.Clear();
        if (marco != null)
            marco.gameObject.SetActive(false);
    }

    private bool RectEnPantalla(Transform objetivo, out Rect rect)
    {
        rect = default;
        Vector3[] esquinas = new Vector3[4];
        if (objetivo is RectTransform rectObjetivo)
        {
            Canvas canvas = objetivo.GetComponentInParent<Canvas>();
            if (canvas == null)
                return false;
            canvas = canvas.rootCanvas;
            Camera camaraCanvas = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            rectObjetivo.GetWorldCorners(esquinas);
            for (int i = 0; i < 4; i++)
                esquinas[i] = RectTransformUtility.WorldToScreenPoint(camaraCanvas, esquinas[i]);
        }
        else
        {
            if (!objetivo.gameObject.activeInHierarchy)
                return false;
            Bounds limites = default;
            bool hayLimites = false;
            Renderer propio = objetivo.GetComponent<Renderer>();
            if (propio != null && propio.enabled)
            {
                limites = propio.bounds;
                hayLimites = true;
            }
            else
            {
                foreach (Renderer hijo in objetivo.GetComponentsInChildren<Renderer>())
                {
                    if (!hijo.enabled || hijo is ParticleSystemRenderer)
                        continue;
                    if (hayLimites)
                        limites.Encapsulate(hijo.bounds);
                    else
                        limites = hijo.bounds;
                    hayLimites = true;
                }
            }
            if (!hayLimites)
            {
                Collider2D colision = objetivo.GetComponentInChildren<Collider2D>();
                if (colision == null)
                    return false;
                limites = colision.bounds;
            }
            Camera camara = Camera.main;
            if (camara == null)
                return false;
            esquinas[0] = camara.WorldToScreenPoint(limites.min);
            esquinas[1] = camara.WorldToScreenPoint(limites.max);
            esquinas[2] = esquinas[0];
            esquinas[3] = esquinas[1];
        }

        float minX = Mathf.Min(esquinas[0].x, esquinas[1].x, esquinas[2].x, esquinas[3].x);
        float maxX = Mathf.Max(esquinas[0].x, esquinas[1].x, esquinas[2].x, esquinas[3].x);
        float minY = Mathf.Min(esquinas[0].y, esquinas[1].y, esquinas[2].y, esquinas[3].y);
        float maxY = Mathf.Max(esquinas[0].y, esquinas[1].y, esquinas[2].y, esquinas[3].y);
        rect = Rect.MinMaxRect(minX, minY, maxX, maxY);
        return true;
    }

    private void ActualizarMarco(bool pausado)
    {
        if (marco == null || !marco.gameObject.activeSelf)
            return;
        bool hayRect = false;
        Rect rect = default;
        foreach (Transform objetivo in marcoObjetivos)
        {
            if (objetivo == null || !RectEnPantalla(objetivo, out Rect parcial))
                continue;
            rect = hayRect ? Rect.MinMaxRect(Mathf.Min(rect.xMin, parcial.xMin), Mathf.Min(rect.yMin, parcial.yMin),
                Mathf.Max(rect.xMax, parcial.xMax), Mathf.Max(rect.yMax, parcial.yMax)) : parcial;
            hayRect = true;
        }
        hayRectMarco = hayRect && !pausado;
        rectMarco = rect;
        if (!hayRect || pausado)
        {
            marco.localScale = Vector3.zero;
            return;
        }

        float escala = cursor.parent.GetComponent<Canvas>().scaleFactor;
        float pulso = 3f + 3f * Mathf.Abs(Mathf.Sin(Time.unscaledTime * 4f));
        float margen = pulso * escala;
        rect = Rect.MinMaxRect(rect.xMin - margen, rect.yMin - margen, rect.xMax + margen, rect.yMax + margen);

        marco.localScale = Vector3.one;
        marco.position = new Vector3(rect.xMin, rect.yMin, 0f);
        Vector2 tamano = rect.size / Mathf.Max(0.0001f, escala);
        marco.sizeDelta = tamano;

        RectTransform etiqueta = (RectTransform)marcoTexto.transform.parent;
        bool etiquetaArriba = rect.yMin - (etiqueta.sizeDelta.y + 20f) * escala < 0f;
        etiqueta.anchorMin = new Vector2(0.5f, etiquetaArriba ? 1f : 0f);
        etiqueta.anchorMax = etiqueta.anchorMin;
        etiqueta.pivot = new Vector2(0.5f, etiquetaArriba ? 0f : 1f);
        float medioAncho = etiqueta.sizeDelta.x * 0.5f * escala;
        float centroX = rect.center.x;
        float corrimiento = 0f;
        if (centroX - medioAncho < 8f)
            corrimiento = 8f - (centroX - medioAncho);
        else if (centroX + medioAncho > Screen.width - 8f)
            corrimiento = Screen.width - 8f - (centroX + medioAncho);
        etiqueta.anchoredPosition = new Vector2(corrimiento / Mathf.Max(0.0001f, escala), etiquetaArriba ? 14f : -14f);

        float grueso = 3f;
        float borde = 1.5f;
        for (int i = 0; i < 8; i++)
        {
            float g = i < 4 ? grueso + borde * 2f : grueso;
            float desfase = i < 4 ? -borde : 0f;
            RectTransform lado = marcoLados[i];
            lado.anchorMin = Vector2.zero;
            lado.anchorMax = Vector2.zero;
            lado.pivot = Vector2.zero;
            switch (i % 4)
            {
                case 0:
                    lado.anchoredPosition = new Vector2(desfase, desfase);
                    lado.sizeDelta = new Vector2(tamano.x - desfase * 2f, g);
                    break;
                case 1:
                    lado.anchoredPosition = new Vector2(desfase, tamano.y - g - desfase);
                    lado.sizeDelta = new Vector2(tamano.x - desfase * 2f, g);
                    break;
                case 2:
                    lado.anchoredPosition = new Vector2(desfase, desfase);
                    lado.sizeDelta = new Vector2(g, tamano.y - desfase * 2f);
                    break;
                default:
                    lado.anchoredPosition = new Vector2(tamano.x - g - desfase, desfase);
                    lado.sizeDelta = new Vector2(g, tamano.y - desfase * 2f);
                    break;
            }
        }
    }

    private IEnumerator MostrarYEsperarClick(string mensaje, string sufijo = SufijoContinuar)
    {
        accionesPendientes.Clear();
        MostrarNota(mensaje + sufijo);
        EstablecerAccionesEsperadas(AccionEsperada.PulsarBloqueador);
        yield return EsperarAccion();
        OcultarNota();
    }

    [SerializeField] private TMP_FontAsset fuenteNotas;
    private Canvas canvasNotas;
    private GameObject nota;
    private TextMeshProUGUI notaTexto;
    private GameObject instruccion;
    private TextMeshProUGUI instruccionTexto;
    private float notaDesde;
    private RectTransform notaCaja;
    private Image notaFondo;
    private bool notaArriba;
    private bool pausaPorNota;
    private float escalaAntesDeNota = 1f;

    private void PausarPorNota()
    {
        if (pausaPorNota)
            return;
        escalaAntesDeNota = Time.timeScale;
        Time.timeScale = 0f;
        pausaPorNota = true;
    }

    private void ReanudarTrasNota()
    {
        if (!pausaPorNota)
            return;
        Time.timeScale = escalaAntesDeNota;
        pausaPorNota = false;
    }

    private void CrearNotas()
    {
        GameObject go = new GameObject("CanvasNotasTutorial", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        go.transform.SetParent(transform, false);
        canvasNotas = go.GetComponent<Canvas>();
        canvasNotas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasNotas.sortingOrder = 900;
        CanvasScaler escalador = go.GetComponent<CanvasScaler>();
        escalador.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escalador.referenceResolution = new Vector2(1920f, 1080f);
        escalador.matchWidthOrHeight = 0.5f;

        TMP_FontAsset fuente = fuenteNotas;
        HUDComedor hud = HudComedor();
        if (fuente == null && hud != null && hud.textoCuota != null)
            fuente = hud.textoCuota.font;
        if (fuente == null && TMP != null)
            fuente = TMP.font;

        instruccion = new GameObject("Instruccion", typeof(RectTransform), typeof(Image));
        instruccion.transform.SetParent(go.transform, false);
        RectTransform irt = (RectTransform)instruccion.transform;
        irt.anchorMin = new Vector2(0.5f, 1f);
        irt.anchorMax = new Vector2(0.5f, 1f);
        irt.pivot = new Vector2(0.5f, 1f);
        irt.anchoredPosition = new Vector2(0f, -24f);
        irt.sizeDelta = new Vector2(1000f, 110f);
        Image fondoInstruccion = instruccion.GetComponent<Image>();
        fondoInstruccion.color = new Color(0.1f, 0.07f, 0.05f, 0.82f);
        fondoInstruccion.raycastTarget = false;
        instruccionTexto = CrearTextoNota(instruccion.transform, fuente, Color.white, 22f, 38f, new Vector2(24f, 10f));

        nota = new GameObject("Nota", typeof(RectTransform), typeof(Image), typeof(Button));
        nota.transform.SetParent(go.transform, false);
        RectTransform fondo = (RectTransform)nota.transform;
        fondo.anchorMin = Vector2.zero;
        fondo.anchorMax = Vector2.one;
        fondo.offsetMin = Vector2.zero;
        fondo.offsetMax = Vector2.zero;
        nota.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.45f);
        Button boton = nota.GetComponent<Button>();
        boton.transition = Selectable.Transition.None;
        boton.onClick.AddListener(() =>
        {
            if (Time.unscaledTime - notaDesde >= 0.35f)
                VerificarContinuar(AccionEsperada.PulsarBloqueador);
        });

        GameObject borde = new GameObject("Borde", typeof(RectTransform), typeof(Image));
        borde.transform.SetParent(nota.transform, false);
        RectTransform brt = (RectTransform)borde.transform;
        brt.sizeDelta = new Vector2(920f, 400f);
        notaCaja = brt;
        notaFondo = nota.GetComponent<Image>();
        Image imagenBorde = borde.GetComponent<Image>();
        imagenBorde.color = new Color(0.35f, 0.22f, 0.12f, 1f);
        imagenBorde.raycastTarget = false;

        GameObject papel = new GameObject("Papel", typeof(RectTransform), typeof(Image));
        papel.transform.SetParent(borde.transform, false);
        RectTransform prt = (RectTransform)papel.transform;
        prt.anchorMin = Vector2.zero;
        prt.anchorMax = Vector2.one;
        prt.offsetMin = new Vector2(8f, 8f);
        prt.offsetMax = new Vector2(-8f, -8f);
        Image imagenPapel = papel.GetComponent<Image>();
        imagenPapel.color = new Color(1f, 0.96f, 0.86f, 1f);
        imagenPapel.raycastTarget = false;

        notaTexto = CrearTextoNota(papel.transform, fuente, new Color(0.2f, 0.12f, 0.07f), 26f, 46f, new Vector2(48f, 70f));
        RectTransform nrt = notaTexto.rectTransform;
        nrt.offsetMin = new Vector2(48f, 80f);
        nrt.offsetMax = new Vector2(-48f, -36f);

        TextMeshProUGUI pista = CrearTextoNota(papel.transform, fuente, new Color(0.45f, 0.32f, 0.22f), 20f, 28f, Vector2.zero);
        RectTransform pirt = pista.rectTransform;
        pirt.anchorMin = new Vector2(0f, 0f);
        pirt.anchorMax = new Vector2(1f, 0f);
        pirt.pivot = new Vector2(0.5f, 0f);
        pirt.offsetMin = new Vector2(24f, 18f);
        pirt.offsetMax = new Vector2(-24f, 62f);
        pista.text = "Toque para continuar";

        nota.SetActive(false);
        instruccion.SetActive(false);
    }

    private static TextMeshProUGUI CrearTextoNota(Transform padre, TMP_FontAsset fuente, Color color, float minimo, float maximo, Vector2 margen)
    {
        GameObject go = new GameObject("Texto", typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(padre, false);
        RectTransform rt = (RectTransform)go.transform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = margen;
        rt.offsetMax = -margen;
        TextMeshProUGUI texto = go.GetComponent<TextMeshProUGUI>();
        if (fuente != null)
            texto.font = fuente;
        texto.enableAutoSizing = true;
        texto.fontSizeMin = minimo;
        texto.fontSizeMax = maximo;
        texto.alignment = TextAlignmentOptions.Center;
        texto.color = color;
        texto.raycastTarget = false;
        return texto;
    }

    private void MostrarNota(string mensaje)
    {
        if (canvasNotas == null)
            CrearNotas();
        notaTexto.text = mensaje;
        notaDesde = Time.unscaledTime;
        if (notaArriba)
        {
            notaCaja.anchorMin = new Vector2(0.5f, 1f);
            notaCaja.anchorMax = new Vector2(0.5f, 1f);
            notaCaja.pivot = new Vector2(0.5f, 1f);
            notaCaja.anchoredPosition = new Vector2(0f, -20f);
            notaCaja.sizeDelta = new Vector2(1000f, 230f);
            notaFondo.color = new Color(0f, 0f, 0f, 0.12f);
        }
        else
        {
            notaCaja.anchorMin = new Vector2(0.5f, 0.5f);
            notaCaja.anchorMax = new Vector2(0.5f, 0.5f);
            notaCaja.pivot = new Vector2(0.5f, 0.5f);
            notaCaja.anchoredPosition = Vector2.zero;
            notaCaja.sizeDelta = new Vector2(920f, 400f);
            notaFondo.color = new Color(0f, 0f, 0f, 0.45f);
        }
        nota.SetActive(true);
        PausarPorNota();
        PosicionarNota();
    }

    private void PosicionarNota()
    {
        if (nota == null || !nota.activeSelf)
            return;

        bool conFoco = focoVisible;
        if (hayRectMarco && !notaArriba)
        {
            float escalaNotas = Mathf.Max(0.0001f, canvasNotas.scaleFactor);
            float espacioArriba = (Screen.height - rectMarco.yMax) / escalaNotas;
            float espacioAbajo = rectMarco.yMin / escalaNotas;
            bool abajo = espacioAbajo > espacioArriba;
            float espacio = Mathf.Max(espacioArriba, espacioAbajo);
            float alto = Mathf.Clamp(espacio - 40f, 220f, 360f);
            notaCaja.anchorMin = new Vector2(0.5f, abajo ? 0f : 1f);
            notaCaja.anchorMax = notaCaja.anchorMin;
            notaCaja.pivot = notaCaja.anchorMin;
            notaCaja.anchoredPosition = new Vector2(0f, abajo ? 20f : -20f);
            notaCaja.sizeDelta = new Vector2(960f, alto);
        }

        if (conFoco)
            notaFondo.color = Color.clear;
        else
            notaFondo.color = notaArriba ? new Color(0f, 0f, 0f, 0.12f) : new Color(0f, 0f, 0f, 0.45f);
    }

    private Canvas canvasFoco;
    private FocoTutorial foco;
    private bool focoVisible;
    private readonly List<Rect> huecosFoco = new List<Rect>();
    private readonly List<Rect> huecosLocales = new List<Rect>();
    private const float AlfaFocoMarco = 0.8f;
    private const float AlfaFocoGuia = 0.62f;

    private void CrearFoco()
    {
        GameObject go = new GameObject("CanvasFocoTutorial", typeof(Canvas), typeof(CanvasScaler));
        go.transform.SetParent(transform, false);
        canvasFoco = go.GetComponent<Canvas>();
        canvasFoco.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasFoco.sortingOrder = 850;

        GameObject capa = new GameObject("Foco", typeof(RectTransform));
        capa.transform.SetParent(go.transform, false);
        RectTransform rt = (RectTransform)capa.transform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        foco = capa.AddComponent<FocoTutorial>();
        foco.raycastTarget = false;
        foco.color = new Color(0f, 0f, 0f, 0f);
    }

    private void AgregarHueco(Transform objetivo, float margen)
    {
        if (objetivo == null || !EnVista(objetivo) || !RectEnPantalla(objetivo, out Rect rect))
            return;
        AgregarHueco(rect, margen);
    }

    private void AgregarHueco(Rect rect, float margen)
    {
        rect = Rect.MinMaxRect(rect.xMin - margen, rect.yMin - margen, rect.xMax + margen, rect.yMax + margen);
        if (rect.xMax < 0f || rect.yMax < 0f || rect.xMin > Screen.width || rect.yMin > Screen.height)
            return;
        huecosFoco.Add(rect);
    }

    private void ActualizarFoco(bool pausado)
    {
        bool activo = enTutorial && corrutinaTutorial != null && !pausado;
        huecosFoco.Clear();
        float alfa = 0f;

        if (activo)
        {
            float margen = Mathf.Max(10f, Screen.height * 0.012f);
            if (marco != null && marco.gameObject.activeSelf && hayRectMarco)
            {
                AgregarHueco(rectMarco, margen);
                alfa = AlfaFocoMarco;
            }
            else if (etiquetasIngredientes.Count > 0)
            {
                foreach ((RectTransform _, Transform objetivo) in etiquetasIngredientes)
                    AgregarHueco(objetivo, margen);
                alfa = AlfaFocoMarco;
            }
            else if (cursor != null && cursor.gameObject.activeSelf && cursorOrigen != null)
            {
                AgregarHueco(cursorOrigen, margen);
                AgregarHueco(cursorDestino, margen);
                alfa = AlfaFocoGuia;
            }
            if (huecosFoco.Count == 0)
                alfa = 0f;
        }

        if (canvasFoco == null)
        {
            if (alfa <= 0f)
            {
                focoVisible = false;
                return;
            }
            CrearFoco();
        }

        RectTransform rt = foco.rectTransform;
        huecosLocales.Clear();
        foreach (Rect hueco in huecosFoco)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, hueco.min, null, out Vector2 minimo);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, hueco.max, null, out Vector2 maximo);
            huecosLocales.Add(Rect.MinMaxRect(minimo.x, minimo.y, maximo.x, maximo.y));
        }
        if (alfa > 0f)
            foco.Definir(huecosLocales);

        Color color = foco.color;
        color.a = Mathf.MoveTowards(color.a, alfa, Time.unscaledDeltaTime * 4f);
        foco.color = color;
        focoVisible = color.a > 0.01f && alfa > 0f;
        canvasFoco.enabled = color.a > 0.001f;
    }

    private void ApagarFoco()
    {
        focoVisible = false;
        if (foco != null)
            foco.color = new Color(0f, 0f, 0f, 0f);
        if (canvasFoco != null)
            canvasFoco.enabled = false;
    }

    private void OcultarNota()
    {
        if (nota != null)
            nota.SetActive(false);
        ReanudarTrasNota();
    }

    private void ActualizarNotas(bool pausado)
    {
        if (canvasNotas == null)
        {
            if (!enTutorial || corrutinaTutorial == null)
                return;
            CrearNotas();
        }

        bool activo = enTutorial && corrutinaTutorial != null && !pausado;
        canvasNotas.enabled = activo;
        if (TMP != null && activo)
            TMP.enabled = false;

        string texto = TMP != null ? TMP.text : "";
        bool mostrarInstruccion = activo && !nota.activeSelf && !string.IsNullOrEmpty(texto);
        instruccion.SetActive(mostrarInstruccion);
        if (mostrarInstruccion && instruccionTexto.text != texto)
            instruccionTexto.text = texto;
    }

    #endregion

    #region Secuencia del tutorial

    public IEnumerator IniciarTutorial()
    {
        yield return TutorialInterfaz();
        yield return TutorialAtencionCliente();
        yield return TutorialEstacionCorte();
        yield return TutorialEstacionCoccion();
        yield return TutorialEstacionEmplatado();
        yield return TutorialEntrega();
        yield return TutorialFinal();
    }

    private IEnumerator TutorialInterfaz()
    {
        Permitir();
        HUDComedor hud = HudComedor();
        if (hud != null)
        {
            for (Transform padre = hud.transform; padre != null; padre = padre.parent)
            {
                if (!padre.gameObject.activeSelf)
                    padre.gameObject.SetActive(true);
            }
        }

        yield return MostrarYEsperarClick("¡Bienvenido a Cooking Cachuy!\nAtienda a sus clientes y prepare sus pedidos antes de que se cansen de esperar.");
        yield return MostrarYEsperarClick("Esta es la Cuota: el dinero que debe juntar en el día.",
            hud != null && hud.textoCuota != null ? hud.textoCuota.transform : null, null, "Cuota");
        yield return MostrarYEsperarClick("Aquí ve cuánto lleva ganado. Pedidos completos y rápidos dejan mejor propina.",
            hud != null && hud.textoGanancia != null ? hud.textoGanancia.transform : null, null, "Ganancia");
        yield return MostrarYEsperarClick("Este es el tiempo del día. Alcance la Cuota antes de que se acabe.",
            hud != null && hud.textoTiempo != null ? hud.textoTiempo.transform : null, null, "Tiempo");
        yield return MostrarYEsperarClickVarios("Con estos botones se mueve entre el Comedor, Corte, Cocción y Emplatado.", "Estaciones",
            BotonEstacion(GameManager.TipoBoton.BotonIrComedor), BotonEstacion(GameManager.TipoBoton.BotonIrCorte),
            BotonEstacion(GameManager.TipoBoton.BotonIrCoccion), BotonEstacion(GameManager.TipoBoton.BotonIrEmplatado));
        GameObject pausa = GameObject.Find("Button_Pausa");
        yield return MostrarYEsperarClick("Aquí puede pausar el juego y ajustar la música y el sonido.",
            pausa != null ? pausa.transform : null, null, "Pausa");
        introTerminada = true;
    }

    private HUDComedor HudComedor()
    {
        return FindFirstObjectByType<HUDComedor>(FindObjectsInactive.Include);
    }

    private Transform TicketTransform()
    {
        PedidosUI pedidos = FindFirstObjectByType<PedidosUI>();
        if (pedidos != null && portaComandas != null)
        {
            RectTransform tarjeta = pedidos.TarjetaDe(portaComandas.TicketActivo);
            if (tarjeta != null)
                return tarjeta;
        }
        foreach (TicketVisual visual in FindObjectsByType<TicketVisual>(FindObjectsSortMode.None))
        {
            if (visual != null && visual.isActiveAndEnabled)
                return visual.transform;
        }
        Transform ticket = ObjetivoSprite(TipoSprite.Ticket1);
        if (ticket != null)
            return ticket;
        return portaComandas != null ? portaComandas.transform : null;
    }

    private Transform ObjetivoGameObject(TipoGameObject tipo)
    {
        GameObjectData dato = gameObjects.Find(g => g.tipoGameObject == tipo);
        return dato != null && dato.objeto != null ? dato.objeto.transform : null;
    }

    private IEnumerator TutorialAtencionCliente()
    {
        Permitir();
        DesactivarGameObject(TipoGameObject.TMP_RecaudacionAcumulado);
        DesactivarGameObject(TipoGameObject.TMP_RecaudacionDiaria);
        DesactivarGameObject(TipoGameObject.TMP_Temporizador);
        if (!clienteListo)
        {
            TMP.text = "Espere a que llegue su primer cliente.";
            yield return new WaitUntil(() => clienteListo);
        }

        Cliente primerCliente = FindFirstObjectByType<Cliente>();
        yield return MostrarYEsperarClick("¡Llegó un cliente! Los clientes no esperan para siempre: si tarda, se impacientan, luego se enojan y al final se van sin pagar.",
            primerCliente != null ? primerCliente.transform : null, null, "Cliente");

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
        MostrarEtiquetasIngredientes();
        notaArriba = true;
        yield return MostrarYEsperarClick("Estos son los ingredientes de la Estación de Corte.");
        notaArriba = false;
        OcultarEtiquetasIngredientes();

        yield return MostrarYEsperarClick("Este es el Ticket del pedido. Dice qué ingredientes usar, si van a la Olla o a la Sartén, la entrada y la crema.",
            TicketTransform(), null, "Ticket");

        Ingrediente.TipoIngrediente? primero = PrimerFaltanteCorte();
        string nombrePrimero = primero.HasValue ? ConArticulo(primero.Value) : "el ingrediente";
        ingredienteGuiado = primero;
        TMP.text = "Mantenga pulsado " + nombrePrimero + " y arrástrelo sobre la Tabla de Picar.";
        yield return EsperarCondicionGuiada(GuiaPrimerCorte, TablaConIngredienteGuiado);
        ingredienteGuiado = null;

        TMP.text = "Arrastre el cuchillo sobre el ingrediente para cortarlo.";
        yield return EsperarCondicionGuiada(GuiaCorte, TablaConIngredienteCortado);

        TMP.text = "Ponga el ingrediente cortado en la Rejilla.";
        yield return EsperarGuiado(GuiaCorte, AccionEsperada.IngredienteEnRejilla);

        yield return MostrarYEsperarClick("En cada estación hay un Tacho para botar lo que se queme o no sirva.",
            TachoEn("TachoDeBasuraCorte"), null, "Tacho");

        if (!CorteCompleto())
        {
            TMP.text = "Corte el resto de ingredientes del Ticket que encuentre aquí y muévalos a la Rejilla: " + ListaFaltantesCorte() + ".";
            yield return EsperarCondicionGuiada(GuiaCorte, CorteCompleto);
        }
    }

    private IEnumerator TutorialEstacionCoccion()
    {
        Permitir(Zona.Ingrediente);
        TMP.text = "¡Todo cortado! Vaya a la Estación de Cocción.";
        ActivarBoton(GameManager.TipoBoton.BotonIrCoccion);
        yield return Esperar(BotonEstacion(GameManager.TipoBoton.BotonIrCoccion), null, "Pulse", AccionEsperada.PulsarBotonIrCoccion);
        DesactivarBotones();

        Permitir(Zona.Ingrediente);
        TMP.text = "Arrastre un ingrediente a la Olla o Sartén según su tipo de cocción en el Ticket.";
        yield return Esperar(ObjetivoSprite(TipoSprite.Rejilla), ObjetivoSprite(TipoSprite.Olla), "Arrastre",
            AccionEsperada.ColocarIngredienteEnCocinador);

        Permitir(Zona.CocinaPulsar);
        TMP.text = "Pulse la Olla o la Sartén para empezar a cocinar.";
        yield return EsperarGuiado(GuiaCoccion, AccionEsperada.PulsarCocinador);

        Permitir(Zona.Ingrediente, Zona.CocinaPulsar, Zona.CocinaRecoger, Zona.CocinaVaciar, Zona.Plato);
        ActivarBoton(GameManager.TipoBoton.BotonIrCorte);
        ActivarBoton(GameManager.TipoBoton.BotonIrCoccion);
        ActivarBoton(GameManager.TipoBoton.BotonIrComedor);
        yield return MostrarYEsperarClick("La Barra muestra el progreso. Si no recoge la comida a tiempo, se quema.\n" +
            "Si se quema, púlsela para sacarla.");
        if (vigiaQuemados == null)
            vigiaQuemados = StartCoroutine(VigilarQuemados());

        TMP.text = "Cuando la Barra se llene, pulse la Olla o la Sartén para pasar la comida a la Rejilla de cocidos.";
        yield return EsperarGuiado(GuiaCoccion, AccionEsperada.CocidoEnRejilla);
        DesactivarBotones();

        Permitir(Zona.Ingrediente, Zona.CocinaPulsar, Zona.CocinaRecoger, Zona.CocinaVaciar, Zona.Plato);
        ActivarBoton(GameManager.TipoBoton.BotonIrCorte);
        ActivarBoton(GameManager.TipoBoton.BotonIrCoccion);
        ActivarBoton(GameManager.TipoBoton.BotonIrComedor);
        ActivarBoton(GameManager.TipoBoton.BotonIrEmplatado);
        TMP.text = "Cocine todos los ingredientes del Ticket. Si le falta algo, vuelva a Corte. Cuando termine, vaya a Emplatado.";
        yield return Esperar(BotonEstacion(GameManager.TipoBoton.BotonIrEmplatado), null, "Cuando termine, pulse",
            AccionEsperada.PulsarBotonIrEmplatado);
        DesactivarBotones();
    }

    private IEnumerator TutorialEstacionEmplatado()
    {
        if (vigiaQuemados != null)
        {
            StopCoroutine(vigiaQuemados);
            vigiaQuemados = null;
            if (TMP != null && TMP.text == TextoQuemado)
                TMP.text = "";
        }
        Permitir(Zona.Plato, Zona.Timbre, Zona.Ingrediente, Zona.CocinaPulsar, Zona.CocinaRecoger, Zona.CocinaVaciar);
        ActivarBoton(GameManager.TipoBoton.BotonIrCorte);
        ActivarBoton(GameManager.TipoBoton.BotonIrCoccion);
        ActivarBoton(GameManager.TipoBoton.BotonIrComedor);
        ActivarBoton(GameManager.TipoBoton.BotonIrEmplatado);
        while (!PlatoListo())
        {
            TMP.text = "Arrastre al plato los ingredientes del Ticket. Si algo no va, arrástrelo al Tacho.";
            yield return EsperarCondicionGuiada(GuiaEmplatado, () => PlatoCompleto() || PlatoListo());
            if (PlatoListo())
                break;

            TMP.text = "¡Está todo! Pulse la Campana para servir el plato.";
            yield return EsperarCondicionGuiada(GuiaEmplatado, () => PlatoListo() || !PlatoCompleto());
        }
        DesactivarBotones();

        Permitir(Zona.Entrada);
        TMP.text = "Ahora la entrada: arrástrela a la bandeja. Si se equivoca, púlsela para quitarla.";
        yield return EsperarCondicion(EntradaEnEstante(), PuntoEntradaTransform(), "Arrastre", EntradaCorrectaServida);

        TipoCrema crema = GestorCremas.Instancia != null ? GestorCremas.Instancia.cremaTutorial : TipoCrema.Mayonesa;
        Permitir(Zona.Crema);
        TMP.text = "El cliente también pidió " + GestorCremas.NombreCrema(crema) + ". Arrástrela a la bandeja.";
        yield return EsperarCondicion(FuenteCremaTransform(crema), PuntoCremaTransform(), "Arrastre",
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
        yield return MostrarYEsperarClick("¡Pedido entregado! El cliente paga el precio del plato.\nSi le sirve las cremas que pidió, deja propina. Si la entrada o las cremas no son las que pidió, paga menos.");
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

    private (Transform, Transform, string) GuiaCoccionCocinadores()
    {
        Cocinador quemado = null;
        Cocinador listo = null;
        Cocinador sinEmpezar = null;
        foreach (Cocinador cocinador in FindObjectsByType<Cocinador>(FindObjectsSortMode.None))
        {
            Ingrediente contenido = cocinador.ContenidoActual;
            if (contenido == null)
                continue;
            Ingrediente.Estado estado = contenido.ObtenerEstado();
            if (estado == Ingrediente.Estado.Quemado)
                quemado = cocinador;
            else if (estado == Ingrediente.Estado.Cocido || estado == Ingrediente.Estado.Frito)
                listo = cocinador;
            else if (!cocinador.Cocinando)
                sinEmpezar = cocinador;
        }

        if (quemado != null)
            return (quemado.transform, null, "Se quemó: pulse");
        if (listo != null)
            return (listo.transform, null, "Listo: pulse");
        if (sinEmpezar != null)
            return (sinEmpezar.transform, null, "Pulse para cocinar");
        return (null, null, "");
    }

    private Ingrediente.TipoIngrediente? ingredienteGuiado;
    private Coroutine vigiaQuemados;
    private const string TextoQuemado = "Se quemó: arrástrelo de la Rejilla de cocidos al Tacho y vuelva a Corte por otro ingrediente.";

    private (Transform, Transform, string) GuiaPrimerCorte()
    {
        if (!ingredienteGuiado.HasValue)
            return GuiaCorte();
        TablaDePicar tabla = Tabla();
        if (tabla != null && tabla.Ingrediente != null && tabla.Ingrediente.tipoIngrediente != ingredienteGuiado.Value)
            return (TablaTransform(), TachoEn("TachoDeBasuraCorte"), "Ese no es: bótelo");
        return (FuenteIngrediente(ingredienteGuiado.Value), TablaTransform(), "Saque " + ConArticulo(ingredienteGuiado.Value));
    }

    private ArrastreCocido QuemadoEnRejilla()
    {
        foreach (ArrastreCocido cocido in FindObjectsByType<ArrastreCocido>(FindObjectsSortMode.None))
        {
            if (cocido.enPlato)
                continue;
            Ingrediente ingrediente = cocido.GetComponent<Ingrediente>();
            if (ingrediente != null && ingrediente.ObtenerEstado() == Ingrediente.Estado.Quemado)
                return cocido;
        }
        return null;
    }

    private IEnumerator VigilarQuemados()
    {
        while (enTutorial)
        {
            if (QuemadoEnRejilla() == null || TMP == null)
            {
                yield return null;
                continue;
            }

            string anterior = TMP.text;
            TMP.text = TextoQuemado;
            while (enTutorial && QuemadoEnRejilla() != null)
            {
                if (TMP.text != TextoQuemado)
                {
                    anterior = TMP.text;
                    TMP.text = TextoQuemado;
                }
                yield return null;
            }
            if (TMP != null && TMP.text == TextoQuemado)
                TMP.text = anterior;
        }
        vigiaQuemados = null;
    }

    private static string ConArticulo(Ingrediente.TipoIngrediente tipo)
    {
        switch (tipo)
        {
            case Ingrediente.TipoIngrediente.Papa:
            case Ingrediente.TipoIngrediente.Cebolla:
            case Ingrediente.TipoIngrediente.Carne:
            case Ingrediente.TipoIngrediente.Arverja:
                return "la " + NombreIngrediente(tipo);
            default:
                return "el " + NombreIngrediente(tipo);
        }
    }

    private (Transform, Transform, string) GuiaCoccion()
    {
        ArrastreCocido quemadoFuera = QuemadoEnRejilla();
        if (quemadoFuera != null)
            return (quemadoFuera.transform, TachoEn("TachoDeBasuraCoccion"), "Al Tacho");
        return GuiaCoccionCocinadores();
    }

    private (Transform, Transform, string) GuiaCorte()
    {
        TablaDePicar tabla = Tabla();
        if (tabla != null && tabla.Ingrediente != null)
        {
            if (!IngredientesDeCorte().Contains(tabla.Ingrediente.tipoIngrediente))
                return (TablaTransform(), TachoEn("TachoDeBasuraCorte"), "No va: bótelo");
            if (tabla.Ingrediente.ObtenerEstado() != Ingrediente.Estado.Cortado)
                return (ObjetivoSprite(TipoSprite.Cuchillo), TablaTransform(), "Corte");
            return (TablaTransform(), ObjetivoSprite(TipoSprite.Rejilla), "Arrastre");
        }

        Ingrediente.TipoIngrediente? faltante = PrimerFaltanteCorte();
        if (faltante.HasValue)
        {
            Transform fuente = FuenteIngrediente(faltante.Value);
            return (fuente, TablaTransform(), "Saque " + NombreIngrediente(faltante.Value));
        }
        return (null, null, "");
    }

    private IEnumerator EsperarCondicionGuiada(Func<(Transform, Transform, string)> guia, Func<bool> condicion)
    {
        accionesPendientes.Clear();
        (Transform origen, Transform destino, string texto) = guia();
        MostrarCursor(origen, destino, texto);
        guiaDinamica = guia;
        yield return new WaitUntil(condicion);
        OcultarCursor();
    }

    private static readonly Ingrediente.TipoIngrediente[] SinCortar =
    {
        Ingrediente.TipoIngrediente.Arroz,
        Ingrediente.TipoIngrediente.Arverja,
    };

    private List<PreparacionRequerida> RecetaPedido()
    {
        GestorDePlatillos gestor = GestorDePlatillos.Instancia;
        if (gestor == null || gestor.platillosActivos.Count == 0 || gestor.platillosActivos[0] == null)
            return new List<PreparacionRequerida>();
        return gestor.platillosActivos[0].receta;
    }

    private List<Ingrediente.TipoIngrediente> IngredientesDeCorte()
    {
        List<Ingrediente.TipoIngrediente> tipos = new List<Ingrediente.TipoIngrediente>();
        foreach (PreparacionRequerida paso in RecetaPedido())
        {
            if (Array.IndexOf(SinCortar, paso.ingredienteRequerido) < 0 && !tipos.Contains(paso.ingredienteRequerido))
                tipos.Add(paso.ingredienteRequerido);
        }
        return tipos;
    }

    private bool CortadoEnRejilla(Ingrediente.TipoIngrediente tipo)
    {
        foreach (Rejilla rejilla in FindObjectsByType<Rejilla>(FindObjectsSortMode.None))
        {
            foreach (Transform elemento in rejilla.ElementosAlmacenados)
            {
                if (elemento == null)
                    continue;
                Ingrediente ingrediente = elemento.GetComponent<Ingrediente>();
                if (ingrediente != null && ingrediente.tipoIngrediente == tipo && ingrediente.ObtenerEstado() == Ingrediente.Estado.Cortado)
                    return true;
            }
        }
        return false;
    }

    private Ingrediente.TipoIngrediente? PrimerFaltanteCorte()
    {
        foreach (Ingrediente.TipoIngrediente tipo in IngredientesDeCorte())
        {
            if (!CortadoEnRejilla(tipo))
                return tipo;
        }
        return null;
    }

    private bool CorteCompleto()
    {
        return IngredientesDeCorte().Count > 0 && !PrimerFaltanteCorte().HasValue;
    }

    private string ListaFaltantesCorte()
    {
        List<string> nombres = new List<string>();
        foreach (Ingrediente.TipoIngrediente tipo in IngredientesDeCorte())
        {
            if (!CortadoEnRejilla(tipo))
                nombres.Add(NombreIngrediente(tipo));
        }
        return string.Join(", ", nombres);
    }

    private static string NombreIngrediente(Ingrediente.TipoIngrediente tipo)
    {
        switch (tipo)
        {
            case Ingrediente.TipoIngrediente.Higado: return "Hígado";
            case Ingrediente.TipoIngrediente.Arverja: return "Alverja";
            default: return tipo.ToString();
        }
    }

    private List<Ingrediente> IngredientesEnterosVisibles()
    {
        List<Ingrediente> lista = new List<Ingrediente>();
        TablaDePicar tabla = Tabla();
        foreach (Ingrediente ingrediente in FindObjectsByType<Ingrediente>(FindObjectsSortMode.None))
        {
            Ingrediente.Estado estado = ingrediente.ObtenerEstado();
            if (estado != Ingrediente.Estado.Entero && estado != Ingrediente.Estado.Crudo)
                continue;
            if (tabla != null && tabla.Ingrediente == ingrediente)
                continue;
            SpriteRenderer render = ingrediente.GetComponentInChildren<SpriteRenderer>();
            if (render == null || !render.enabled)
                continue;
            if (!EnVista(ingrediente.transform))
                continue;
            lista.Add(ingrediente);
        }
        return lista;
    }

    private Transform FuenteIngrediente(Ingrediente.TipoIngrediente tipo)
    {
        foreach (Ingrediente ingrediente in IngredientesEnterosVisibles())
        {
            if (ingrediente.tipoIngrediente == tipo)
                return ingrediente.transform;
        }
        switch (tipo)
        {
            case Ingrediente.TipoIngrediente.Higado: return ObjetivoSprite(TipoSprite.RecipienteHigado);
            case Ingrediente.TipoIngrediente.Carne: return ObjetivoSprite(TipoSprite.RecipienteCarne);
            case Ingrediente.TipoIngrediente.Pollo: return ObjetivoSprite(TipoSprite.RecipientePollo);
            case Ingrediente.TipoIngrediente.Papa: return ObjetivoSprite(TipoSprite.Papa);
            default: return null;
        }
    }

    private static bool EnVista(Transform objetivo)
    {
        if (objetivo == null)
            return false;
        if (objetivo is RectTransform)
            return true;
        Camera camara = Camera.main;
        if (camara == null)
            return true;
        Vector3 vista = camara.WorldToViewportPoint(objetivo.position);
        return vista.x >= 0f && vista.x <= 1f && vista.y >= 0f && vista.y <= 1f;
    }

    private static Transform TachoEn(string nombre)
    {
        GameObject go = GameObject.Find(nombre);
        return go != null ? go.transform : null;
    }

    private bool CoincideConReceta(Ingrediente ingrediente)
    {
        foreach (PreparacionRequerida paso in RecetaPedido())
        {
            if (paso.ingredienteRequerido == ingrediente.tipoIngrediente && paso.estadoRequerido == ingrediente.ObtenerEstado())
                return true;
        }
        return false;
    }

    private bool PlatoCompleto()
    {
        PlatoArmado plato = PlatoArmado.Instancia;
        List<PreparacionRequerida> receta = RecetaPedido();
        if (plato == null || receta.Count == 0 || plato.Items.Count != receta.Count)
            return false;
        List<PreparacionRequerida> pendientes = new List<PreparacionRequerida>(receta);
        foreach (ArrastreCocido item in plato.Items)
        {
            Ingrediente ingrediente = item != null ? item.GetComponent<Ingrediente>() : null;
            if (ingrediente == null)
                return false;
            PreparacionRequerida encontrado = pendientes.Find(p => p.ingredienteRequerido == ingrediente.tipoIngrediente && p.estadoRequerido == ingrediente.ObtenerEstado());
            if (encontrado == null)
                return false;
            pendientes.Remove(encontrado);
        }
        return pendientes.Count == 0;
    }

    private (Transform, Transform, string) GuiaEmplatado()
    {
        PlatoArmado plato = PlatoArmado.Instancia;
        if (plato != null)
        {
            foreach (ArrastreCocido item in plato.Items)
            {
                Ingrediente ingrediente = item != null ? item.GetComponent<Ingrediente>() : null;
                if (ingrediente != null && !CoincideConReceta(ingrediente))
                    return (item.transform, TachoEn("TachoDeBasuraEmplatado"), "No va: bótelo");
            }
        }

        if (PlatoCompleto())
            return (TimbreTransform(), null, "Pulse");

        foreach (ArrastreCocido cocido in FindObjectsByType<ArrastreCocido>(FindObjectsSortMode.None))
        {
            if (cocido.enPlato)
                continue;
            Ingrediente ingrediente = cocido.GetComponent<Ingrediente>();
            if (ingrediente == null)
                continue;
            if (!CoincideConReceta(ingrediente))
                return (cocido.transform, TachoEn("TachoDeBasuraEmplatado"), "No va: bótelo");
            return (cocido.transform, PlatoTransform(), "Arrastre");
        }
        return (null, null, "");
    }

    private readonly List<(RectTransform etiqueta, Transform objetivo)> etiquetasIngredientes = new List<(RectTransform, Transform)>();

    private void MostrarEtiquetasIngredientes()
    {
        OcultarEtiquetasIngredientes();
        if (cursor == null)
            CrearCursor();
        Camera camara = Camera.main;
        List<Ingrediente.TipoIngrediente> vistos = new List<Ingrediente.TipoIngrediente>();
        foreach (Ingrediente ingrediente in IngredientesEnterosVisibles())
        {
            if (vistos.Contains(ingrediente.tipoIngrediente))
                continue;
            vistos.Add(ingrediente.tipoIngrediente);
            AgregarEtiqueta(ingrediente.transform, NombreIngrediente(ingrediente.tipoIngrediente));
        }

        if (!vistos.Contains(Ingrediente.TipoIngrediente.Carne))
            AgregarEtiqueta(ObjetivoSprite(TipoSprite.RecipienteCarne), "Carne");
        if (!vistos.Contains(Ingrediente.TipoIngrediente.Pollo))
            AgregarEtiqueta(ObjetivoSprite(TipoSprite.RecipientePollo), "Pollo");
        if (!vistos.Contains(Ingrediente.TipoIngrediente.Higado))
            AgregarEtiqueta(ObjetivoSprite(TipoSprite.RecipienteHigado), "Hígado");
    }

    private void AgregarEtiqueta(Transform objetivo, string nombre)
    {
        if (objetivo == null)
            return;
        GameObject fondo = new GameObject("EtiquetaIngrediente", typeof(RectTransform), typeof(Image));
        fondo.transform.SetParent(cursor.parent, false);
        RectTransform rt = (RectTransform)fondo.transform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.zero;
        rt.pivot = new Vector2(0.5f, 0f);
        rt.sizeDelta = new Vector2(170f, 40f);
        Image imagen = fondo.GetComponent<Image>();
        imagen.color = new Color(0.1f, 0.07f, 0.05f, 0.85f);
        imagen.raycastTarget = false;
        TextMeshProUGUI texto = CrearTextoNota(fondo.transform, cursorTexto != null ? cursorTexto.font : null, new Color32(255, 214, 74, 255), 14f, 24f, new Vector2(6f, 3f));
        texto.text = nombre;
        etiquetasIngredientes.Add((rt, objetivo));
    }

    private void OcultarEtiquetasIngredientes()
    {
        foreach ((RectTransform etiqueta, Transform _) in etiquetasIngredientes)
        {
            if (etiqueta != null)
                Destroy(etiqueta.gameObject);
        }
        etiquetasIngredientes.Clear();
    }

    private void ActualizarEtiquetasIngredientes(bool pausado)
    {
        foreach ((RectTransform etiqueta, Transform objetivo) in etiquetasIngredientes)
        {
            if (etiqueta == null)
                continue;
            bool visible = !pausado && objetivo != null && RectEnPantalla(objetivo, out Rect rect);
            etiqueta.gameObject.SetActive(visible);
            if (visible && RectEnPantalla(objetivo, out Rect zona))
                etiqueta.position = new Vector3(zona.center.x, zona.yMax + 6f, 0f);
        }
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

    private bool TablaConIngredienteGuiado()
    {
        TablaDePicar tabla = Tabla();
        if (tabla == null || tabla.Ingrediente == null)
            return false;
        return !ingredienteGuiado.HasValue || tabla.Ingrediente.tipoIngrediente == ingredienteGuiado.Value;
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

    private Transform PuntoEntradaTransform()
    {
        FieldInfo campo = typeof(SistemaColocarIngredientesOEntradas).GetField("puntoColocacionBandejaFinal", BindingFlags.Instance | BindingFlags.NonPublic);
        if (campo != null)
        {
            foreach (SistemaColocarIngredientesOEntradas sistema in FindObjectsByType<SistemaColocarIngredientesOEntradas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                Transform punto = campo.GetValue(sistema) as Transform;
                if (punto != null)
                    return punto;
            }
        }
        return BandejaFinalTransform();
    }

    private Transform PuntoCremaTransform()
    {
        GestorCremas gestor = GestorCremas.Instancia;
        if (gestor != null && gestor.puntosBandeja != null)
        {
            for (int i = 0; i < gestor.puntosBandeja.Length; i++)
            {
                if (gestor.puntosBandeja[i] != null && !gestor.SlotOcupado(i))
                    return gestor.puntosBandeja[i];
            }
        }
        return ZonaBandejaTransform();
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
    private RectTransform cursorAnillo;
    private Image cursorAnilloImagen;

    private static Sprite CrearSpriteAnillo()
    {
        const int lado = 16;
        Texture2D tex = new Texture2D(lado, lado, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;
        Color amarillo = new Color32(255, 214, 74, 255);
        Color oscuro = new Color32(76, 27, 2, 255);
        Vector2 centro = new Vector2(7.5f, 7.5f);
        for (int x = 0; x < lado; x++)
        {
            for (int y = 0; y < lado; y++)
            {
                float distancia = Vector2.Distance(new Vector2(x, y), centro);
                Color color = Color.clear;
                if (distancia >= 5.5f && distancia < 6.6f)
                    color = amarillo;
                else if ((distancia >= 4.6f && distancia < 5.5f) || (distancia >= 6.6f && distancia < 7.5f))
                    color = oscuro;
                tex.SetPixel(x, y, color);
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, lado, lado), new Vector2(0.5f, 0.5f), 100f);
    }

    private void ActualizarAnillo(float progreso)
    {
        if (cursorAnillo == null)
            return;
        bool visible = progreso >= 0f && progreso <= 1f;
        cursorAnillo.gameObject.SetActive(visible);
        if (!visible)
            return;
        cursorAnillo.localScale = Vector3.one * Mathf.Lerp(0.4f, 1.6f, progreso);
        Color color = cursorAnilloImagen.color;
        color.a = 1f - progreso;
        cursorAnilloImagen.color = color;
    }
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

        Sprite sprite = Resources.Load<Sprite>("Tutorial/ManoTutorial");
        Vector2 punta;
        if (sprite != null)
            punta = new Vector2(9.5f / 57f, 1f - 1.5f / 59f);
        else
            sprite = CrearSpriteMano(out punta);
        GameObject mano = new GameObject("Mano", typeof(RectTransform), typeof(Image));
        mano.transform.SetParent(raiz.transform, false);
        cursorMano = (RectTransform)mano.transform;
        cursorMano.pivot = punta;
        cursorMano.sizeDelta = new Vector2(86f, 89f);
        Image imagen = mano.GetComponent<Image>();
        imagen.sprite = sprite;
        imagen.raycastTarget = false;

        GameObject anillo = new GameObject("Anillo", typeof(RectTransform), typeof(Image));
        anillo.transform.SetParent(raiz.transform, false);
        anillo.transform.SetAsFirstSibling();
        cursorAnillo = (RectTransform)anillo.transform;
        cursorAnillo.sizeDelta = new Vector2(48f, 48f);
        cursorAnilloImagen = anillo.GetComponent<Image>();
        cursorAnilloImagen.sprite = CrearSpriteAnillo();
        cursorAnilloImagen.raycastTarget = false;
        anillo.SetActive(false);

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
        HUDComedor hudCursor = HudComedor();
        TMP_FontAsset fuenteCursor = fuenteNotas != null ? fuenteNotas : (hudCursor != null && hudCursor.textoCuota != null ? hudCursor.textoCuota.font : null);
        if (fuenteCursor != null)
            cursorTexto.font = fuenteCursor;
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
        string[] dibujo =
        {
            "....ww...........",
            "...wwww..........",
            "...wwws..........",
            "...wwws..........",
            "...wwws..........",
            "...wwws..........",
            "...wwwwoww.......",
            "...wwwwwwwoww....",
            ".wwwwwwwwwwwwwo..",
            "wwwwowwwwwwwwwss.",
            "wwwwowwwwwwwwwss.",
            ".wwwowwwwwwwwwss.",
            "..wwwwwwwwwwwwss.",
            "...wwwwwwwwwwss..",
            "....wwwwwwwwss...",
            "....ccccccccccc..",
            "....cdddddddddc..",
            "....ccccccccccc..",
        };

        int altoDibujo = dibujo.Length;
        int anchoDibujo = dibujo[0].Length;
        int ancho = anchoDibujo + 2;
        int alto = altoDibujo + 2;
        char[,] celdas = new char[ancho, alto];
        for (int fila = 0; fila < altoDibujo; fila++)
        {
            for (int columna = 0; columna < anchoDibujo; columna++)
                celdas[columna + 1, alto - 2 - fila] = dibujo[fila][columna];
        }

        Color borde = new Color32(58, 31, 92, 255);
        Color blanco = Color.white;
        Color sombra = new Color32(206, 194, 238, 255);
        Color puno = new Color32(232, 226, 250, 255);
        Color punoOscuro = new Color32(160, 146, 214, 255);

        bool Lleno(int x, int y)
        {
            if (x < 0 || y < 0 || x >= ancho || y >= alto)
                return false;
            char c = celdas[x, y];
            return c != '\0' && c != '.';
        }

        Texture2D tex = new Texture2D(ancho, alto, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;
        for (int x = 0; x < ancho; x++)
        {
            for (int y = 0; y < alto; y++)
            {
                Color color = Color.clear;
                switch (celdas[x, y])
                {
                    case 'w': color = blanco; break;
                    case 's': color = sombra; break;
                    case 'c': color = puno; break;
                    case 'd': color = punoOscuro; break;
                    case 'o': color = borde; break;
                    default:
                        if (Lleno(x - 1, y) || Lleno(x + 1, y) || Lleno(x, y - 1) || Lleno(x, y + 1))
                            color = borde;
                        break;
                }
                tex.SetPixel(x, y, color);
            }
        }

        tex.Apply();
        punta = new Vector2(6f / ancho, (alto - 1.5f) / alto);
        return Sprite.Create(tex, new Rect(0, 0, ancho, alto), punta, 100f);
    }

    private void MostrarCursor(Transform origen, Transform destino, string texto)
    {
        if (cursor == null)
            CrearCursor();

        cursorOrigen = origen;
        cursorDestino = destino;
        cursorTexto.text = texto;
        cursorTexto.transform.parent.gameObject.SetActive(false);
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
        ActualizarNotas(pausado);
        ActualizarMarco(pausado);
        ActualizarEtiquetasIngredientes(pausado);
        ActualizarFoco(pausado);
        PosicionarNota();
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

        if (pausado || !EnVista(cursorOrigen) || (cursorDestino != null && !EnVista(cursorDestino)))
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
            ActualizarAnillo(-1f);
        }
        else
        {
            float ciclo = (cursorTiempo * 0.9f) % 1f;
            float acercar = ciclo < 0.3f ? 1f - ciclo / 0.3f : (ciclo < 0.55f ? 0f : (ciclo - 0.55f) / 0.45f);
            bool presionado = ciclo >= 0.3f && ciclo < 0.55f;
            cursor.position = inicio;
            cursorMano.anchoredPosition = new Vector2(14f, -14f) * acercar;
            cursorMano.localScale = Vector3.one * (presionado ? 0.9f : 1f);
            ActualizarAnillo(ciclo >= 0.3f ? (ciclo - 0.3f) / 0.5f : -1f);
        }

        bool invertir = cursor.position.y < Screen.height * 0.3f;
        cursorMano.localRotation = invertir ? Quaternion.Euler(0f, 0f, 180f) : Quaternion.identity;
        if (invertir)
            cursorMano.anchoredPosition = -cursorMano.anchoredPosition;
        ((RectTransform)cursorTexto.transform.parent).anchoredPosition = new Vector2(0f, invertir ? 150f : -130f);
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

    public void MarcarComoPendiente()
    {
        PlayerPrefs.DeleteKey(ClaveTutorialCompletado);
        PlayerPrefs.Save();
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