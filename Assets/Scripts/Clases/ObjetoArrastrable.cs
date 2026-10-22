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

    [SerializeField] private InventarioReceptivo inventarioReceptivo;
    private Transform posicionOriginalInventario;
    private Transform padreOriginal;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    public virtual void OnBeginDrag(PointerEventData eventData)
    {
        if (!puedeArrastrarse) return;
        posicionInicial = transform.position;

        sortingOrderInicial = spriteRenderer.sortingOrder;

        padreOriginal = transform.parent;

        if (inventarioReceptivo)
        {
            posicionOriginalInventario = transform.parent;
            inventarioReceptivo.RetirarElemento(transform);
        }
        else
        {
            posicionOriginalInventario = null;
        }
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
        if (!puedeArrastrarse) return;

        spriteRenderer.sortingOrder = sortingOrderInicial;

        IReceptorArrastre receptor = ObtenerReceptorEnPosicion();

        // CASO 1: vuelve al mismo inventario y recupera su casilla original.
        if (receptor is InventarioReceptivo inventarioDestino &&
            inventarioDestino == inventarioReceptivo &&
            inventarioDestino.RestaurarEnPosicion(transform, posicionOriginalInventario))

        {
            return;
        }

        // CASO 2: otro receptor acepta el objeto.
        if (receptor != null && receptor.ProcesarObjeto(transform))
        {
            // Reponer únicamente al colocarlo en la tabla, olla o sartén.
            if (receptor is BandejaDeCortar || receptor is Cocinador || receptor is Tacho)
            {
                GestorInventario.Instancia.ReponerIngredienteInfinito(gameObject, padreOriginal);
            }

            inventarioReceptivo = receptor as InventarioReceptivo;

            posicionOriginalInventario = inventarioReceptivo != null
                ? transform.parent
                : null;

            return;
        }

        // CASO 3: hay un receptor, pero rechaza el objeto.
        if (receptor != null)
        {
            RestaurarOrigen();
            return;
        }

        // CASO 4: no hay receptor y el objeto procede de un inventario.
        if (inventarioReceptivo != null)
        {
            RestaurarEnInventarioAnterior();
            return;
        }

        // CASO 5: no hay receptor y el objeto estaba libre.
        RestaurarPosicionInicial();
    }
    private IReceptorArrastre ObtenerReceptorEnPosicion()
    {
        Collider2D[] objetos = Physics2D.OverlapPointAll(transform.position);

        foreach (Collider2D objeto in objetos)
        {
            foreach (MonoBehaviour componente in objeto.GetComponents<MonoBehaviour>())
            {
                if (componente is IReceptorArrastre receptor)
                    return receptor;
            }
        }

        return null;
    }
    private void RestaurarOrigen()
    {
        if (inventarioReceptivo != null)
        {
            RestaurarEnInventarioAnterior();
            return;
        }

        RestaurarPosicionInicial();
    }

    private void RestaurarEnInventarioAnterior()
    {
        // Primero intenta recuperar la casilla original.
        if (inventarioReceptivo.RestaurarEnPosicion(
            transform, posicionOriginalInventario))
        {
            return;
        }

        // Si no está disponible, busca cualquier casilla libre.
        if (!inventarioReceptivo.EvaluarAnadir(transform))
        {
            RestaurarPosicionInicial();
        }
    }

    private void RestaurarPosicionInicial()
    {
        transform.position = posicionInicial;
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
