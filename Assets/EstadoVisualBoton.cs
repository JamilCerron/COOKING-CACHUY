using UnityEngine;
using UnityEngine.UI;

public class EstadoVisualBoton : MonoBehaviour
{
    [SerializeField] private Image imagenBoton;
    [SerializeField] private Color colorOscuro = new Color(0.6f, 0.6f, 0.6f);

    private Color colorOriginal;
    private bool colorCapturado;

    public void EstablecerActivo(bool activo)
    {
        if (!colorCapturado)
        {
            colorOriginal = imagenBoton.color;
            colorCapturado = true;
        }
        imagenBoton.color = activo ? colorOriginal : colorOscuro;
    }
}