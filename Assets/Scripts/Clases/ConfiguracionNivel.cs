using System;
using UnityEngine;

[Serializable]
public class ConfiguracionNivel
{
    public string nombre = "Nivel";

    [Header("TIEMPO")]
    [Tooltip("Duración del día en segundos. 120 = 2 minutos.")]
    public float tiempoDelNivel = 300f;

    [Header("RECAUDACIÓN")]
    public int cuotaDiaria = 50;

    [Header("CLIENTES")]
    public GameObject prefabCliente;

    [Tooltip("Segundos que el cliente espera su comida después de pedir. 0 = usar el del prefab del cliente.")]
    public float esperaComida = 0f;

    [Tooltip("Segundos que el cliente espera sentado a que le tomen el pedido. 0 = usar el de PacienciaClientes.")]
    public float esperaParaPedir = 0f;
}