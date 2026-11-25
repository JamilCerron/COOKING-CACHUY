using UnityEngine;

public class SistemaPedidos : MonoBehaviour
{
    [SerializeField] private PortaComandas portaComandas;
    [SerializeField] private Ticket prefabTicket;

    private void OnEnable()
    {
        Cliente.OnSeHaOrdenado += GenerarTicket;
    }

    private void OnDisable()
    {
        Cliente.OnSeHaOrdenado -= GenerarTicket;
    }

    private void GenerarTicket(int idPlatilloElegido, int? idEntradaElegida, int numeroMesa)
    {
        // Por si quedó un ticket viejo de esta mesa
        portaComandas.EliminarTicket(numeroMesa);

        Ticket nuevoTicket = Instantiate(prefabTicket);
        nuevoTicket.Inicializar(idPlatilloElegido, idEntradaElegida, numeroMesa);

        if (!portaComandas.EvaluarAnadir(nuevoTicket.transform))
        {
            Debug.LogWarning($"Portacomandas lleno. Ticket de mesa {numeroMesa} descartado.", portaComandas);
            Destroy(nuevoTicket.gameObject);
        }
    }
}