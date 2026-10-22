using System;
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
        Ticket nuevoTicket = Instantiate(prefabTicket);

        nuevoTicket.Inicializar(idPlatilloElegido, idEntradaElegida, numeroMesa);

        GestorInventario.Instancia.listaDeTickectsActivos.Add(nuevoTicket);

        IniciarEvaluacion(nuevoTicket.transform);
    }

    void IniciarEvaluacion(Transform ticket)
    {
        portaComandas.EvaluarAnadir(ticket);     
    }
}
