using UnityEngine;
using UnityEngine.EventSystems;

public class ObjetoArrastrable : MonoBehaviour,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler
{
    [SerializeField] private int prioridadAlArrastrar = 100;

    private SpriteRenderer spriteRenderer;
    private int sortingOrderInicial;
    private Vector3 posicionInicial;
    private bool puedeArrastrarse = true;
    
    private AnimacionAparicionIngrediente animacionAparicion;
    private Ingrediente ingrediente;

    private IComportamientoArrastre comportamiento;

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

        posicionInicial = transform.position;
        sortingOrderInicial = spriteRenderer.sortingOrder;

        comportamiento?.AlIniciarArrastre();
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

        Ingrediente ingrediente = GetComponent<Ingrediente>();

        bool aceptadoPorBandeja =
            receptor is BandejaDeCortar bandeja &&
            ingrediente != null &&
            bandeja.Ingrediente == ingrediente;

        if (!aceptadoPorBandeja &&
            ingrediente != null &&
            ingrediente.ObtenerEstado() != Ingrediente.Estado.Cortado)
        {
            GetComponent<AnimacionAparicionIngrediente>()
                ?.OcultarYRestablecer();
        }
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