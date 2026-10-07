using System;
using UnityEngine;
using UnityEngine.EventSystems;
using static ArrastrarYSoltar;

public class BandejaDeCortar : Recipiente
{
    public event Action<Ingrediente> OnseHaPresionadoArea;
    public override void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("Se hizo click en area de Bandeja");
        if (!ingredienteAlmacenado) return;
        if (ingredienteAlmacenado.estadoActual != Ingrediente.Estado.Cortado) return;
        OnseHaPresionadoArea?.Invoke(ingredienteAlmacenado);
        
    }
    public override void AgregarNuevoIngrediente(Ingrediente ingrediente)
    {
        base.AgregarNuevoIngrediente(ingrediente);
        ingredienteAlmacenado.GetComponent<ArrastrarYSoltar>().CambiarEstadoDeBloqueo(EstadoBloqueado.Bloqueado);
        SistemaColocarIngredientesOEntradas.Instancia.ColocarIngredienteEnBandeja(ingrediente.transform);
    }
    protected override Ingrediente.Estado ObtenerEstadoFinal()
    {
        return Ingrediente.Estado.Cortado;
    }

    public void Cortar()
    {
        ingredienteAlmacenado.CambiarEstado(Ingrediente.Estado.Cortado);
        Debug.Log($"Ingrediente {ingredienteAlmacenado.name} cortado");
    }

    public override void Limpiar()
    {
        ingredienteAlmacenado.GetComponent<ArrastrarYSoltar>().CambiarEstadoDeBloqueo(EstadoBloqueado.SinBloqueo);
        base.Limpiar();
    }
}
