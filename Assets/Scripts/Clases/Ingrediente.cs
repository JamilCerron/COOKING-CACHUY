using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class Ingrediente : MonoBehaviour
{
    public enum TipoIngrediente
    {
        Papa,
        Camote,
        Cebolla,
        Tomate,
        Carne,
        Pollo,
        Higado,  
        Arverja,
        Arroz,
    }
    public enum Estado
    {
        Entero,
        Cortado,
        Crudo,
        Cocido,
        Frito,
        Quemado
    }

    [SerializeField] public TipoIngrediente tipoIngrediente;
    [SerializeField] public Estado estadoActual = Estado.Entero;

    [SerializeField] private TextMeshProUGUI textoEnGameplay;

    //NUEVAS VARIABLES PARA TIEMPO DE COCINADO Y QUEMADO
    [SerializeField] private float tiempoParaCocinarse;
    [SerializeField] private float tiempoParaQuemarse;
    public float TiempoParaCocinarse => tiempoParaCocinarse;
    public float TiempoParaQuemarse => tiempoParaQuemarse; 

    private void Start()
    {        
        if (textoEnGameplay != null)
        {
            textoEnGameplay.text = tipoIngrediente.ToString();
        }
    }
    public Estado ObtenerEstado()
    {
        return estadoActual;
    }
    public void CambiarEstado(Estado nuevoEstado)
    {
        estadoActual = nuevoEstado;
    }


}
