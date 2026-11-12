using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
public class PortaComandas : InventarioConColocaciones
{
    [SerializeField] private Transform casillaEspecial;
    private void OnEnable() //TEMPORAL
    {
        ArrastrarYSoltar.OnHaCaidoEnCasillaEspecial += IntercambiarPorCasillaEspecial;
    }

    private void OnDisable() //TEMPORAL
    {
        ArrastrarYSoltar.OnHaCaidoEnCasillaEspecial -= IntercambiarPorCasillaEspecial;
    }
    protected override void Colocar(Transform objeto, Transform transform)
    {
        if (AnadirACasillaEspecial())
        {
            objeto.SetParent(casillaEspecial,false);
        }

        else
        {
            objeto.SetParent(transform,false);
        }
        objeto.localPosition = Vector3.zero;
    }
    private bool AnadirACasillaEspecial()
    {
        if (casillaEspecial.childCount == 0)
        {
            return true;
        }

        return false;
    }
    public bool EsTicketActivo(Ticket ticket)
    {
        return ticket != null &&
               casillaEspecial != null &&
               ticket.transform.parent == casillaEspecial;
    }
    void IntercambiarPorCasillaEspecial(Transform ticket, Transform padreOriginal)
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

        GameManager.Instancia.VerificarContinuar(GameManager.AccionEsperada.CambiarEntreTikets);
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
