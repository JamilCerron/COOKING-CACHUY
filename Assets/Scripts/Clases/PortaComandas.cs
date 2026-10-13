using System;
using System.Collections.Generic;
using UnityEngine;
public class PortaComandas : Inventario<Pedido>
{
    [SerializeField] private Transform casillaEspecial;
    [SerializeField] private Ticket prefabTicket;

    private void OnEnable() //TEMPORAL
    {
        ArrastrarYSoltar.OnHaCaidoEnCasillaEspecial += IntercambiarPorCasillaEspecial;
    }

    private void OnDisable() //TEMPORAL
    {
        ArrastrarYSoltar.OnHaCaidoEnCasillaEspecial -= IntercambiarPorCasillaEspecial;
    }
    protected override void AnadirAInventario(Pedido pedido, Transform posicion)
    {
        Ticket nuevoTicket = null;
        if (AnadirACasillaEspecial())
        {
            nuevoTicket = Instantiate(prefabTicket, casillaEspecial);
        }

        else
        {
            nuevoTicket = Instantiate(prefabTicket, posicion);
        }
        nuevoTicket.transform.localPosition = Vector3.zero;
        nuevoTicket.Inicializar(pedido.IdPlatillo, pedido.IdEntrada, pedido.NumeroMesa);

        //TEMPORAL 
        GestorInventario.Instancia.listaDeTickectsActivos.Add(nuevoTicket);

    }

    bool AnadirACasillaEspecial()
    {
        if (casillaEspecial.childCount == 0)
        {
            return true;
        }

        return false;
    }

    void IntercambiarPorCasillaEspecial(Transform ticket, Transform padreOriginal)
    {
        if (casillaEspecial.childCount == 0)
        {
            ticket.SetParent(casillaEspecial);
            ticket.localPosition = Vector3.zero;
            return;
        }

        Transform ticketEspecial = casillaEspecial.GetChild(0);

        ticketEspecial.SetParent(padreOriginal,false);
        ticketEspecial.localPosition = Vector3.zero;

        ticket.SetParent(casillaEspecial,false);
        ticket.localPosition = Vector3.zero;
    }
    //public void AñadirTickectActivo(int idPlatillo, int idEntrada, int mesaAsignada)
    //{
    //    foreach (Tickect ticket in listaDeTickectsTotales)
    //    {
    //        if (ticket.idTicketPlatillo == idPlatillo)
    //        {
    //            foreach (Transform posicion in posicionesInventarioTicket)
    //            {
    //                if (posicion.childCount == 0)
    //                {
    //                    Tickect nuevoTicket = Instantiate(ticket, posicion);

    //                    nuevoTicket.transform.localPosition = Vector3.zero;
    //                    nuevoTicket.idTicketEntrada = idEntrada;
    //                    nuevoTicket.mesaAsignada = mesaAsignada;
    //                    listaDeTickectsActivos.Add(nuevoTicket);

    //                    return;
    //                }
    //            }
    //        }

    //        else
    //        {
    //            Debug.Log("No se encontró un ticket con el idPlatillo: " + idPlatillo);
    //        }
    //    }
    //}

    //public void EliminarTickectActivo(Ticket ticketAEliminar)
    //{
    //    if (listaDeTickectsActivos.Contains(ticketAEliminar))
    //    {
    //        listaDeTickectsActivos.Remove(ticketAEliminar);
    //        Destroy(ticketAEliminar.gameObject);
    //    }
    //}

    //public void EliminarTickectActivo(int mesaAsignada)
    //{
    //    foreach (Tickect ticket in listaDeTickectsActivos)
    //    {
    //        if (ticket.mesaAsignada == mesaAsignada)
    //        {
    //            listaDeTickectsActivos.Remove(ticket);
    //            Destroy(ticket.gameObject);
    //            break;
    //        }
    //    }
    //}
}
