using UnityEngine;
using UnityEngine.EventSystems;

/// Ayuda a soltar el ticket en la zona de emplatado ("Bandeja Ticket").
/// Mientras lo arrastras, si el ticket toca la bandeja, se "pega" encima de su PuntoColocacion.
/// Así, al soltarlo, ArrastrarYSoltar.cs lo detecta siempre y valida el pedido como siempre.
/// No cambia ningún script del equipo.
///
/// IMPORTANTE: este componente tiene que estar DEBAJO de "Arrastrar Y Soltar" en el Inspector
/// (Unity llama a los componentes en ese orden: primero mueve el ticket, luego este lo pega).
[RequireComponent(typeof(ArrastrarYSoltar))]
public class TicketArrastrarABandeja : MonoBehaviour, IBeginDragHandler, IDragHandler
{
    [Tooltip("Tag de la zona donde se suelta el ticket.")]
    public string tagZona = "ZonaDeTickect";
    [Tooltip("Nombre del punto dentro de la zona donde se coloca el ticket.")]
    public string nombrePunto = "PuntoColocacion";
    [Tooltip("Solo el ticket activo (el grande) se pega, porque es el único que puede validar el pedido.")]
    public bool soloTicketActivo = true;
    [Tooltip("Qué tan cerca tiene que estar (unidades extra alrededor de la bandeja).")]
    public float margen = 0.3f;

    ArrastrarYSoltar arrastre;
    Ticket ticket;
    Collider2D miCollider;
    Collider2D[] zonas = new Collider2D[0];

    void Awake()
    {
        arrastre = GetComponent<ArrastrarYSoltar>();
        ticket = GetComponent<Ticket>();
        miCollider = GetComponent<Collider2D>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        var gos = GameObject.FindGameObjectsWithTag(tagZona);
        zonas = new Collider2D[gos.Length];
        for (int i = 0; i < gos.Length; i++) zonas[i] = gos[i].GetComponent<Collider2D>();
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (arrastre == null || arrastre.estadoBloqueoActual == ArrastrarYSoltar.EstadoBloqueado.Bloqueado) return;
        if (soloTicketActivo && PortaComandas.Instancia != null && !PortaComandas.Instancia.EsTicketActivo(ticket)) return;

        Vector3 puntero = Camera.main.ScreenToWorldPoint(eventData.position);
        Bounds mio = miCollider != null ? miCollider.bounds : new Bounds(transform.position, Vector3.one * 0.1f);

        foreach (var zona in zonas)
        {
            if (zona == null || !zona.enabled || !zona.gameObject.activeInHierarchy) continue;
            Bounds z = zona.bounds; z.Expand(margen * 2f);
            bool toca = z.Intersects(mio) || z.Contains(new Vector3(puntero.x, puntero.y, z.center.z));
            if (!toca) continue;

            Transform punto = zona.transform.Find(nombrePunto);
            Vector3 destino = punto != null ? punto.position : zona.bounds.center;
            destino.z = transform.position.z;
            transform.position = destino;   // ArrastrarYSoltar usa esta posición al soltar
            return;
        }
    }
}
