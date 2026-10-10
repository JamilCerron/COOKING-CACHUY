using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
public abstract class Cocinador : Recipiente
{
    [SerializeField] private List<Sprite> sprites;
    private SpriteRenderer spriteRenderer;
    private Coroutine temporizador;
    public override void OnPointerClick(PointerEventData eventData)
    {
        if (!ingredienteAlmacenado) return;
        Evaluar();
    }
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
        Debug.Log($"Cocinando {ingredienteAlmacenado.name}...");
        Tapar();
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

    private void CambiarColorOriginal()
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

        temporizador = null;
    }

    private void Evaluar()
    {
        Debug.Log("Entramos");
        if (ingredienteAlmacenado.estadoActual == ObtenerEstadoFinal())
        {
            Debug.Log("A Mezclador");
            MoverAlMezclador();
            Limpiar();
            return;
        }

        if (ingredienteAlmacenado.estadoActual == Ingrediente.Estado.Quemado)
        {
            Debug.Log("A Basura");
            MoverABasura();
            Limpiar();
            return;
        }

        if (temporizador == null)
        {
            Debug.Log("A Cocinar");
            Cocinar();
        }   
    }

    void MoverABasura()
    {
        ingredienteAlmacenado.GetComponent<SpriteRenderer>().enabled = true;
        SistemaColocarIngredientesOEntradas.Instancia.ColocarIngredienteEnBasura(ingredienteAlmacenado.transform);

        Debug.Log($"Ingrediente {ingredienteAlmacenado.name} movido a la basura");
    }
    void MoverAlMezclador()
    {
        ingredienteAlmacenado.GetComponent<SpriteRenderer>().enabled = true;
        SistemaColocarIngredientesOEntradas.Instancia.ColocarIngredienteEnMezclador(ingredienteAlmacenado.transform);
        GestorDePlatillos.Instancia.listaIngredientesEnMezclador.Add(ingredienteAlmacenado.GetComponent<Ingrediente>());

        Debug.Log($"Ingrediente {ingredienteAlmacenado.name} movido al mezclador");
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
        base.Limpiar();
    }

    private void OcultarIngrediente(Ingrediente ingrediente)
    {
        ingrediente.GetComponent<SpriteRenderer>().enabled = false;
        ingrediente.GetComponent<BoxCollider2D>().enabled = false;
    }
}

