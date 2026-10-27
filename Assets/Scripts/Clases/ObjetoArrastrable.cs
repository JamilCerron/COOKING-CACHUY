using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class ObjetoArrastrable : MonoBehaviour,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler,
    IPointerUpHandler
{
    [SerializeField] private int prioridadAlArrastrar = 100;

    private SpriteRenderer spriteRenderer;
    private int sortingOrderInicial;
    private Vector3 posicionInicial;
    private bool puedeArrastrarse = true;

    private AnimacionAparicionIngrediente animacionAparicion;
    private Ingrediente ingrediente;
    private bool arrastreIniciado;
    private bool estaEnTablaDePicar;

    private IComportamientoArrastre comportamiento;

    //TUTORIAL
    public event Action OnSeHaPulsado;
    public  event Action OnSeHaSoltado;
    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        animacionAparicion = GetComponent<AnimacionAparicionIngrediente>();
        ingrediente = GetComponent<Ingrediente>();

        foreach (MonoBehaviour componente in GetComponents<MonoBehaviour>())
        {
            if (componente is IComportamientoArrastre encontrado)
            {
                comportamiento = encontrado;
                break;
            }
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!puedeArrastrarse) return;

        arrastreIniciado = true;

        posicionInicial = transform.position;
        sortingOrderInicial = spriteRenderer.sortingOrder;

        comportamiento?.AlIniciarArrastre();
        OnSeHaPulsado?.Invoke();
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!puedeArrastrarse) return;

        Vector3 posicion = Camera.main.ScreenToWorldPoint(eventData.position);
        posicion.z = transform.position.z;
        transform.position = posicion;

        spriteRenderer.sortingOrder = sortingOrderInicial + prioridadAlArrastrar;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!puedeArrastrarse) return;

        spriteRenderer.sortingOrder = sortingOrderInicial;

        IReceptorArrastre receptor = ObtenerReceptorEnPosicion();

        comportamiento?.AlSoltar(receptor);

        // Si ya está cortado, no ocultarlo.
        if (ingrediente != null &&
            ingrediente.ObtenerEstado() == Ingrediente.Estado.Cortado)
            return;

        // Si ya pertenece al inventario de la bandeja,
        // no ocultarlo aunque termine fuera de ella.
        if (estaEnTablaDePicar)
            return;

        bool aceptadoPorTabla =
            receptor is TablaDePicar bandeja &&
            ingrediente != null &&
            bandeja.Ingrediente == ingrediente;

        if (aceptadoPorTabla)
        {
            OnSeHaSoltado?.Invoke();
        }

        if (!aceptadoPorTabla)
        {
            animacionAparicion?.OcultarYRestablecer();
        }

        estaEnTablaDePicar = aceptadoPorTabla;
       
    }
    public void OnPointerUp(PointerEventData eventData)
    {
        if (!arrastreIniciado &&
            !estaEnTablaDePicar &&
            ingrediente != null &&
            ingrediente.ObtenerEstado() != Ingrediente.Estado.Cortado)
        {
            animacionAparicion?.OcultarYRestablecer();
        }

        arrastreIniciado = false;
    }

    private IReceptorArrastre ObtenerReceptorEnPosicion()
    {
        Collider2D[] objetos =
            Physics2D.OverlapPointAll(transform.position);

        foreach (Collider2D objeto in objetos)
        {
            if (objeto.transform == transform ||
                objeto.transform.IsChildOf(transform))
                continue;

            foreach (MonoBehaviour componente
                     in objeto.GetComponents<MonoBehaviour>())
            {
                if (componente is IReceptorArrastre receptor)
                    return receptor;
            }
        }

        return null;
    }

    public void Bloquear()
    {
        puedeArrastrarse = false;
    }

    public void Desbloquear()
    {
        puedeArrastrarse = true;
    }
}