using UnityEngine;
using System.Collections;

public class Sarten : Cocinador
{
    protected override Ingrediente.EstadoCoccion ObtenerEstadoCocinado()
    {
        return Ingrediente.EstadoCoccion.Frito;
    }

    protected override string lugarCoccion()
    {
        return "Sarten";
    }
}
