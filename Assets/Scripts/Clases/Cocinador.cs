using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
public abstract class Cocinador : Recipiente
{
    public enum EstadoPreparacion {SinPreparar, Preparando}
    protected EstadoPreparacion estadoActual = EstadoPreparacion.SinPreparar;
    [SerializeField] private List<Sprite> sprites;
    private SpriteRenderer spriteRenderer;
    private Coroutine temporizador;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    public override void AgregarNuevoIngrediente(Ingrediente ingrediente)
    {
        base.AgregarNuevoIngrediente(ingrediente);
        OcultarIngrediente(ingrediente);
    }
    public void Cocinar()
    {
        if (!ingredienteAlmacenado)
        {
            Debug.Log($"No hay ingrediente en {this.name}"); return;
        }

        Debug.Log($"Cocinando {ingredienteAlmacenado.name}...");
        Tapar();
        estadoActual = EstadoPreparacion.Preparando;
        temporizador = StartCoroutine(IniciarTemporizador(ingredienteAlmacenado));
    }

    private void Tapar()
    {
        spriteRenderer.sprite = sprites[1];
    }
    private void Destapar()
    {
        spriteRenderer.sprite = sprites[0];
    }

    public void IndicadorComidaCocidaFrita()
    {
        spriteRenderer.color = Color.green;
    }

    public void IndicadorComidaQuemada()
    {
        spriteRenderer.color = new Color(0.2f, 0.2f, 0.2f, 1f);
    }

    private void  CambiarColorOriginal()
    {
        spriteRenderer.color = Color.white;
    }
    private IEnumerator IniciarTemporizador(Ingrediente ingrediente)
    {
        yield return new WaitForSeconds(ingrediente.TiempoParaCocinarse);
        Debug.Log($"{ingrediente.name} se ha cocido/frito");
        IndicadorComidaCocidaFrita();
        ingrediente.CambiarEstado(ObtenerEstadoFinal());
        
        float tiempoRestante =
            ingrediente.TiempoParaQuemarse -
            ingrediente.TiempoParaCocinarse;

        yield return new WaitForSeconds(tiempoRestante);
        Debug.Log($"{ingrediente.name} se ha quemado");
        IndicadorComidaQuemada();
        ingrediente.CambiarEstado(Ingrediente.Estado.Quemado);
    }

    public override void Limpiar()
    {
        Destapar();
        CambiarColorOriginal();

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

