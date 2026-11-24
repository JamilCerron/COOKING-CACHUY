using System.Collections;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;

/// <summary>
/// Conecta DiaTransicion (cortina + carteles) con el GameManager SIN modificar los scripts del equipo.
/// - Cuando el GameManager carga un nivel  -> cartel de INICIO, el reloj espera hasta que se abra la cortina.
/// - Cuando el temporizador llega a 0       -> cortina baja y cartel de FIN.
/// - Al presionar CONTINUAR                 -> recién ahí se muestra el inicio del siguiente día.
/// Si otro sistema del juego ya recarga el nivel cuando se acaba el tiempo, se respeta lo que hizo
/// y solo se espera a que el jugador cierre el cartel de fin.
/// </summary>
[DefaultExecutionOrder(-100)]   // corre antes que el temporizador para adelantarse a su fin
public class ConectorTransicionDia : MonoBehaviour
{
    [Header("REFERENCIAS")]
    [Tooltip("El objeto HUD_TransicionDia que creó el armador")]
    public DiaTransicion transicion;
    [Tooltip("El texto de GANANCIA del HUD (de ahí se lee cuánto se recaudó)")]
    public TextMeshProUGUI textoGanancia;

    [Header("RECAUDACIÓN")]
    [Tooltip("Actívalo si GANANCIA suma todos los días. Así se cuenta solo lo de este día.")]
    public bool gananciaEsAcumulada = true;

    public enum AccionSiNoCumple { IrAlMenu, MostrarPanelDerrota, RepetirDia }
    [Header("SI NO CUMPLE LA CUOTA")]
    [Tooltip("Qué pasa al darle CONTINUAR cuando no se llegó a la cuota")]
    public AccionSiNoCumple siNoCumple = AccionSiNoCumple.IrAlMenu;

    [Header("ESTRELLAS (multiplicador de la cuota)")]
    [Tooltip("1 estrella si recauda >= cuota x este valor")] public float unaEstrella = 1f;
    [Tooltip("2 estrellas")] public float dosEstrellas = 1.25f;
    [Tooltip("3 estrellas")] public float tresEstrellas = 1.5f;

    [Header("SOLO LECTURA")]
    [SerializeField] private bool esperandoCortina;
    [SerializeField] private bool mostrandoFin;
    [SerializeField] private bool inicioPendiente;
    [SerializeField] private int gananciaAlEmpezarDia;
    [SerializeField] private int recaudadoHoy;

    // foto del estado justo antes de que se acabe el tiempo
    bool agotandoEsteFrame;
    int fotoNivel, fotoCuota, fotoGanancia;
    GameManager.EstadoJuego fotoEstado;

    void Awake()
    {
        if (transicion == null)
        {
#if UNITY_2023_1_OR_NEWER
            transicion = FindFirstObjectByType<DiaTransicion>(FindObjectsInactive.Include);
#else
            transicion = FindObjectOfType<DiaTransicion>(true);
#endif
        }
        if (transicion == null) { Debug.LogError("ConectorTransicionDia: no encuentro DiaTransicion en la escena.", this); enabled = false; return; }

        transicion.mostrarInicioAlEmpezar = false;      // ahora lo controla el GameManager
        transicion.gameObject.SetActive(false);         // no se ve en el menú principal
    }

    void Start()
    {
        if (!enabled) return;
        if (GameManager.Instancia != null)
        {
            GameManager.Instancia.OnNivelCargado += AlCargarNivel;
            GameManager.Instancia.OnLimpiarPartida += AlLimpiarPartida;
        }
        else Debug.LogError("ConectorTransicionDia: no hay GameManager en la escena.", this);

        if (SistemaTemporizadorDeJuego.Instancia != null) SistemaTemporizadorDeJuego.Instancia.OnTiempoAgotado += AlAgotarseTiempo;
        else Debug.LogError("ConectorTransicionDia: no hay SistemaTemporizadorDeJuego en la escena.", this);

        transicion.alAbrirLocal.AddListener(AlAbrirLocal);
        transicion.alContinuar.AddListener(AlContinuar);
    }

    void OnDestroy()
    {
        if (GameManager.Instancia != null)
        {
            GameManager.Instancia.OnNivelCargado -= AlCargarNivel;
            GameManager.Instancia.OnLimpiarPartida -= AlLimpiarPartida;
        }
        if (SistemaTemporizadorDeJuego.Instancia != null) SistemaTemporizadorDeJuego.Instancia.OnTiempoAgotado -= AlAgotarseTiempo;
    }

    void AlLimpiarPartida()
    {
        StopAllCoroutines();
        esperandoCortina = false;
        mostrandoFin = false;
        inicioPendiente = false;
        agotandoEsteFrame = false;

        if (transicion != null)
            transicion.gameObject.SetActive(false);
    }

    void Update()
    {
        var t = SistemaTemporizadorDeJuego.Instancia;
        var gm = GameManager.Instancia;
        if (t == null || gm == null) return;

        if (esperandoCortina)
        {
            t.ActivarTemporizador = false;
            Time.timeScale = 0; // Congela el local tanto en el cartel de inicio como en el de fin
        }
        else if (t.ActivarTemporizador && t.tiempoRestante - Time.deltaTime <= 0f)
        {
            agotandoEsteFrame = true;
            TomarFoto();
        }
    }

    void LateUpdate() => agotandoEsteFrame = false;

