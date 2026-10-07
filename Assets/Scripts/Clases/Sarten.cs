using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class Sarten : Cocinador
{
    public event Action<Ingrediente> OnseHaPresionadoArea;
    public override void OnPointerClick(PointerEventData eventData)
    {
        if (!ingredienteAlmacenado) return;
        if (ingredienteAlmacenado.estadoActual != Ingrediente.Estado.Frito)
        OnseHaPresionadoArea?.Invoke(ingredienteAlmacenado);
    }
    protected override Ingrediente.Estado ObtenerEstadoFinal()
    {
        return Ingrediente.Estado.Frito;
    }

    protected override string lugarCoccion()
    {
        return "Sarten";
    }
}
