using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class RequisitoIngrediente
{
    public Ingrediente.TipoIngrediente tipoIngredienteRequerido; 
    //public Ingrediente.EstadoCorte estadoCorteRequerido;
    //public Ingrediente.EstadoCoccion estadoCoccionRequerido;
}

[CreateAssetMenu(fileName = "NuevoPlatillo", menuName = "ScriptableObjects/NuevoPlatillo")]
public class Platillos : ScriptableObject
{
    public int idPlatillo;
    public string nombre;
    public float precio;
    public List<RequisitoIngrediente> listaIngredientesNecesarios;
    public GameObject prefabPlatilloVisual;
}
