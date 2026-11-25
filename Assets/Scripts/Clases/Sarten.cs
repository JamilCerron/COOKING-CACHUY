using UnityEngine;
using System.Collections;

public class Sarten : Cocinador
{
    protected override Ingrediente.Estado ObtenerEstadoFinal()
    {
        return Ingrediente.Estado.Frito;
    }
}