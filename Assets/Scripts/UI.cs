using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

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

    //DIALOGO CLIENTES
    [SerializeField] private List<TextMeshProUGUI> listaUIDialogoClientes;


    //RECAUDACION
    [SerializeField] private TextMeshProUGUI recaudacionAcumuladaTMP;

    [SerializeField] private TextMeshProUGUI recaudacionDiariaTMP;

    //PANELES
    [SerializeField] private List <GameObject> listaPanelesVD;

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
        temporizadorTMP.text = $"Tiempo Restante: {tiempo.ToString()}";
    }

    public void ActivarPanelVD(int numero)
    {
        listaPanelesVD[numero].SetActive(true);
    }

    public void DesactivarPanelVD(int numero)
    {
        listaPanelesVD[numero].SetActive(false);
    }

    
    public void ActualizarRecaudacionAcumulada(int recaudacionAcumulada)
    {
        recaudacionAcumuladaTMP.text = $"Ganancia: {recaudacionAcumulada}";
    }

    public void ActualizarCuotaDiaria(int cuotaDiaria)
    {
        Debug.Log("Actualizando cuota diaria en UI: " + cuotaDiaria);
        recaudacionDiariaTMP.text = $"Cuota Diaria: {cuotaDiaria}";
    }

    public void ActualizarDialogosDeClientesDelNuevoNivel(List<TextMeshProUGUI> TMPClientesEnEscena)
    {
        listaUIDialogoClientes = TMPClientesEnEscena;
        ActualizarDisponibilidadTodos();
    }

    //private void Start()
    //{
    //    ActualizarDisponibilidadTodos();
         
    //}
    public void ActualizarUIPedidosClientes(Platillos nuevoPlatillo, Entrada entrada, int numeroAsiento)
    {
        if(entrada==null)
        {
            listaUIDialogoClientes[numeroAsiento - 1].text = $"{nuevoPlatillo.nombre}\nS/{nuevoPlatillo.precio}";
        }

        else
        {
            listaUIDialogoClientes[numeroAsiento - 1].text = $"{nuevoPlatillo.nombre}\ncon {entrada.entradaActual}\nS/{nuevoPlatillo.precio}";
        }
    }

    void ActualizarDisponibilidadTodos()
    {
        Debug.Log("actualizando disponibilidad");
        foreach (TextMeshProUGUI dialogoCliente in listaUIDialogoClientes)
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
