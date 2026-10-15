using UnityEngine;
public class SistemaPedidos : MonoBehaviour
{
    [SerializeField] private PortaComandas portaComandas;
    private void OnEnable()
    {
        Debug.Log("SistemaPedidos habilitado");
        Cliente.OnSeHaOrdenado += GenerarPedido;
    }

    private void OnDisable()
    {
        Cliente.OnSeHaOrdenado -= GenerarPedido;
    }
    private void GenerarPedido(int idPlatilloElegido, int? idEntradaElegida, int numeroMesa)
    {
        Debug.Log("SistemaPedidos recibió un pedido");
        Pedido nuevoPedido = new Pedido(idPlatilloElegido, idEntradaElegida, numeroMesa);
        IniciarEvaluacion(nuevoPedido);
    }

    void IniciarEvaluacion(Pedido pedido)
    {
        portaComandas.EvaluarAnadirAInventario(pedido);
        // TODO: PortaComandas no necesita evaluar si hay espacio, pues la cantidad de pedidos no supera su capacidad.
        // Se mantiene la evaluación por flexibilidad de Inventario.
    }
}
