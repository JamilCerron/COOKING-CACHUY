
using UnityEngine;

public class ReproductorSFX : MonoBehaviour
{
    [Header("Gameplay")]
    [SerializeField] private AudioSource fuenteSFX_Corto;

    [Header("Loops")]
    [SerializeField] private AudioSource fuenteLoop_Olla;
    [SerializeField] private AudioSource fuenteLoop_Sarten;

    [Header("UI")]
    [SerializeField] private AudioSource fuenteSFX_UI;

    [Header("BOTON SFX")]
    [Tooltip("Caso exclusivo: Botón que no es afectado por bajar volumen al alternar SFX")]
    [SerializeField] private AudioSource fuenteExclusiva;


    // GAMEPLAY
    public void ReproducirSFX_Corto(AudioClip clip)
    {
        if (fuenteSFX_Corto == null || clip == null)
            return;

        fuenteSFX_Corto.PlayOneShot(clip);
    }


    // LOOPS
    public void ReproducirLoop_Sarten(AudioClip clip)
    {
        if (fuenteLoop_Sarten == null || clip == null)
            return;

        if (fuenteLoop_Sarten.clip == clip && fuenteLoop_Sarten.isPlaying)
            return;

        fuenteLoop_Sarten.clip = clip;
        fuenteLoop_Sarten.loop = true;
        fuenteLoop_Sarten.Play();
    }

    public void DetenerLoop_Sarten()
    {
        fuenteLoop_Sarten.Stop();
        fuenteLoop_Sarten.clip = null;
    }

    public void ReproducirLoop_Olla(AudioClip clip)
    {
        if (fuenteLoop_Olla == null || clip == null)
            return;

        if (fuenteLoop_Olla.clip == clip && fuenteLoop_Olla.isPlaying)
            return;

        fuenteLoop_Olla.clip = clip;
        fuenteLoop_Olla.loop = true;
        fuenteLoop_Olla.Play();
    }

    public void DetenerLoop_Olla()
    {
        fuenteLoop_Olla.Stop();
        fuenteLoop_Olla.clip = null;
    }


    // UI
    public void ReproducirSFX_UI(AudioClip clip)
    {
        if (fuenteSFX_UI == null || clip == null)
            return;

        fuenteSFX_UI.PlayOneShot(clip);
    }


    // FUENTE EXCLUSIVA
    public void ReproducirSFX_CasoExclusivo(AudioClip clip)
    {
        if (fuenteExclusiva == null || clip == null)
            return;

        fuenteExclusiva.PlayOneShot(clip);
    }
}
