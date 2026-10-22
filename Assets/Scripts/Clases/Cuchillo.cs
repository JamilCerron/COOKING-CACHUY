using UnityEngine;
using UnityEngine.EventSystems;

public class Cuchillo : ObjetoArrastrable
{
    public override void OnEndDrag(PointerEventData eventData)
    {
        spriteRenderer.sortingOrder = sortingOrderInicial;

        Collider2D[] objetos = Physics2D.OverlapPointAll(transform.position);

        foreach (Collider2D objeto in objetos)
        {
            BandejaDeCortar bandeja = objeto.GetComponent<BandejaDeCortar>();

            if (bandeja == null)
                continue;

            bandeja.Cortar();
            break;
        }

        transform.position = posicionInicial;
    }
}