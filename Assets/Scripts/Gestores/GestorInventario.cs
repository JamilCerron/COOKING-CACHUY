using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;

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
    [SerializeField] private PortaComandas portaComandas;

    //TUTORIAL
    public event Action<SpriteRenderer> OnPapaRepuesta;
    public event Action<SpriteRenderer> OnHigadoRespuesto;


    //PARA INGREDIENTES EN BANDEJA
    public void ReponerIngredienteInfinito(GameObject ingredienteUsado, Transform padreOriginal, bool fueAlTacho)
    {
        if (padreOriginal == null)
        {
            Debug.LogWarning("No hay padre. Se cancela la reposición.");
            return;
        }
        Ingrediente ingredienteUsadoScript =
        ingredienteUsado.GetComponent<Ingrediente>();

            bool esPapaOHigadoAlTacho =
                fueAlTacho &&
                ingredienteUsadoScript != null &&
                (ingredienteUsadoScript.tipoIngrediente == Ingrediente.TipoIngrediente.Papa ||
                 ingredienteUsadoScript.tipoIngrediente == Ingrediente.TipoIngrediente.Higado);
            Debug.Log($"Padre recibido: {padreOriginal.name}");
            Debug.Log($"El bool tiene este valor: {fueAlTacho}");

        if (posicionesInventarioCorte.Contains(padreOriginal) || posicionesInventarioOlla_Sarten.Contains(padreOriginal) || esPapaOHigadoAlTacho)
        {
            if (fueAlTacho && ingredienteUsadoScript != null)
            {
                foreach (Transform hijo in padreOriginal)
                {
                    // Ignorar el ingrediente que acabamos de tirar al tacho.
                    if (hijo.gameObject == ingredienteUsado)
                        continue;

                    Ingrediente ingredienteExistente = hijo.GetComponent<Ingrediente>();

                    if (ingredienteExistente == null ||
                        ingredienteExistente.tipoIngrediente != ingredienteUsadoScript.tipoIngrediente)
                    {
                        continue;
                    }
                    Debug.LogWarning(
                    $"[REEMPLAZO ENCONTRADO] " +
                    $"Objeto: {hijo.name} | " +
                    $"ID: {hijo.gameObject.GetInstanceID()} | " +
                    $"Padre: {padreOriginal.name} | " +
                    $"Activo: {hijo.gameObject.activeSelf} | " +
                    $"Activo en escena: {hijo.gameObject.activeInHierarchy} | " +
                    $"Posición: {hijo.position} | " +
                    $"SpriteRenderer habilitado: " +
                    $"{ingredienteExistente.GetComponent<SpriteRenderer>()?.enabled}"
                    );

                    SpriteRenderer spriteExistente =
                        ingredienteExistente.GetComponent<SpriteRenderer>();

                    if (ingredienteExistente.tipoIngrediente == Ingrediente.TipoIngrediente.Papa)
                    {
                        OnPapaRepuesta?.Invoke(spriteExistente);
                    }
                    else if (ingredienteExistente.tipoIngrediente == Ingrediente.TipoIngrediente.Higado)
                    {
                        OnHigadoRespuesto?.Invoke(spriteExistente);
                    }

                    Debug.Log($"Ya existía un reemplazo de {ingredienteExistente.tipoIngrediente}. No se crea otra copia.");
                    return;
                }
            }

            GameObject copia = Instantiate(ingredienteUsado, padreOriginal);
            copia.name = ingredienteUsado.name;

            copia.transform.position = padreOriginal.position;

            ObjetoArrastrable scriptArrastre = copia.GetComponent<ObjetoArrastrable>();

            if (scriptArrastre != null)
            {
                scriptArrastre.enabled = true;
                scriptArrastre.Desbloquear();
            }

            //TUTORIAL
            Ingrediente scriptIngrediente = copia.GetComponent<Ingrediente>();
            SpriteRenderer spriteIngrediente = copia.GetComponent<SpriteRenderer>();


            if (scriptIngrediente != null)
                scriptIngrediente.enabled = true;

            ComportamientoArrastreIngrediente comportamiento =
                copia.GetComponent<ComportamientoArrastreIngrediente>();

            if (comportamiento != null)
                comportamiento.enabled = true;

            AnimacionAparicionIngrediente animacion =
                copia.GetComponent<AnimacionAparicionIngrediente>();

            if (animacion != null)
                animacion.enabled = true;

            if (scriptIngrediente.tipoIngrediente == Ingrediente.TipoIngrediente.Higado)
            {

                copia.GetComponent<SpriteRenderer>().sortingOrder = 4;
                copia.GetComponent<SpriteRenderer>().enabled = false;
                copia.GetComponent<BoxCollider2D>().enabled = true;

                if (fueAlTacho)
                {
                    OnHigadoRespuesto?.Invoke(spriteIngrediente);
                    Debug.Log($"Entramos al higado: +{spriteIngrediente}");
                }

                return;
            }
            if (scriptIngrediente.tipoIngrediente == Ingrediente.TipoIngrediente.Carne)
            {
                copia.GetComponent<SpriteRenderer>().sortingOrder = 4;
                copia.GetComponent<SpriteRenderer>().enabled = false;
                copia.GetComponent<BoxCollider2D>().enabled = true;
                return;
            }
            if (scriptIngrediente.tipoIngrediente == Ingrediente.TipoIngrediente.Pollo)
            {
                copia.GetComponent<SpriteRenderer>().sortingOrder = 4;
                copia.GetComponent<SpriteRenderer>().enabled = false;
                copia.GetComponent<BoxCollider2D>().enabled = true;
                return;
            }
            if (scriptIngrediente.tipoIngrediente == Ingrediente.TipoIngrediente.Papa)
            {

                copia.GetComponent<SpriteRenderer>().sortingOrder = 4;
                copia.GetComponent<SpriteRenderer>().enabled = true;
                copia.GetComponent<BoxCollider2D>().enabled = true;

                if (fueAlTacho)
                {
                    OnPapaRepuesta?.Invoke(spriteIngrediente);
                    Debug.Log(spriteIngrediente);
                }
                return;
            }


            if (copia.GetComponent<SpriteRenderer>() != null)
                copia.GetComponent<SpriteRenderer>().sortingOrder = 4;
                copia.GetComponent<SpriteRenderer>().enabled = true;

            if (copia.GetComponent<BoxCollider2D>() != null)
                copia.GetComponent<BoxCollider2D>().enabled = true;
        }
    }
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
        if (ticketAEliminar == null) return;

        if (listaDeTickectsActivos.Remove(ticketAEliminar))
        {
            portaComandas.RetirarElemento(ticketAEliminar.transform); // saca de la lista y hace SetParent(null)
            Destroy(ticketAEliminar.gameObject);
        }
    }

    public void EliminarTickectActivo(int mesaAsignada)
    {
        for (int i = 0; i < listaDeTickectsActivos.Count; i++)
        {
            Ticket ticket = listaDeTickectsActivos[i];
            if (ticket != null && ticket.mesaAsignada == mesaAsignada)
            {
                listaDeTickectsActivos.RemoveAt(i);
                portaComandas.RetirarElemento(ticket.transform);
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
            portaComandas.RetirarElemento(ticket.transform);
            Destroy(ticket.gameObject);
        }
    }
}
