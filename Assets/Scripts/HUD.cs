using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    //DIALOGO CLIENTES
    [SerializeField] private List<TextMesh> mesasTM;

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
    private void ActualizarTexto(TextMesh tm, string texto)
    {
        if (tm != null) tm.text = texto;
    }

    // CLIENTES
    public void ActualizarUIClientes(int numeroDeMesa, string texto)  //EL CLIENTE ES EL QUE ENVIA EL TEXTO
    {
        ActualizarTexto(mesasTM[numeroDeMesa - 1], texto);
    }
    public void ActualizarDialogosDeClientesDelNuevoNivel(List<TextMesh> TMClientesEnEscena)
    {
        mesasTM = TMClientesEnEscena;
        ActualizarDisponibilidadTodos();
    }
    void ActualizarDisponibilidadTodos()
    {
        Debug.Log("actualizando disponibilidad");
        foreach (TextMesh dialogoCliente in mesasTM)
        {
            dialogoCliente.text = $"Mesa\nvacía";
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
