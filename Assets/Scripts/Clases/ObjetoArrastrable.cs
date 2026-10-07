using UnityEngine;
using UnityEngine.EventSystems;
using static ArrastrarYSoltar;

public class ObjetoArrastrable : MonoBehaviour,
    IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private Vector3 posicionInicial;

    public virtual void OnBeginDrag(PointerEventData eventData)
    {
        posicionInicial = transform.position;
    }
    public virtual void OnDrag(PointerEventData eventData)
    {
        Vector3 posicion = Camera.main.ScreenToWorldPoint(eventData.position);
        posicion.z = transform.position.z;
        transform.position = posicion;
    }
    public virtual void OnEndDrag(PointerEventData eventData)
    {
        transform.position = posicionInicial;
    }
}
