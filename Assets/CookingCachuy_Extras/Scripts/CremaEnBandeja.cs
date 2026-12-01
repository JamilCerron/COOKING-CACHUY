using UnityEngine;
using UnityEngine.EventSystems;

public class CremaEnBandeja : MonoBehaviour, IPointerClickHandler
{
    public TipoCrema tipo;
    public void OnPointerClick(PointerEventData e)
    {
        if (GestorCremas.Instancia != null) GestorCremas.Instancia.Quitar(tipo);
    }
}
