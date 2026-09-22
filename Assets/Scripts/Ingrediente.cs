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
        Alverjitas_Partidas,
        Alverjitas_Verdes,
        Arroz,
        Ceviche,
        Ensalada,
        Menestron,
        Tequeños
    }
    public enum EstadoCorte
    {
        Entero,
        Cortado,
    }

    public enum EstadoCoccion
    {
        Crudo,
        Cocido_Frito,
        Quemado,
    }

    public ArrastrarYSoltar arrastrarYSoltar;
    [SerializeField] public TipoIngrediente tipoIngrediente;

    [SerializeField] public EstadoCorte estadoCorteActual = EstadoCorte.Entero;
    [SerializeField] public EstadoCoccion estadoCoccionActual = EstadoCoccion.Crudo;

    [SerializeField] private TextMeshProUGUI textoEnGameplay;

    private void Start()
    {
        arrastrarYSoltar = GetComponent<ArrastrarYSoltar>();
        
        if (textoEnGameplay != null)
        {
            textoEnGameplay.text = tipoIngrediente.ToString();
        }
    }

    public EstadoCorte ObtenerEstadoCorte()
    {
        return estadoCorteActual;
    }
    public EstadoCoccion ObtenerEstadoCoccion()
    {
        return estadoCoccionActual;
    }
    public void CambiarEstadoCorte(EstadoCorte nuevoEstado)
    {
        estadoCorteActual = nuevoEstado;
    }

    public void CambiarEstadoCoccion(EstadoCoccion nuevoEstado)
    {
        estadoCoccionActual = nuevoEstado;
    }

}
