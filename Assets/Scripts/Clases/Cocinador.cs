using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public abstract class Cocinador : Recipiente
{
    public enum EstadoPreparacion { SinPreparar, Preparando }
    protected EstadoPreparacion estadoActual = EstadoPreparacion.SinPreparar;
    protected abstract string lugarCoccion();
    private Coroutine temporizador;

    public override void AgregarNuevoIngrediente(Ingrediente ingrediente)
    {
        base.AgregarNuevoIngrediente(ingrediente);
        OcultarIngrediente(ingrediente);
    }
    public void Cocinar()
    {
        Debug.Log($"Cocinando {ingredienteAlmacenado.name}...");
        estadoActual = EstadoPreparacion.Preparando;
        temporizador = StartCoroutine(IniciarTemporizador(ingredienteAlmacenado));
    }
    private IEnumerator IniciarTemporizador(Ingrediente ingrediente)
    {
        yield return new WaitForSeconds(ingrediente.TiempoParaCocinarse);
        ingrediente.CambiarEstado(ObtenerEstadoFinal());
        SistemaTaparYDestapar.Instancia.IndicadorComidaCocidaFrita(lugarCoccion());
        Debug.Log($"{ingrediente.name} se ha cocido/frito");

        float tiempoRestante =
            ingrediente.TiempoParaQuemarse -
            ingrediente.TiempoParaCocinarse;

        yield return new WaitForSeconds(tiempoRestante);
        Debug.Log($"{ingrediente.name} se ha quemado");
        ingrediente.CambiarEstado(Ingrediente.Estado.Quemado);
        SistemaTaparYDestapar.Instancia.IndicadorComidaQuemada(lugarCoccion());
    }

    public override void Limpiar()
    {
        if (temporizador != null)
        {
            StopCoroutine(temporizador);
            temporizador = null;
        }
        estadoActual = EstadoPreparacion.SinPreparar;
        base.Limpiar();
    }

    private void OcultarIngrediente(Ingrediente ingrediente)
    {
        ingrediente.GetComponent<SpriteRenderer>().enabled = false;
        ingrediente.GetComponent<BoxCollider2D>().enabled = false;
    }
    public EstadoPreparacion ObtenerEstadoDePreparacion()
    {
        return estadoActual;
    }
}

