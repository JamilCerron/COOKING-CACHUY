using TMPro;
using UnityEngine;
using System;
using UnityEngine.UIElements;
public class Ticket : MonoBehaviour
{
    public int idTicketPlatillo;
    public int? idTicketEntrada;
    public int mesaAsignada;

    [SerializeField] private TextMeshProUGUI textTMP;

    public void Inicializar(int idPlatillo, int? idEntrada, int mesaAsignada)
    {
        this.idTicketPlatillo = idPlatillo;
        this.idTicketEntrada = idEntrada;
        this.mesaAsignada = mesaAsignada;

        AsignarTMP();
    }

    void AsignarTMP()
    {
        string platillo = idTicketPlatillo switch
        {
            1 => "Carne 🍲\nPapa 🍲\nCamote 🍲\nArroz 🍲",
            2 => "Pollo 🍲\nPapa 🍲\nCamote 🍲\nArroz 🍲",
            3 => "Hígado 🍳\nPapa 🍲\nArroz 🍲",
            4 => "Pollo 🍳\nPapa 🍲\nArroz 🍲",
            5 => "Carne 🍳\nPapa 🍳\nCebolla 🍳\nTomate 🍳\nArroz 🍲",
            6 => "Pollo 🍳\nPapa 🍳\nArroz 🍲",
            7 => "Carne 🍲\nPapa 🍲\nArvejita 🍲\nArroz 🍲",
            8 => "Pollo 🍲\nPapa 🍲\nArvejita 🍲\nArroz 🍲",
            _ => "Platillo desconocido"
        };

        string entrada = idTicketEntrada switch
        {
            1 => "Ceviche",
            2 => "Ensalada",
            3 => "Menestrón",
            4 => "Tequeños",
            _ => ""
        };

        textTMP.text = string.IsNullOrEmpty(entrada)
            ? platillo
            : $"{platillo}\n{entrada}";
    }
}
