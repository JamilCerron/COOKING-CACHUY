using UnityEngine;

public class Entrada : MonoBehaviour
{

    public enum TipoEntrada
    {
        Ceviche,
        Ensalada,
        Menestron,
        Tequeños
    }

    public TipoEntrada entradaActual;
    public int idEntrada;
}