    void TomarFoto()
    {
        var gm = GameManager.Instancia;
        fotoNivel = gm.nivelActual;
        fotoCuota = gm.NivelActual.cuotaDiaria;
        fotoGanancia = LeerGanancia();
        fotoEstado = gm.estadoJuegoActual;
    }

    // ---------------- INICIO DEL DÍA ----------------
    void AlCargarNivel(ConfiguracionNivel nivel)
    {
        // si el nivel se recargó porque se acabó el tiempo, primero va el cartel de fin
        if (agotandoEsteFrame || mostrandoFin)
        {
            inicioPendiente = true;
            esperandoCortina = true;
            if (SistemaTemporizadorDeJuego.Instancia != null) SistemaTemporizadorDeJuego.Instancia.ActivarTemporizador = false;
            return;
        }
        MostrarInicio();
    }

    void MostrarInicio()
    {
        var gm = GameManager.Instancia;
        esperandoCortina = true;
        Time.timeScale = 0;
        if (SistemaTemporizadorDeJuego.Instancia != null)
            SistemaTemporizadorDeJuego.Instancia.ActivarTemporizador = false;

        transicion.gameObject.SetActive(true);
        transicion.MostrarInicio(gm.nivelActual, gm.NivelActual.cuotaDiaria);
    }

    void AlAbrirLocal()
    {
        gananciaAlEmpezarDia = LeerGanancia();
        esperandoCortina = false;
        Time.timeScale = 1; // Recién aquí empieza a correr el local
        var t = SistemaTemporizadorDeJuego.Instancia;
        if (t != null) { t.tiempoRestante = t.temporiadorALeer; t.ActivarTemporizador = true; }
        transicion.gameObject.SetActive(false);
    }

    // ---------------- FIN DEL DÍA ----------------
    void AlAgotarseTiempo()
    {
        if (!agotandoEsteFrame) TomarFoto();            // por si acaso
        if (fotoEstado != GameManager.EstadoJuego.EnJuego) return;   // ignora tutorial
        if (mostrandoFin) return;

        recaudadoHoy = gananciaEsAcumulada ? Mathf.Max(0, fotoGanancia - gananciaAlEmpezarDia) : fotoGanancia;

        int estrellas = 0;
        float tercio = fotoCuota / 3f;
        if (recaudadoHoy >= tercio) estrellas = 1;   
        if (recaudadoHoy >= tercio * 2f) estrellas = 2;   
        if (recaudadoHoy >= fotoCuota) estrellas = 3;  

        mostrandoFin = true;
        esperandoCortina = true;
        Time.timeScale = 0;                             // congela el local detrás de la cortina
        transicion.gameObject.SetActive(true);
        transicion.MostrarFin(fotoNivel, fotoCuota, recaudadoHoy, estrellas);
        Debug.Log($"[Conector] Fin del día {fotoNivel}: cuota {fotoCuota}, recaudado {recaudadoHoy}, estrellas {estrellas}");
    }

    void AlContinuar() => StartCoroutine(SiguienteDia());

    IEnumerator SiguienteDia()
    {
        yield return null;
        var gm = GameManager.Instancia;
        mostrandoFin = false;
        bool cumplio = recaudadoHoy >= fotoCuota;

        if (!cumplio && siNoCumple == AccionSiNoCumple.IrAlMenu)
        {
            inicioPendiente = false;
            esperandoCortina = false;
            transicion.gameObject.SetActive(false);
            gm.VolverAlMenuPrincipal();
            yield break;
        }
        if (!cumplio && siNoCumple == AccionSiNoCumple.MostrarPanelDerrota)
        {
            inicioPendiente = false;
            esperandoCortina = false;
            transicion.gameObject.SetActive(false);
            gm.CambiarEstadoJuego(GameManager.EstadoJuego.Derrota);
            yield break;
        }
        if (cumplio && gm.nivelActual >= gm.TotalNiveles)
        {
            inicioPendiente = false;
            esperandoCortina = false;
            transicion.gameObject.SetActive(false);
            gm.TerminarJuego();
            yield break;
        }
        if (inicioPendiente)
        {
            // otro sistema ya cargó el siguiente nivel (o repitió): solo mostramos su inicio
            inicioPendiente = false;
            if (gm.estadoJuegoActual == GameManager.EstadoJuego.EnJuego)
            {
                Time.timeScale = 1;
                MostrarInicio();
                yield break;
            }
        }
        else if (gm.estadoJuegoActual == GameManager.EstadoJuego.EnJuego)
        {
            // nadie recargó nada: lo hacemos nosotros según la cuota
            if (cumplio) gm.CargarCondicionesSiguienteNivel();
            else gm.RecargarCondicionesNivelActual();
            if (gm.estadoJuegoActual == GameManager.EstadoJuego.EnJuego) yield break;   // AlCargarNivel ya muestra el inicio
        }

        // el GameManager está en otra pantalla (Victoria, Derrota...): quitamos la cortina para verla
        esperandoCortina = false;
        transicion.gameObject.SetActive(false);
    }

    // ---------------- utilidades ----------------
    int LeerGanancia()
    {
        if (textoGanancia == null) { Debug.LogWarning("ConectorTransicionDia: falta asignar 'Texto Ganancia'. Se usará 0.", this); return 0; }
        var m = Regex.Match(textoGanancia.text, @"-?\d+");
        return m.Success ? int.Parse(m.Value) : 0;
    }
}
