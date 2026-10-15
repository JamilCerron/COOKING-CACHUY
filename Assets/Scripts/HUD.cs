using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    //DIALOGO CLIENTES
    [SerializeField] private List<TextMeshProUGUI> clientesTMP;

    //RECAUDACION
    [SerializeField] private TextMeshProUGUI recaudacionAcumuladaTMP;
    [SerializeField] private TextMeshProUGUI recaudacionDiariaTMP;

    //TEMPORIZADOR
    [SerializeField] private TextMeshProUGUI temporizadorTMP;
    [SerializeField] private SistemaTemporizadorDeJuego temporizadorLogica;

    public void PasarAEnJuego()
    {
        GameManager.Instancia.CambiarEstadoJuego(GameManager.EstadoJuego.EnJuego);
    }

    private void Update()
    {
        TemporizadorUI();
    }
    void TemporizadorUI()
    {
        float tiempo = Mathf.Ceil(temporizadorLogica.tiempoRestante);
        temporizadorTMP.text = $"TIEMPO RESTANTE: {tiempo.ToString()}";
    }
    private void ActualizarTexto(TextMeshProUGUI tmp, string texto)
    {
        if (tmp != null) tmp.text = texto;
    }

    // CLIENTES
    public void ActualizarUIClientes(int numeroDeMesa, string texto)  //EL CLIENTE ES EL QUE ENVIA EL TEXTO
    {
        ActualizarTexto(clientesTMP[numeroDeMesa - 1], texto);
    }
    public void ActualizarDialogosDeClientesDelNuevoNivel(List<TextMeshProUGUI> TMPClientesEnEscena)
    {
        clientesTMP = TMPClientesEnEscena;
        ActualizarDisponibilidadTodos();
    }
    void ActualizarDisponibilidadTodos()
    {
        Debug.Log("actualizando disponibilidad");
        foreach (TextMeshProUGUI dialogoCliente in clientesTMP)
        {
            dialogoCliente.text = $"Asiento\nDisponible";
        }
    }

    // RECAUDACIÓN
    public void ActualizarUIRecaudacionAcumulada(int cantidad)
    {
        ActualizarTexto(recaudacionAcumuladaTMP, $"GANANCIA: {cantidad}");
    }

    public void ActualizarUIRecaudacionDiaria(int cuota)
    {
        ActualizarTexto(recaudacionDiariaTMP, $"CUOTA DIARIA: {cuota}");
    }

    // TEMPORIZADOR
    public void ActualizarUITemporizador(string texto)
    {
        ActualizarTexto(temporizadorTMP, texto);
    }
}
