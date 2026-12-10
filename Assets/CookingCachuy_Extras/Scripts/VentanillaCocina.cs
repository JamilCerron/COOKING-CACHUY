using UnityEngine;
using UnityEngine.EventSystems;

public class VentanillaCocina : MonoBehaviour, IPointerClickHandler
{
    public VentanillaPase ventanilla;

    [Header("Audio")]
    private ReproductorSFX reproductor;
    private AudioClip clip_TocarVentanilla;

    public void ConfigurarAudio(ReproductorSFX nuevoReproductor, AudioClip nuevoClip)
    {
        reproductor = nuevoReproductor;
        clip_TocarVentanilla = nuevoClip;
    }

    public void OnPointerClick(PointerEventData e)
    {
        if (e.dragging || ventanilla == null) return;

        if (reproductor != null && clip_TocarVentanilla != null)
            reproductor.ReproducirSFX_Corto(clip_TocarVentanilla);

        ventanilla.ClickCocina();
    }
}
