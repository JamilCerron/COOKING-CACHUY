using UnityEngine;

public class ReproductorSFX : MonoBehaviour
{
    [Header("Gameplay")]
    [SerializeField] private AudioSource fuenteSFX_Corto;
    [SerializeField] private AudioSource fuenteSFX_Loop;

    [Header("UI")]
    [SerializeField] private AudioSource fuenteSFX_UI;

    [Header("BOTON SFX")]
    [Tooltip("Caso exclusivo: Boton que no es afectado por bajar volumen al alternar SFX")]
    [SerializeField] private AudioSource fuenteExclusiva;


    //GAMEPLAY
    public void ReproducirSFX_Corto(AudioClip clip)
    {
        if (fuenteSFX_Corto == null || clip == null)
        {
            return;
        }
        fuenteSFX_Corto.PlayOneShot(clip);
    }
    public void ReproducirSFX_Loop(AudioClip clip)
    {
        if (fuenteSFX_Loop == null || clip == null)
        {
            return;
        }

        if (fuenteSFX_Loop.isPlaying && fuenteSFX_Loop.clip == clip)
        {
            return;
        }

        fuenteSFX_Loop.Stop();
        fuenteSFX_Loop.clip = clip;
        fuenteSFX_Loop.loop = true;
        fuenteSFX_Loop.Play();
    }
    public void DetenerLoop()
    {
        if (fuenteSFX_Loop == null)
        {
            return;
        }

        fuenteSFX_Loop.Stop();
        fuenteSFX_Loop.clip = null;
    }

    //UI
    public void ReproducirSFX_UI(AudioClip clip)
    {
        if (fuenteSFX_UI == null || clip == null)
        {
            return;
        }
        fuenteSFX_UI.PlayOneShot(clip);
    }

    //FUENTE EXCLUSIVA
    public void ReproducirSFX_CasoExclusivo(AudioClip clip)
    {
        if (fuenteExclusiva == null || clip == null) return;
        fuenteExclusiva.PlayOneShot(clip);
    }
}