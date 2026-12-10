using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Events;

public class ControladorVolumen : MonoBehaviour
{
    [SerializeField] private AudioMixer mezclador;

    [Header("Eventos visuales")]
    public UnityEvent<bool> OnMusicaCambiada; 
    public UnityEvent<bool> OnSFXCambiado;    

    private const float VolumenNormal = 0f;
    private const float VolumenSilencio = -80f;
    private const string ClaveMusica = "VolumenMusica";
    private const string ClaveSFX = "VolumenSFX";

    private bool musicaActiva = true;
    private bool sfxActivo = true;
    private bool enPausa = false;
    private float nivelMusica = 1f;
    private float nivelSFX = 1f;

    public float NivelMusica => musicaActiva ? nivelMusica : 0f;
    public float NivelSFX => sfxActivo ? nivelSFX : 0f;

    private void Awake()
    {
        nivelMusica = PlayerPrefs.GetFloat(ClaveMusica, 1f);
        nivelSFX = PlayerPrefs.GetFloat(ClaveSFX, 1f);
        musicaActiva = nivelMusica > 0.001f;
        sfxActivo = nivelSFX > 0.001f;
    }

    private void Start()
    {
        ActualizarMusica();
        ActualizarSFX();
        OnMusicaCambiada.Invoke(musicaActiva);
        OnSFXCambiado.Invoke(sfxActivo);
    }

    public void AlternarMusica()
    {
        musicaActiva = !musicaActiva;
        if (musicaActiva && nivelMusica <= 0.001f)
            nivelMusica = 1f;
        PlayerPrefs.SetFloat(ClaveMusica, musicaActiva ? nivelMusica : 0f);
        ActualizarMusica();
        OnMusicaCambiada.Invoke(musicaActiva);
    }

    public void AlternarSFX()
    {
        sfxActivo = !sfxActivo;
        if (sfxActivo && nivelSFX <= 0.001f)
            nivelSFX = 1f;
        PlayerPrefs.SetFloat(ClaveSFX, sfxActivo ? nivelSFX : 0f);
        ActualizarSFX();
        OnSFXCambiado.Invoke(sfxActivo);
    }

    public void EstablecerVolumenMusica(float nivel)
    {
        nivelMusica = Mathf.Clamp01(nivel);
        PlayerPrefs.SetFloat(ClaveMusica, nivelMusica);
        bool activa = nivelMusica > 0.001f;
        if (activa != musicaActiva)
        {
            musicaActiva = activa;
            OnMusicaCambiada.Invoke(musicaActiva);
        }
        ActualizarMusica();
    }

    public void EstablecerVolumenSFX(float nivel)
    {
        nivelSFX = Mathf.Clamp01(nivel);
        PlayerPrefs.SetFloat(ClaveSFX, nivelSFX);
        bool activo = nivelSFX > 0.001f;
        if (activo != sfxActivo)
        {
            sfxActivo = activo;
            OnSFXCambiado.Invoke(sfxActivo);
        }
        ActualizarSFX();
    }

    private static float ADecibeles(float nivel)
    {
        if (nivel <= 0.001f) return VolumenSilencio;
        return Mathf.Max(VolumenSilencio, Mathf.Log10(nivel) * 20f);
    }

    private void ActualizarMusica()
    {
        float volumen = VolumenNormal + ADecibeles(nivelMusica);

        if (!musicaActiva)
        {
            volumen = VolumenSilencio;
        }

        mezclador.SetFloat("VolumenMusica", Mathf.Max(VolumenSilencio, volumen));
    }

    private void ActualizarSFX()
    {
        float nivel = ADecibeles(nivelSFX);
        float volumen = VolumenNormal + nivel;

        if (!sfxActivo)
        {
            volumen = VolumenSilencio;
        }

        float volumenUI = VolumenNormal + nivel;

        if (!sfxActivo)
        {
            volumenUI = VolumenSilencio;
        }

        volumen = Mathf.Max(VolumenSilencio, volumen);
        volumenUI = Mathf.Max(VolumenSilencio, volumenUI);

        mezclador.SetFloat("VolumenSFX_UI", volumenUI);
        mezclador.SetFloat("VolumenSFX_Corto", volumen);
        mezclador.SetFloat("VolumenSFX_Olla", volumen);
        mezclador.SetFloat("VolumenSFX_Sarten", volumen);
    }
    public void AlternarPausa()
    {
        if (GameManager.Instancia != null) return;
        EstablecerPausa(!enPausa);
    }

    public void EstablecerPausa(bool pausado)
    {
        enPausa = pausado;
        AudioListener.pause = enPausa;
    }

    private void Update()
    {
        if (GameManager.Instancia == null) return;
        bool pausado = GameManager.Instancia.estadoJuegoActual == GameManager.EstadoJuego.Pausado;
        if (pausado != enPausa || AudioListener.pause != enPausa) EstablecerPausa(pausado);
    }

    private void OnDisable()
    {
        AudioListener.pause = false;
    }
}
