using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PortaComandas : InventarioConColocaciones
{
    public static PortaComandas Instancia;


    #region REFERENCIAS

    [SerializeField] private Transform casillaEspecial;

    [Header("POSICIONES DEL PORTACOMANDAS POR ESTACIÓN")]
    [SerializeField] private List<Transform> posicionesPortacomanda = new List<Transform>();
    public Ticket TicketActivo =>
    casillaEspecial != null && casillaEspecial.childCount > 0
        ? casillaEspecial.GetChild(0).GetComponent<Ticket>()
        : null;

    #endregion

    #region CICLO DE VIDA

    private void Awake()
    {
        if (Instancia == null)
            Instancia = this;
        else
            Destroy(gameObject);
    }

    private void OnEnable()
    {
        ArrastrarYSoltar.OnHaCaidoEnCasillaEspecial += IntercambiarPorCasillaEspecial;
    }

    private void OnDisable()
    {
        ArrastrarYSoltar.OnHaCaidoEnCasillaEspecial -= IntercambiarPorCasillaEspecial;
    }

    #endregion

    #region COLOCACIÓN

    protected override void Colocar(Transform objeto, Transform transform)
    {
        if (AnadirACasillaEspecial())
        {
            objeto.SetParent(casillaEspecial, false);
        }
        else
        {
            objeto.SetParent(transform, false);
        }

        objeto.localPosition = Vector3.zero;
    }

    private bool AnadirACasillaEspecial()
    {
        return casillaEspecial.childCount == 0;
    }

    public bool EsTicketActivo(Ticket ticket)
    {
        return ticket != null &&
               casillaEspecial != null &&
               ticket.transform.parent == casillaEspecial;
    }

    private void IntercambiarPorCasillaEspecial(Transform ticket, Transform padreOriginal)
    {
        if (casillaEspecial.childCount == 0)
        {
            ticket.SetParent(casillaEspecial, false);
            ticket.localPosition = Vector3.zero;
            return;
        }

        Transform ticketEspecial = casillaEspecial.GetChild(0);

        ticketEspecial.SetParent(padreOriginal, false);
        ticketEspecial.localPosition = Vector3.zero;

        ticket.SetParent(casillaEspecial, false);
        ticket.localPosition = Vector3.zero;

        TutorialManager.Instancia.VerificarContinuar(TutorialManager.AccionEsperada.CambiarEntreTikets);
    }

    #endregion

    #region MOVIMIENTO ENTRE ESTACIONES

    public void MoverACorte() => transform.position = posicionesPortacomanda[0].position;
    public void MoverACoccion() => transform.position = posicionesPortacomanda[1].position;
    public void MoverAEmplatado() => transform.position = posicionesPortacomanda[2].position;

    #endregion

    #region GESTIÓN DE TICKETS

    // Reemplaza la lista "tickets" del GestorInventario.
    public IEnumerable<Ticket> ObtenerTickets()
    {
        foreach (Transform elemento in ElementosAlmacenados)
        {
            if (elemento == null)
                continue;

            Ticket ticket = elemento.GetComponent<Ticket>();

            if (ticket != null)
                yield return ticket;
        }
    }

    public void EliminarTicket(Ticket ticketAEliminar)
    {
        if (ticketAEliminar == null)
            return;

        if (!ElementosAlmacenados.Contains(ticketAEliminar.transform))
            return;

        RetirarElemento(ticketAEliminar.transform);
        Destroy(ticketAEliminar.gameObject);
    }

    public void EliminarTicket(int mesaAsignada)
    {
        foreach (Ticket ticket in ObtenerTickets())
        {
            if (ticket.mesaAsignada == mesaAsignada)
            {
                EliminarTicket(ticket);
                break;
            }
        }
    }

    public void VaciarPortacomandas() => VaciarYDestruir();
    #endregion
}