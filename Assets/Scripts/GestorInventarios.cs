using UnityEngine;
using System.Collections.Generic;

public class GestorInventarios : MonoBehaviour
{
    public static GestorInventarios Instancia;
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
    public List<Transform> posicionesInventarioRejilla = new List<Transform>();

    public List<Transform> posicionesInventarioCorte = new List<Transform>();
    public List<Transform> posicionesInventarioOlla = new List<Transform>();
    public List<Transform> posicionesInventarioSarten = new List<Transform>();
    public List<Transform> posicionesInventarioEnsamblado = new List<Transform>();

    public List<Tickect> listaDeTickectsTotales = new List<Tickect>();
    public List<Tickect> listaDeTickectsActivos = new List<Tickect>();

    public Transform inventarioTicket;
    public List<Transform> posicionesInventarioTotalTicket = new List<Transform>();
    public List<Transform> posicionesInventarioTicket = new List<Transform>();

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
        inventarioRejilla.position= posicionesInventarioTotalRejilla[1].position;   
    }

    public void AñadirIngredienteARejilla(GameObject nuevoIngrediente)
    {
        foreach (Transform posicion in posicionesInventarioRejilla)
        {
            if (posicion.childCount == 0)
            {
                nuevoIngrediente.transform.SetParent(posicion);

                nuevoIngrediente.transform.localPosition = Vector3.zero;

                nuevoIngrediente.GetComponent<ArrastrarYSoltar>().posicionInicial = nuevoIngrediente.transform.position;

                return;
            }
        }
    }

    public void AñadirTickectActivo(int idPlatillo)
    {
        foreach (Tickect ticket in listaDeTickectsTotales)
        {
            if (ticket.idTickect == idPlatillo)
            {
                foreach (Transform posicion in posicionesInventarioTicket)
                {
                    if (posicion.childCount == 0)
                    {
                        Tickect nuevoTicket = Instantiate(ticket, posicion);

                        nuevoTicket.transform.localPosition = Vector3.zero;

                        listaDeTickectsActivos.Add(nuevoTicket);

                        return;
                    }
                }
            }
        }
    }

    public void EliminarTickectActivo(Tickect ticketAEliminar)
    {
        if (listaDeTickectsActivos.Contains(ticketAEliminar))
        {
            listaDeTickectsActivos.Remove(ticketAEliminar);
            Destroy(ticketAEliminar.gameObject);
        }
    }

}
