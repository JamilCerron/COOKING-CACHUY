using System.Collections;
using UnityEngine;

public abstract class Cocinador : MonoBehaviour
{
    public enum EstadoPreparacion { SinPreparar, Preparando }
    protected EstadoPreparacion estadoActual = EstadoPreparacion.SinPreparar;
    [SerializeField] protected Ingrediente ingredienteACocinar;
    protected abstract Ingrediente.EstadoCoccion ObtenerEstadoCocinado();
    protected abstract string lugarCoccion();

    public void Cocinar()
    {
        Debug.Log($"Cocinando {ingredienteACocinar.name}...");
        estadoActual = EstadoPreparacion.Preparando;
        StartCoroutine(IniciarTemporizador(ingredienteACocinar));
    }

    private IEnumerator IniciarTemporizador(Ingrediente ingrediente)
    {
        yield return new WaitForSeconds(ingrediente.TiempoParaCocinarse);

        if (ingredienteACocinar != ingrediente) yield break;

        ingrediente.CambiarEstadoCoccion(ObtenerEstadoCocinado());

        SistemaTaparYDestapar.Instancia.IndicadorComidaCocidaFrita(lugarCoccion());

        Debug.Log($"{ingrediente.name} se ha cocido/frito");

        float tiempoRestante =
            ingrediente.TiempoParaQuemarse -
            ingrediente.TiempoParaCocinarse;

        yield return new WaitForSeconds(tiempoRestante);

        if (ingredienteACocinar != ingrediente) yield break;

        ingrediente.CambiarEstadoCoccion(Ingrediente.EstadoCoccion.Quemado);

        SistemaTaparYDestapar.Instancia.IndicadorComidaQuemada(lugarCoccion());

        Debug.Log($"{ingrediente.name} se ha quemado");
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
        ingredienteACocinar = null;
        estadoActual = EstadoPreparacion.SinPreparar;
    }

    public EstadoPreparacion ObtenerEstadoDePreparacion()
    {
        return estadoActual;
    }

}

