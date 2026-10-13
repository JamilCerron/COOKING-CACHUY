using UnityEngine;
using System.Collections.Generic;

public class GestorInventario : MonoBehaviour
{
    public static GestorInventario Instancia;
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

    public Transform inventarioRejilla;

    public List<Transform> posicionesInventarioTotalRejilla = new List<Transform>();
    //public List<Transform> posicionesInventarioRejilla = new List<Transform>();

    public List<Transform> posicionesInventarioCorte = new List<Transform>();
    public List<Transform> posicionesInventarioOlla_Sarten = new List<Transform>();
    public List<Transform> posicionesInventarioEnsamblado = new List<Transform>();

    public List<Ticket> listaDeTickectsTotales = new List<Ticket>();
    public List<Ticket> listaDeTickectsActivos = new List<Ticket>();

    public Transform inventarioTicket;
    public List<Transform> posicionesInventarioTotalTicket = new List<Transform>();
    public List<Transform> posicionesInventarioTicket = new List<Transform>();

    //PARA INGREDIENTES EN BANDEJA
    public void ReponerIngredienteInfinito(GameObject ingredienteUsado, Transform padreOriginal)
    {
        if (padreOriginal == null) return;

        if (posicionesInventarioCorte.Contains(padreOriginal) || posicionesInventarioOlla_Sarten.Contains(padreOriginal))
        {
            GameObject copia = Instantiate(ingredienteUsado, padreOriginal);
            copia.name = ingredienteUsado.name;

            copia.transform.position = padreOriginal.position;

            ArrastrarYSoltar scriptArrastre = copia.GetComponent<ArrastrarYSoltar>();
            if (scriptArrastre != null)
            {
                scriptArrastre.posicionInicial = copia.transform.position;
                scriptArrastre.CambiarEstadoDeBloqueo(ArrastrarYSoltar.EstadoBloqueado.SinBloqueo);
            }

            if (copia.GetComponent<SpriteRenderer>() != null)
                copia.GetComponent<SpriteRenderer>().enabled = true;

            if (copia.GetComponent<BoxCollider2D>() != null)
                copia.GetComponent<BoxCollider2D>().enabled = true;
        }
    }


    ////PARA MOVER DE BANDEJA A REJILLA
    //public bool AñadirIngredienteARejilla(GameObject nuevoIngrediente)
    //{
    //    foreach (Transform posicion in posicionesInventarioRejilla)
    //    {
    //        if (posicion.childCount == 0)
    //        {
    //            nuevoIngrediente.transform.SetParent(posicion);
    //            nuevoIngrediente.transform.localPosition = Vector3.zero;
    //            nuevoIngrediente.GetComponent<ArrastrarYSoltar>().posicionInicial = nuevoIngrediente.transform.position;

    //            return true;
    //        }
    //    }

    //    return false;
    //}
    public void MoverInventarioTicketACorte()
    {
        inventarioTicket.position = posicionesInventarioTotalTicket[0].position;
    }
    public void MoverInventarioTicketACoccion()
    {
        inventarioTicket.position = posicionesInventarioTotalTicket[1].position;
    }
    public void MoverInventarioTicketAEmplatado()
    {
        inventarioTicket.position = posicionesInventarioTotalTicket[2].position;
    }

    public void MoverInventarioRejillaACorte()
    {
        inventarioRejilla.position = posicionesInventarioTotalRejilla[0].position;
    }
    public void MoverInventarioRejillaACoccion()
    {
        inventarioRejilla.position = posicionesInventarioTotalRejilla[1].position;
    }



    public void AñadirTickectActivo(int idPlatillo, int idEntrada, int mesaAsignada)
    {
        //foreach (Ticket ticket in listaDeTickectsTotales)
        //{
        //    if (ticket.idTicketPlatillo == idPlatillo)
        //    {
        //        foreach (Transform posicion in posicionesInventarioTicket)
        //        {
        //            if (posicion.childCount == 0)
        //            {
        //                Ticket nuevoTicket = Instantiate(ticket, posicion);

        //                nuevoTicket.transform.localPosition = Vector3.zero;
        //                nuevoTicket.idTicketEntrada = idEntrada;
        //                nuevoTicket.mesaAsignada = mesaAsignada;
        //                listaDeTickectsActivos.Add(nuevoTicket);

        //                return;
        //            }
        //        }
        //    }

        //    else
        //    {
        //        Debug.Log("No se encontró un ticket con el idPlatillo: " + idPlatillo);
        //    }
        //}
    }

    public void EliminarTickectActivo(Ticket ticketAEliminar)
    {
        if (listaDeTickectsActivos.Contains(ticketAEliminar))
        {
            listaDeTickectsActivos.Remove(ticketAEliminar);
            Destroy(ticketAEliminar.gameObject);
        }
    }

    public void EliminarTickectActivo(int mesaAsignada)
    {
        foreach (Ticket ticket in listaDeTickectsActivos)
        {
            if (ticket.mesaAsignada == mesaAsignada)
            {
                listaDeTickectsActivos.Remove(ticket);
                Destroy(ticket.gameObject);
                break;
            }
        }
    }

    public void ReiniciarTodoTicket()
    {
        while (listaDeTickectsActivos.Count > 0)
        {
            Ticket ticket = listaDeTickectsActivos[0];

            listaDeTickectsActivos.RemoveAt(0);
            Destroy(ticket.gameObject);
        }
    }
}
