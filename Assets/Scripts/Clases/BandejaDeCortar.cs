using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class BandejaDeCortar : InventarioReceptivo
{
    private Ingrediente ingrediente;
    public Ingrediente Ingrediente => ingrediente;
    protected override void Anadir(Transform objeto)
    {
        base.Anadir(objeto);
        ingrediente = objeto.GetComponent<Ingrediente>();
    }
    public void Cortar()
    {
        if (ingrediente == null) return;
        ingrediente.CambiarEstado(Ingrediente.Estado.Cortado);
        Debug.Log($"Ingrediente {ingrediente.name} cortado");
    }
    public override void Limpiar()
    {
        ingrediente = null;
        base.Limpiar();
    }
}
