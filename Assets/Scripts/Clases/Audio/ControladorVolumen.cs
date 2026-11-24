using UnityEngine;
using UnityEngine.Audio;

public class ControladorVolumen : MonoBehaviour
{
    [SerializeField] private AudioMixer mezclador;

    private const float VolumenNormal = 0f;
    private const float VolumenPausa = -15f;
    private const float VolumenSilencio = -80f;

    private bool musicaActiva = true;
    private bool sfxActivo = true;
    private bool enPausa = false;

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

    public void AlternarMusica()
    {
        musicaActiva = !musicaActiva;
        ActualizarMusica();
    }

    public void AlternarSFX()
    {
        sfxActivo = !sfxActivo;
        ActualizarSFX();
    }

    private void ActualizarMusica()
    {
        float volumen = !musicaActiva ? VolumenSilencio : (enPausa ? VolumenPausa : VolumenNormal);
        mezclador.SetFloat("VolumenMusica", volumen);
    }

    private void ActualizarSFX()
    {
        float volumen = !sfxActivo ? VolumenSilencio : (enPausa ? VolumenPausa : VolumenNormal);
        mezclador.SetFloat("VolumenSFX", volumen);
    }
}