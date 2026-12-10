using System.Collections;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-100)]
public class ConectorTransicionDia : MonoBehaviour
{
    [Header("REFERENCIAS")]
    public DiaTransicion transicion;
    public TextMeshProUGUI textoGanancia;

    [Header("RECAUDACIÓN")]
    public bool gananciaEsAcumulada = true;

    public enum AccionSiNoCumple { IrAlMenu, MostrarPanelDerrota, RepetirDia }
    [Header("SI NO CUMPLE LA CUOTA")]
    public AccionSiNoCumple siNoCumple = AccionSiNoCumple.IrAlMenu;

    [Header("ESTRELLAS (multiplicador de la cuota)")]
    public float unaEstrella = 1f;
    public float dosEstrellas = 1.25f;
    public float tresEstrellas = 1.5f;
    [Range(0f, 1f)] public float parteParaUnaEstrella = 0.5f;
    [Range(0f, 1f)] public float parteParaDosEstrellas = 0.75f;

    [Header("SOLO LECTURA")]
    [SerializeField] private bool esperandoCortina;
    [SerializeField] private bool mostrandoFin;
    [SerializeField] private bool inicioPendiente;
    [SerializeField] private int gananciaAlEmpezarDia;
    [SerializeField] private int recaudadoHoy;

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

        transicion.mostrarInicioAlEmpezar = false;
        transicion.gameObject.SetActive(false);
    }

    void Start()
    {
        if (!enabled) return;
        if (GameManager.Instancia != null) GameManager.Instancia.OnNivelCargado += AlCargarNivel;
        else Debug.LogError("ConectorTransicionDia: no hay GameManager en la escena.", this);

        if (SistemaTemporizadorDeJuego.Instancia != null) SistemaTemporizadorDeJuego.Instancia.OnTiempoAgotado += AlAgotarseTiempo;
        else Debug.LogError("ConectorTransicionDia: no hay SistemaTemporizadorDeJuego en la escena.", this);

        transicion.alAbrirLocal.AddListener(AlAbrirLocal);
        transicion.alContinuar.AddListener(AlContinuar);
    }

    void OnDestroy()
    {
        if (GameManager.Instancia != null) GameManager.Instancia.OnNivelCargado -= AlCargarNivel;
        if (SistemaTemporizadorDeJuego.Instancia != null) SistemaTemporizadorDeJuego.Instancia.OnTiempoAgotado -= AlAgotarseTiempo;
    }

    void Update()
    {
        var t = SistemaTemporizadorDeJuego.Instancia;
        var gm = GameManager.Instancia;
        if (t == null || gm == null) return;

        if (esperandoCortina)
        {
            t.ActivarTemporizador = false;
            if (mostrandoFin) Time.timeScale = 0;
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

    void AlCargarNivel(ConfiguracionNivel nivel)
    {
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
        if (SistemaTemporizadorDeJuego.Instancia != null) SistemaTemporizadorDeJuego.Instancia.ActivarTemporizador = false;
        transicion.gameObject.SetActive(true);
        transicion.MostrarInicio(gm.nivelActual, gm.NivelActual.cuotaDiaria);
    }

    void AlAbrirLocal()
    {
        gananciaAlEmpezarDia = LeerGanancia();
        esperandoCortina = false;
        var t = SistemaTemporizadorDeJuego.Instancia;
        if (t != null) { t.tiempoRestante = t.temporiadorALeer; t.ActivarTemporizador = true; }
        transicion.gameObject.SetActive(false);
    }

    void AlAgotarseTiempo()
    {
        if (!agotandoEsteFrame) TomarFoto();
        if (fotoEstado != GameManager.EstadoJuego.EnJuego) return;
        if (mostrandoFin) return;

        recaudadoHoy = gananciaEsAcumulada ? Mathf.Max(0, fotoGanancia - gananciaAlEmpezarDia) : fotoGanancia;

        int estrellas = CalcularEstrellas(recaudadoHoy, fotoCuota);

        mostrandoFin = true;
        esperandoCortina = true;
        Time.timeScale = 0;
        transicion.gameObject.SetActive(true);
        transicion.MostrarFin(fotoNivel, fotoCuota, recaudadoHoy, estrellas, recaudadoHoy < fotoCuota && siNoCumple == AccionSiNoCumple.IrAlMenu);
        Debug.Log($"[Conector] Fin del día {fotoNivel}: cuota {fotoCuota}, recaudado {recaudadoHoy}, estrellas {estrellas}");
    }

    int CalcularEstrellas(int recaudado, int cuota)
    {
        if (cuota <= 0 || recaudado >= cuota) return 3;
        float parte = (float)recaudado / cuota;
        if (parte >= parteParaDosEstrellas) return 2;
        if (parte >= parteParaUnaEstrella) return 1;
        return 0;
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
            Time.timeScale = 1;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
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

        if (inicioPendiente)
        {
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
            if (cumplio) gm.CargarCondicionesSiguienteNivel();
            else gm.RecargarCondicionesNivelActual();
            if (gm.estadoJuegoActual == GameManager.EstadoJuego.EnJuego) yield break;
        }

        esperandoCortina = false;
        transicion.gameObject.SetActive(false);
    }

    SistemaRecaudacion recaudacion;

    int LeerGanancia()
    {
        if (recaudacion == null) recaudacion = FindFirstObjectByType<SistemaRecaudacion>();
        if (recaudacion != null) return recaudacion.DineroAcumulado;

        if (textoGanancia == null) { Debug.LogWarning("ConectorTransicionDia: falta asignar 'Texto Ganancia'. Se usará 0.", this); return 0; }
        var m = Regex.Match(textoGanancia.text, @"-?\d+");
        return m.Success ? int.Parse(m.Value) : 0;
    }
}
