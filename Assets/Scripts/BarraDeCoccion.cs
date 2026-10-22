using UnityEngine;
using UnityEngine.UI;

public class BarraDeCoccion : MonoBehaviour
{
    [SerializeField] private Slider sliderCoccion;

    public void ReiniciarProgreso()
    {
        sliderCoccion.value = 0f;
    }

    public void ActualizarProgreso(float tiempoTranscurrido, float tiempoTotal)
    {
        if (tiempoTotal <= 0f)
        {
            sliderCoccion.value = 1f;
            return;
        }

        sliderCoccion.value = Mathf.Clamp01(tiempoTranscurrido / tiempoTotal);
    }
}