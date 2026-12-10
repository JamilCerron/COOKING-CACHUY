using System;
using System.Collections.Generic;
using System.Linq;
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
        {
            GameManager.Instancia.OnNivelCargado += ReiniciarPorNivel;
            GameManager.Instancia.OnLimpiarPartida += VaciarAlReiniciar;
        }
    }

    private void OnDestroy()
    {
        if (GameManager.Instancia != null)
        {
            GameManager.Instancia.OnNivelCargado -= ReiniciarPorNivel;
            GameManager.Instancia.OnLimpiarPartida -= VaciarAlReiniciar;
        }
    }

    private void VaciarAlReiniciar() => ReiniciarPorNivel(null);

    private void ReiniciarPorNivel(ConfiguracionNivel nivel)
    {
        platillosActivos.Clear();
        entradasActivas.Clear();

        platilloEnEmplatado = null;
        entradaEnEmplatado = null;
        platilloEnMano = null;
        entradaEnMano = null;

        DescartarEntradaEnEmplatado();

        if (emplatado != null)
            emplatado.VaciarPlato();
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

    public void AnadirEntrada(Entrada entradaNueva)
    {
        entradasActivas.Add(entradaNueva);
    }

    // Se llama cuando un cliente se va (sin pedido entregado o tras recibirlo).
    // Si ya nadie pide lo que hay en el emplatado, se descarta.
    public void LiberarPedido(Platillo platillo, Entrada entrada)
    {
        if (platillo != null)
            platillosActivos.Remove(platillo);

        if (entrada != null)
            entradasActivas.Remove(entrada);

        // ¿Sigue alguien pidiendo el plato que está en el emplatado?
        if (platilloEnEmplatado != null &&
            !platillosActivos.Any(p => p != null && p.idPlatillo == platilloEnEmplatado.idPlatillo))
        {
            platilloEnEmplatado = null;

            if (emplatado != null)
                emplatado.VaciarPlato();

            DescartarEntradaEnEmplatado();
            return;
        }

        // El plato sigue siendo necesario, pero quizá la entrada ya no
        if (entradaEnEmplatado != null &&
            !entradasActivas.Any(e => e != null && e.idEntrada == entradaEnEmplatado.idEntrada))
        {
            DescartarEntradaEnEmplatado();
        }
    }

    private void DescartarEntradaEnEmplatado()
    {
        if (entradaFisicaEnEmplatado != null)
            Destroy(entradaFisicaEnEmplatado);

        entradaFisicaEnEmplatado = null;
        entradaEnEmplatado = null;
    }

    public bool AnadirEntradaAEmplatado(GameObject objetoSoltado)
    {
        // Evita que una segunda entrada deje huérfana a la primera.
        if (entradaEnEmplatado != null)
        {
            Debug.Log("Ya hay una entrada en la bandeja.");
            return false;
        }

        Entrada entrada = objetoSoltado.GetComponent<Entrada>();
        if (entrada == null)
            return false;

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
        if (VentanillaPase.Activa)
            return;

        if (portaComandas == null)
        {
            Debug.LogError("No se ha asignado PortaComandas en GestorDePlatillos.", this);
            return;
        }

        if (!portaComandas.EsTicketActivo(ticket))
        {
            Debug.Log("Solo el ticket de la casilla especial puede validar el pedido.");
            Avisar(ticket, "Usa el ticket de la casilla activa");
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
        Avisar(ticket, "Falta el plato principal", false);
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

            if (entradaFisicaEnEmplatado != null)
                Destroy(entradaFisicaEnEmplatado);
            entradaFisicaEnEmplatado = null;
        }
        else
        {
            Debug.Log("El ticket no corresponde al platillo o entrada emplatada.");
            if (!platilloCorrecto) Avisar(ticket, "El plato no es el del ticket");
            else if (ticket.idTicketEntrada == null) Avisar(ticket, "Este pedido no lleva entrada");
            else Avisar(ticket, "La entrada no es la del ticket");
            DescartarEntradaEnEmplatado();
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
            Avisar(ticket, !platilloCorrecto ? "El plato no es el del ticket" : "Falta la entrada");
        }
    }

    public GameObject EntradaFisica => entradaFisicaEnEmplatado;

    public void DespacharBandeja()
    {
        platilloEnEmplatado = null;

        if (entradaFisicaEnEmplatado != null)
            Destroy(entradaFisicaEnEmplatado);
        entradaFisicaEnEmplatado = null;
        entradaEnEmplatado = null;

        if (emplatado != null)
            emplatado.VaciarPlato();
    }

    private void Avisar(Ticket ticket, string texto, bool soloEnTutorial = true)
    {
        bool enTutorial = TutorialManager.Instancia != null && TutorialManager.Instancia.enTutorial;
        if (soloEnTutorial && !enTutorial) return;

        Vector3 posicion = ticket != null ? ticket.transform.position + Vector3.up : transform.position;
        AvisoFlotante.Mostrar(texto, posicion, new Color(0.9f, 0.2f, 0.2f));
    }

    #endregion
}