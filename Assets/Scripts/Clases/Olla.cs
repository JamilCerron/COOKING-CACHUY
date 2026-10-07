using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class Olla : Cocinador
{
    public event Action<Ingrediente> OnseHaPresionadoArea;
    public override void OnPointerClick(PointerEventData eventData)
    {
        if (!ingredienteAlmacenado) return;
        if (ingredienteAlmacenado.estadoActual != Ingrediente.Estado.Cocido)
        OnseHaPresionadoArea?.Invoke(ingredienteAlmacenado);
    }
    protected override Ingrediente.Estado ObtenerEstadoFinal()
    {
        return Ingrediente.Estado.Cocido;
    }

    protected override string lugarCoccion()
    {
        return "Olla";
    }
}
