using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class BandejaDeCortar : InventarioReceptivo
{
    private Ingrediente ingrediente;
    private ObjetoArrastrable objetoArrastrable;
    public event Action<Transform> OnBandejaPresionada;

    protected override void Anadir(Transform objeto)
    {
        base.Anadir(objeto);

        ingrediente = objeto.GetComponent<Ingrediente>();
        objetoArrastrable = objeto.GetComponent<ObjetoArrastrable>();
        objetoArrastrable.Bloquear();
    }
    public void Cortar()
    {
        if (!elementosAlmacenados[0]) return;
        ingrediente.CambiarEstado(Ingrediente.Estado.Cortado);
        Debug.Log($"Ingrediente {ingrediente.name} cortado");
    }
    public override void Limpiar()
    {
        objetoArrastrable.Desbloquear();
        objetoArrastrable = null;
        ingrediente = null;

        base.Limpiar();
    }
}
