using UnityEngine;
public class SistemaPedidos : MonoBehaviour
{
    [SerializeField] private PortaComandas portaComandas;

    private void OnEnable()
    {
        Debug.Log("SistemaPedidos habilitado");
        Cliente.OnSeHaOrdenadoPlatillo += GenerarPedido;
    }

    private void OnDisable()
    {
        Cliente.OnSeHaOrdenadoPlatillo -= GenerarPedido;
    }
    private void GenerarPedido(int idPlatilloElegido, int idTicketEntrda, int numeroMesa)
    {
        Debug.Log("SistemaPedidos recibió un pedido");
        Pedido nuevoPedido = new Pedido(idPlatilloElegido, idTicketEntrda, numeroMesa);
        IniciarEvaluacion(nuevoPedido);
    }
    void IniciarEvaluacion(Pedido pedido)
    {
        portaComandas.EvaluarAnadirAInventario(pedido);
    }
}
