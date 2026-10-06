using System.Collections;
using UnityEngine;

public abstract class Cocinador : MonoBehaviour
{
    public enum EstadoPreparacion { SinPreparar, Preparando }
    protected EstadoPreparacion estadoActual = EstadoPreparacion.SinPreparar;
    [SerializeField] protected Ingrediente ingredienteACocinar;
    protected abstract Ingrediente.EstadoCoccion ObtenerEstadoCocinado();
    protected abstract string lugarCoccion();
    private Coroutine temporizador;

    public void Cocinar()
    {
        Debug.Log($"Cocinando {ingredienteACocinar.name}...");
        estadoActual = EstadoPreparacion.Preparando;
        temporizador = StartCoroutine(IniciarTemporizador(ingredienteACocinar));

    }

    private IEnumerator IniciarTemporizador(Ingrediente ingrediente)
    {
        yield return new WaitForSeconds(ingrediente.TiempoParaCocinarse);


        ingrediente.CambiarEstadoCoccion(ObtenerEstadoCocinado());

        SistemaTaparYDestapar.Instancia.IndicadorComidaCocidaFrita(lugarCoccion());

        Debug.Log($"{ingrediente.name} se ha cocido/frito");

        float tiempoRestante =
            ingrediente.TiempoParaQuemarse -
            ingrediente.TiempoParaCocinarse;

        yield return new WaitForSeconds(tiempoRestante);

        Debug.Log($"{ingrediente.name} se ha quemado");

        ingrediente.CambiarEstadoCoccion(Ingrediente.EstadoCoccion.Quemado);

        SistemaTaparYDestapar.Instancia.IndicadorComidaQuemada(lugarCoccion());

        
    }

    public Ingrediente ObtenerIngrediente()
    {
        return ingredienteACocinar;
    }

    public void AgregarNuevoIngrediente(Ingrediente nuevoIngrediente)
    {
        ingredienteACocinar = nuevoIngrediente;
    }

    public void Limpiar()
    {
        if (temporizador != null)
        {
            StopCoroutine(temporizador);
            temporizador = null;
        }

        ingredienteACocinar = null;
        estadoActual = EstadoPreparacion.SinPreparar;
    }

    public EstadoPreparacion ObtenerEstadoDePreparacion()
    {
        return estadoActual;
    }

}

