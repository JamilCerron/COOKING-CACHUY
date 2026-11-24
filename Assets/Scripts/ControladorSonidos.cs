using UnityEngine;

public class ReproductorSFX : MonoBehaviour
{
    [Header("Componentes")]
    [SerializeField] private AudioSource fuenteSFX;
    
    [Tooltip("Caso exclusivo: Boton que no es afectado por bajar volumen al alternar SFX")]
    [SerializeField] private AudioSource fuenteBotonSFX;
    
    [SerializeField] private AudioSource fuenteLoop;

    //USEN ESTA FUNCIÓN PARA TODO TIPO DE SFX CORTOS, BOTONES, ETC.
    public void ReproducirSFX_Corto(AudioClip clip)
    {
        if (fuenteSFX == null || clip == null)
        {
            return;
        }
        fuenteSFX.PlayOneShot(clip);
    }
    public void ReproducirSFX_CasoExclusivo(AudioClip clip)
    {
        if (fuenteBotonSFX == null || clip == null) return;
        fuenteBotonSFX.PlayOneShot(clip);
    }
    public void ReproducirSFX_Loop(AudioClip clip)
    {
        if (fuenteLoop == null || clip == null)
        {
            return;
        }

        if (fuenteLoop.isPlaying && fuenteLoop.clip == clip)
        {
            return;
        }

        fuenteLoop.Stop();
        fuenteLoop.clip = clip;
        fuenteLoop.loop = true;
        fuenteLoop.Play();
    }

    public void DetenerLoop()
    {
        if (fuenteLoop == null)
        {
            return;
        }

        fuenteLoop.Stop();
        fuenteLoop.clip = null;
    }
}