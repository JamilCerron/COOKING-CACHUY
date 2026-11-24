using UnityEngine;
using UnityEngine.UI;

public class EstadoVisualBoton : MonoBehaviour
{
    [SerializeField] private Image imagenBoton;
    [SerializeField] private Color colorOscuro = new Color(0.6f, 0.6f, 0.6f);

    private Color colorOriginal;
    private bool seleccionado = false;

    private void Awake()
    {
        colorOriginal = imagenBoton.color;
    }

    public void AlternarSeleccion()
    {
        seleccionado = !seleccionado;

        imagenBoton.color = seleccionado ? colorOscuro : colorOriginal;
    }
}
