using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class TablaDePicar : InventarioReceptivo
{
    private Ingrediente ingrediente;
    public Ingrediente Ingrediente => ingrediente;
    public override bool EvaluarAnadir(Transform objeto)
    {
        Ingrediente ingrediente = objeto.GetComponent<Ingrediente>();

        if (ingrediente == null || ingrediente.ObtenerEstado() == Ingrediente.Estado.Cortado)
        {
            return false;
        }

        return base.EvaluarAnadir(objeto);
    }
    protected override void Anadir(Transform objeto)
    {
        base.Anadir(objeto);
        ingrediente = objeto.GetComponent<Ingrediente>();
    }
    public override void RetirarElemento(Transform objeto)
    {
        base.RetirarElemento(objeto);
        if (ingrediente != null && objeto == ingrediente.transform)
            ingrediente = null;
    }
    public void Cortar()
    {
        if (ingrediente == null) return;
        ingrediente.CambiarEstado(Ingrediente.Estado.Cortado);
    }
    public override void Limpiar()
    {
        ingrediente = null;
        base.Limpiar();
    }
}
