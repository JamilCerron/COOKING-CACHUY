using UnityEngine;
using System.Collections;

public class Olla : Cocinador
{
    protected override Ingrediente.EstadoCoccion ObtenerEstadoCocinado()
    {
        return Ingrediente.EstadoCoccion.Cocido;
    }

    protected override string lugarCoccion()
    {
        return "Olla";
    }
}
