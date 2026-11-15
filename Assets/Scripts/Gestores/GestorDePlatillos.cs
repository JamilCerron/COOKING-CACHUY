using System;
using System.Collections.Generic;
using UnityEngine;

public class GestorDePlatillos : MonoBehaviour
{
    #region INSTANCIA

    public static GestorDePlatillos Instancia;

    #endregion

    #region REFERENCIAS

    [Header("ESTACIONES")]
    [SerializeField] private Mezclador mezclador;
    [SerializeField] private Emplatado emplatado;
    [SerializeField] private PortaComandas portaComandas;

    #endregion

    #region PLATILLOS Y ENTRADAS

    [Header("EMPLATADO")]
    public Platillo platilloEnEmplatado;
    public Entrada entradaEnEmplatado;

    private GameObject entradaFisicaEnEmplatado;

    [Header("OBJETOS EN MANO")]
    public Platillo platilloEnMano;
    public Entrada entradaEnMano;

    [Header("OBJETOS ACTIVOS")]
    public List<Platillo> platillosActivos = new List<Platillo>();
    public List<Entrada> entradasActivas = new List<Entrada>();

    #endregion

    #region EVENTOS - TUTORIAL

    public event Action OnMezclaAprobada;
    public event Action OnTiketAprobado;

    #endregion

    #region CICLO DE VIDA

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
    private void Start()
    {
        if (GameManager.Instancia != null)
            GameManager.Instancia.OnNivelCargado += ReiniciarPorNivel;
    }

    private void OnDestroy()
    {
        if (GameManager.Instancia != null)
            GameManager.Instancia.OnNivelCargado -= ReiniciarPorNivel;
    }

    private void ReiniciarPorNivel(ConfiguracionNivel nivel)
    {
        platillosActivos.Clear();
        entradasActivas.Clear();

        platilloEnEmplatado = null;
        entradaEnEmplatado = null;
        platilloEnMano = null;
        entradaEnMano = null;

        if (entradaFisicaEnEmplatado != null)
            Destroy(entradaFisicaEnEmplatado);
    }
    private void OnEnable()
    {
        if (mezclador != null)
        {
            mezclador.OnPlatilloPreparado += RecibirPlatilloPreparado;
            mezclador.OnMezclaAprobada += ReenviarMezclaAprobada;
        }
    }

    private void OnDisable()
    {
        if (mezclador != null)
        {
            mezclador.OnPlatilloPreparado -= RecibirPlatilloPreparado;
            mezclador.OnMezclaAprobada -= ReenviarMezclaAprobada;
        }
    }

    #endregion

    #region GESTIÓN DE PLATILLOS Y ENTRADAS

    public void AnadirPlatillo(Platillo platilloNuevo)
    {
        platillosActivos.Add(platilloNuevo);
    }

    public bool AnadirEntradaAEmplatado(GameObject objetoSoltado)
    {
        if (platilloEnEmplatado == null)
        {
            Debug.Log("No puedes poner una entrada si todavía no hay un plato principal aquí.");
            return false;
        }

        // Evita que una segunda entrada deje huérfana a la primera.
        if (entradaEnEmplatado != null)
        {
            Debug.Log("Ya hay una entrada en la bandeja.");
            return false;
        }

        Entrada entrada = objetoSoltado.GetComponent<Entrada>();
        if (entrada == null)
            return false;

        Ticket ticketActivo = portaComandas.TicketActivo;

        if (ticketActivo == null)
        {
            Debug.Log("Primero coloca un ticket en la casilla activa.");
            return false;
        }

        if (ticketActivo.idTicketEntrada == null ||
            ticketActivo.idTicketEntrada != entrada.idEntrada)
        {
            Debug.Log("Esta entrada no corresponde al ticket activo.");
            return false;
        }

        entradaFisicaEnEmplatado = objetoSoltado;
        entradaEnEmplatado = entrada;

        Debug.Log($"Añadiste {entradaEnEmplatado.entradaActual} como entrada al plato principal.");
        return true;
    }

    #endregion

    #region MEZCLADOR (eventos recibidos)

    // Solo el estado lógico. El plato físico lo crea Emplatado.
    private void RecibirPlatilloPreparado(Platillo platillo)
    {
        platilloEnEmplatado = platillo;
    }

    // Mantiene el evento original para que el tutorial no se rompa.
    private void ReenviarMezclaAprobada()
    {
        OnMezclaAprobada?.Invoke();
    }

    #endregion

    #region VALIDACIÓN DE TICKETS

    public void IntentarAprobarEmplatado(Ticket ticket)
    {
        if (portaComandas == null)
        {
            Debug.LogError("No se ha asignado PortaComandas en GestorDePlatillos.", this);
            return;
        }

        if (!portaComandas.EsTicketActivo(ticket))
        {
            Debug.Log("Solo el ticket de la casilla especial puede validar el pedido.");
            return;
        }

        if (platilloEnEmplatado != null && entradaEnEmplatado != null)
        {
            AprobarPlatilloConEntrada(ticket);
            return;
        }

        if (platilloEnEmplatado != null && entradaEnEmplatado == null)
        {
            AprobarPlatilloSinEntrada(ticket);
            return;
        }

        Debug.Log("No hay ningun platillo emplatado");
    }

    private void AprobarPlatilloConEntrada(Ticket ticket)
    {
        bool platilloCorrecto =
            platilloEnEmplatado.idPlatillo == ticket.idTicketPlatillo;

        bool entradaCorrecta =
            entradaEnEmplatado.idEntrada == ticket.idTicketEntrada;

        if (platilloCorrecto && entradaCorrecta)
        {
            portaComandas.EliminarTicket(ticket);

            platilloEnMano = platilloEnEmplatado;
            entradaEnMano = entradaEnEmplatado;

            platilloEnEmplatado = null;
            entradaEnEmplatado = null;

            emplatado.VaciarPlato();
            Destroy(entradaFisicaEnEmplatado);
        }
        else
        {
            Debug.Log("El ticket no corresponde al platillo o entrada emplatada.");
            Destroy(entradaFisicaEnEmplatado);
        }
    }

    private void AprobarPlatilloSinEntrada(Ticket ticket)
    {
        bool platilloCorrecto =
            platilloEnEmplatado.idPlatillo == ticket.idTicketPlatillo;

        bool ticketSinEntrada = ticket.idTicketEntrada == null;

        if (platilloCorrecto && ticketSinEntrada)
        {
            portaComandas.EliminarTicket(ticket);

            platilloEnMano = platilloEnEmplatado;
            platilloEnEmplatado = null;

            emplatado.VaciarPlato();

            OnTiketAprobado?.Invoke();
        }
        else
        {
            Debug.Log("El ticket no corresponde al platillo emplatado o TE FALTA COLOCAR LA ENTRADA que exige el ticket.");
        }
    }

    #endregion
}