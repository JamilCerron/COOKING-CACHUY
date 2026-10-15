using UnityEngine;

public class Pedido
{
    public int IdPlatillo { get; }
    public int? IdEntrada { get; }
    public int NumeroMesa { get; }

    public Pedido(int idPlatillo, int? idEntrada, int numeroMesa)
    {
        IdPlatillo = idPlatillo;
        IdEntrada = idEntrada;
        NumeroMesa = numeroMesa;
    }
}
