using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class ObjetoArrastrable : MonoBehaviour,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler
{
    [SerializeField] private int prioridadAlArrastrar = 100;
    protected SpriteRenderer spriteRenderer;
    protected int sortingOrderInicial;

    protected Vector3 posicionInicial;
    private bool puedeArrastrarse = true;

    public static event Func<Transform, bool> OnEnInventario;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    public virtual void OnBeginDrag(PointerEventData eventData)
    {
        if (!puedeArrastrarse) return;
        posicionInicial = transform.position;

        sortingOrderInicial = spriteRenderer.sortingOrder;
    }
    public virtual void OnDrag(PointerEventData eventData)
    {
        if (!puedeArrastrarse) return;
        Vector3 posicion = Camera.main.ScreenToWorldPoint(eventData.position);
        posicion.z = transform.position.z;
        transform.position = posicion;

        spriteRenderer.sortingOrder = sortingOrderInicial + prioridadAlArrastrar;
    }
    public virtual void OnEndDrag(PointerEventData eventData)
    {
        spriteRenderer.sortingOrder = sortingOrderInicial;
        bool seAnadio = false;

        Collider2D[] objetos = Physics2D.OverlapPointAll(transform.position);
        foreach (Collider2D objeto in objetos)
        {
            if (objeto.CompareTag("InventarioReceptivo"))
            {
                Debug.Log("Cayo en inventario receptivo");
                InventarioReceptivo inventario = objeto.GetComponent<InventarioReceptivo>();
                seAnadio = inventario.EvaluarAnadir(transform);
                break;
            }

            if (objeto.CompareTag("Inventario"))
            {
                Debug.Log("Cayo en inventario");
                Inventario<Ingrediente> inventario = objeto.GetComponent<Inventario<Ingrediente>>();
                Ingrediente ingrediente = GetComponent<Ingrediente>();
                seAnadio = inventario.EvaluarAnadir(ingrediente);
                break;
            }
        }

        if (!seAnadio)
        {
            transform.position = posicionInicial;
            Debug.Log("Elemento rechazado en inventario");
        }
    }
    public void Bloquear()
    {
        puedeArrastrarse = true;
    }

    public void Desbloquear()
    {
        puedeArrastrarse = false;
    }
}
