using UnityEngine;
using UnityEngine.EventSystems;
using static Cliente;

public class Mesa : MonoBehaviour, IPointerClickHandler
{
    public Cliente cliente;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!TutorialManager.Permite(TutorialManager.Zona.Mesa)) return;
        if (cliente == null) return;
        switch (cliente.ObtenerEstadoEspera())
        {
            case EstadoEspera.ListoParaOrdenar: cliente.Ordenar(); break;
            case EstadoEspera.EsperandoPlatillo: cliente.IntentarRecibirPedido(); break;
        }
    }
}
