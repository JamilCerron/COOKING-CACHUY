
using UnityEngine;
using UnityEngine.Audio;

public class ControladorAudio : MonoBehaviour
{
    [SerializeField] private AudioMixer mezclador;

    private bool musicaActiva = true;
    private bool sfxActivo = true;
    private bool enPausa = false;

    public void AlternarPausa()
    {
        enPausa = !enPausa;
        AlPausear();
    }
    public void AlPausear()
    {
        mezclador.SetFloat("VolumenSFX", enPausa ? -20f : 0);
        mezclador.SetFloat("VolumenMusica", enPausa ? -20f : 0);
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
        mezclador.SetFloat("VolumenMusica", musicaActiva ? 0f : -80f);
    }

    private void ActualizarSFX()
    {
        mezclador.SetFloat("VolumenSFX", sfxActivo ? 0f : -80f);
    }
}
