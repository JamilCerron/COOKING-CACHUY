using System.Collections.Generic;
using UnityEngine;

public class Sarten : Cocinador
{
    [Header("QUÉ SE PUEDE FREÍR (🍳)")]
    [SerializeField]
    private List<Ingrediente.TipoIngrediente> tiposPermitidos = new List<Ingrediente.TipoIngrediente>
    {
        Ingrediente.TipoIngrediente.Carne,
        Ingrediente.TipoIngrediente.Pollo,
        Ingrediente.TipoIngrediente.Higado,
        Ingrediente.TipoIngrediente.Papa,
        Ingrediente.TipoIngrediente.Cebolla,
        Ingrediente.TipoIngrediente.Tomate,
    };

    protected override Ingrediente.Estado ObtenerEstadoFinal()
    {
        return Ingrediente.Estado.Frito;
    }

    public override bool EvaluarAnadir(Ingrediente objeto)
    {
        if (!ReglasCoccion.Permitido(objeto, tiposPermitidos, "sartén")) return false;
        return base.EvaluarAnadir(objeto);
    }
}
