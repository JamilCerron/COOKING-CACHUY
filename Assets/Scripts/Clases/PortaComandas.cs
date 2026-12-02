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

    [Header("AUDIO")]
    [SerializeField] private ReproductorSFX reproductor;
    [SerializeField] private AudioClip clip_moverTicket;
    #endregion

    #region CICLO DE VIDA

    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }
        Instancia = this;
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

    public override bool EvaluarAnadir(Transform objeto)
    {
        // Si la casilla especial está libre, el ticket entra ahí aunque los demás puntos estén llenos
        if (casillaEspecial != null && casillaEspecial.childCount == 0)
        {
            elementosAlmacenados.RemoveAll(e => e == null);

            Anadir(objeto);
            Colocar(objeto, casillaEspecial);
            NotificarAnadido(objeto);
            return true;
        }

        return base.EvaluarAnadir(objeto);
    }

    protected override void Colocar(Transform objeto, Transform transform)
    {
        if (AnadirACasillaEspecial())
        {
            //ReproducirSonidoMoverTicket();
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
        ReproducirSonidoMoverTicket();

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
    public void ReproducirSonidoMoverTicket()
    {
        if (reproductor != null && clip_moverTicket != null)
            reproductor.ReproducirSFX_Corto(clip_moverTicket);
    }
    #endregion

    #region MOVIMIENTO ENTRE ESTACIONES

    public void MoverACorte() => transform.position = posicionesPortacomanda[0].position;
    public void MoverACoccion() => transform.position = posicionesPortacomanda[1].position;
    public void MoverAEmplatado() => transform.position = posicionesPortacomanda[2].position;

    #endregion

    #region GESTIÓN DE TICKETS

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

    // Borra TODOS los tickets de esa mesa (por si hubiera duplicados)
    public void EliminarTicket(int mesaAsignada)
    {
        List<Ticket> aEliminar = ObtenerTickets()
            .Where(t => t.mesaAsignada == mesaAsignada)
            .ToList();

        foreach (Ticket ticket in aEliminar)
            EliminarTicket(ticket);
    }

    public void VaciarPortacomandas() => VaciarYDestruir();

    public override void VaciarYDestruir()
    {
        base.VaciarYDestruir();

        if (casillaEspecial != null)
        {
            for (int i = casillaEspecial.childCount - 1; i >= 0; i--)
            {
                Transform hijo = casillaEspecial.GetChild(i);
                hijo.SetParent(null);
                Destroy(hijo.gameObject);
            }
        }
    }

    #endregion
}