using UnityEngine;
using UnityEngine.UIElements;

public class Rejilla : InventarioReceptivo
{
    public override bool EvaluarAnadir(Transform objeto)
    {
        Ingrediente ingrediente = objeto.GetComponent<Ingrediente>();
        if (ingrediente.ObtenerEstado() != Ingrediente.Estado.Cortado) return false;
        return base.EvaluarAnadir(objeto);
    }
}
