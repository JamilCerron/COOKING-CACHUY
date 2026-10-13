using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class BandejaDeCortar : Recipiente
{
    private ArrastrarYSoltar arrastrarYSoltar;
    public event Action<Transform> OnseHaPresionadoArea;
    public override void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("Se hizo click en area de Bandeja");
        if (!ingredienteAlmacenado) return;
        if (ingredienteAlmacenado.estadoActual != Ingrediente.Estado.Cortado) return;
        OnseHaPresionadoArea?.Invoke(ingredienteAlmacenado.gameObject.transform);
        
    }
    public override void AgregarNuevoIngrediente(Ingrediente ingrediente)
    {
        base.AgregarNuevoIngrediente(ingrediente);
        arrastrarYSoltar = ingredienteAlmacenado.GetComponent<ArrastrarYSoltar>();
        arrastrarYSoltar.IniciarBloqueo();
        SistemaColocarIngredientesOEntradas.Instancia.ColocarIngredienteEnBandeja(ingrediente.transform);
    }
    protected override Ingrediente.Estado ObtenerEstadoFinal()
    {
        return Ingrediente.Estado.Cortado;
    }
    public void Cortar()
    {
        if (!ingredienteAlmacenado) return;
        ingredienteAlmacenado.CambiarEstado(Ingrediente.Estado.Cortado);
        Debug.Log($"Ingrediente {ingredienteAlmacenado.name} cortado");
    }

    public override void Limpiar()
    {
        arrastrarYSoltar.Desbloquear();
        arrastrarYSoltar = null;
        base.Limpiar();
    }
}
