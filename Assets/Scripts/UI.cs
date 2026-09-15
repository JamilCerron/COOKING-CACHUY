using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UI : MonoBehaviour
{
    public static UI Instancia;
    private void Awake()
    {
        if (Instancia == null)
        {
            Instancia = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    [SerializeField] private List<TextMeshProUGUI> listaUIDialogoClientes;

    private void Start()
    {
        ActualizarDisponibilidadTodos();
         
    }
    public void ActualizarUIPedidosClientes(Platillos nuevoPlatillo, int numeroAsiento)
    {
        listaUIDialogoClientes[numeroAsiento - 1].text = $"{nuevoPlatillo.nombre}\nS/{nuevoPlatillo.precio}";
    }

    void ActualizarDisponibilidadTodos()
    {
        foreach (var dialogoCliente in listaUIDialogoClientes)
        {
            dialogoCliente.text = $"Asiento\nDisponible";
        }

    }

    public void ActualizarDisponibilidadIndividual(int numeroDeMesa)
    {
        listaUIDialogoClientes[numeroDeMesa - 1].text = $"Asiento\nDisponible";
    }
    public void ActualizarUIListoParaPedir(int numeroDeMesa)
    {
        listaUIDialogoClientes[numeroDeMesa - 1].text = "¡Listo para\npedir!";
    }

}
