using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class Cuchillo : ObjetoArrastrable   
{
    public event Action OnCuchilloSoltadoEnBandeja;

    public override void OnEndDrag(PointerEventData eventData)
    {
        spriteRenderer.sortingOrder = sortingOrderInicial;
        bool seAnadio = false;

        Collider2D[] objetos = Physics2D.OverlapPointAll(transform.position);
        foreach (Collider2D objeto in objetos)
        {
            if (objeto.CompareTag("InventarioReceptivo") && CompareTag("Cuchillo"))
            {    
                OnCuchilloSoltadoEnBandeja?.Invoke();
            }
        }
        transform.position = posicionInicial;
    }
}
