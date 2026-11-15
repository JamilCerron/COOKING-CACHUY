using System;
using UnityEngine;

[Serializable]
public class ConfiguracionNivel
{
    public string nombre = "Nivel";

    [Header("TIEMPO")]
    public float tiempoDelNivel = 300f;

    [Header("RECAUDACIÓN")]
    public int cuotaDiaria = 50;

    [Header("CLIENTES")]
    public GameObject prefabCliente;
}