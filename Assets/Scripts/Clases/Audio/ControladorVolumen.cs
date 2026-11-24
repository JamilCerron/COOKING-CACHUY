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
    private const float VolumenPausa = -8f;
    private const float VolumenSilencio = -80f;

    private bool musicaActiva = true;
    private bool sfxActivo = true;
    private bool enPausa = false;

    private void Start()
    {
        OnMusicaCambiada.Invoke(musicaActiva);
        OnSFXCambiado.Invoke(sfxActivo);
    }

    public void AlternarMusica()
    {
        musicaActiva = !musicaActiva;
        ActualizarMusica();
        OnMusicaCambiada.Invoke(musicaActiva);
    }

    public void AlternarSFX()
    {
        sfxActivo = !sfxActivo;
        ActualizarSFX();
        OnSFXCambiado.Invoke(sfxActivo);
    }

    private void ActualizarMusica()
    {
        float volumen = VolumenNormal;

        if (!musicaActiva)
        {
            volumen = VolumenSilencio;
        }
        else if (enPausa)
        {
            volumen = VolumenPausa;
        }

        mezclador.SetFloat("VolumenMusica", volumen);
    }

    private void ActualizarSFX()
    {
        float volumen = VolumenNormal;

        if (!sfxActivo)
        {
            volumen = VolumenSilencio;
        }
        else if (enPausa)
        {
            volumen = VolumenPausa;
        }

        float volumenUI = VolumenNormal;

        if (!sfxActivo)
        {
            volumenUI = VolumenSilencio;
        }

        mezclador.SetFloat("VolumenSFX_UI", volumenUI);
        mezclador.SetFloat("VolumenSFX_Corto", volumen);
        mezclador.SetFloat("VolumenSFX_Olla", volumen);
        mezclador.SetFloat("VolumenSFX_Sarten", volumen);
    }
    public void AlternarPausa()
    {
        EstablecerPausa(!enPausa);
    }

    public void EstablecerPausa(bool pausado)
    {
        enPausa = pausado;
        ActualizarMusica();
        ActualizarSFX();
    }
}