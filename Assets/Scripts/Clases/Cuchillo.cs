using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class Cuchillo : ObjetoArrastrable   
{
    public event Action OnCuchilloSoltadoEnBandeja;

    public override void OnEndDrag(PointerEventData eventData)
    {
        Collider2D[] objetos = Physics2D.OverlapPointAll(transform.position);
        foreach (Collider2D objeto in objetos)
        {
            if (objeto.CompareTag("BandejaDeCortar"))
            {    
                OnCuchilloSoltadoEnBandeja?.Invoke();
            }
        }
        base.OnEndDrag(eventData);
    }
}
