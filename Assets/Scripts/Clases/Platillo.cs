using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]
public class PreparacionRequerida
{
    public Ingrediente.TipoIngrediente ingredienteRequerido;
    public Ingrediente.Estado estadoRequerido;
}

[CreateAssetMenu(fileName = "NuevoPlatillo", menuName = "ScriptableObjects/NuevoPlatillo")]
public class Platillo : ScriptableObject
{
    public int idPlatillo;
    public float precio;
    public List<PreparacionRequerida> receta;
    public GameObject prefabPlatilloVisual;
}
