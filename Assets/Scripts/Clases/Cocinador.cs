using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public abstract class Cocinador : Inventario<Ingrediente>
    , IPointerClickHandler
    , IReceptorArrastre
    , IComportamientoArrastre
{
    //COCINADOR
    [SerializeField] private List<Sprite> sprites;
    [SerializeField] private BarraDeCoccion barraDeCoccion;
    [SerializeField] private Mezclador mezclador;
    private SpriteRenderer cocinadorRenderer;
    private Coroutine temporizador;
    private Vector3 posicionInicial;
    private bool estaArrastrando;
    protected abstract Ingrediente.Estado ObtenerEstadoFinal();

    //INGREDIENTE
    private BoxCollider2D ingredienteBox;
    private SpriteRenderer ingredienteRenderer;

    //TUTORIAL 
    public event Action OnIngredienteAnadido;
    public event Action OnCocinadorPresionado;
    public event Action OnIngredienteQuemado;


    private void Awake()
    {
        cocinadorRenderer = GetComponent<SpriteRenderer>();
    }
    private void Start()
    {
        if (GameManager.Instancia != null)
            GameManager.Instancia.OnNivelCargado += ReiniciarPorNivel;
    }

    private void OnDestroy()
    {
        if (GameManager.Instancia != null)
            GameManager.Instancia.OnNivelCargado -= ReiniciarPorNivel;
    }

    private void ReiniciarPorNivel(ConfiguracionNivel nivel)
    {
        foreach (Ingrediente ingrediente in new List<Ingrediente>(elementosAlmacenados))
        {
            if (ingrediente != null)
                Destroy(ingrediente.gameObject);
        }

        // Destapa, quita colores, detiene la cocción y vacía la lista.
        Limpiar();
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        if (estaArrastrando) return;

        if (elementosAlmacenados.Count == 0) return;

        OnCocinadorPresionado?.Invoke();
        SegundaEvaluacion();
    }

    void IComportamientoArrastre.AlIniciarArrastre()
    {
        estaArrastrando = true;
        posicionInicial = transform.position;
    }

    void IComportamientoArrastre.AlSoltar(IReceptorArrastre receptor)
    {
        if (receptor is Tacho && elementosAlmacenados.Count > 0)
        {
            Transform ingrediente = elementosAlmacenados[0].transform;

            if (receptor.ProcesarObjeto(ingrediente))
            {
                Limpiar();
            }
        }

        transform.position = posicionInicial;
        estaArrastrando = false;
    }
    public bool ProcesarObjeto(Transform objeto)
    {
        Ingrediente ingrediente = objeto.GetComponent<Ingrediente>();

        if (ingrediente == null)
            return false;

        return EvaluarAnadir(ingrediente);
    }
    private void SegundaEvaluacion()
    {
        Debug.Log("Se está ejecutando SegundaEvaluacion.");
        if (elementosAlmacenados[0].ObtenerEstado() == ObtenerEstadoFinal())
        {
            // Solo se limpia el cocinador si el mezclador aceptó el ingrediente.
            if (MoverAlMezclador())
                Limpiar();

            return;
        }

        if (elementosAlmacenados[0].ObtenerEstado() == Ingrediente.Estado.Quemado)
        {
            //MoverABasura();
            //Limpiar();
            return;
        }

        if (temporizador == null)
        {
            Debug.Log("A Cocinar");
            Cocinar();
        }
    }

    public override bool EvaluarAnadir(Ingrediente objeto)
    {
        //Debug.Log($"Olla: intento de añadir {objeto.name}. " + $"Elementos actuales: {elementosAlmacenados.Count}");

        if (elementosAlmacenados.Count == 0)
        {
            Anadir(objeto);
            OnIngredienteAnadido?.Invoke();
            return true;
        }
        else
        {
            return false;
        }
    }
    protected override void Anadir(Ingrediente ingrediente)
    {
        base.Anadir(ingrediente);

        ingredienteRenderer = ingrediente.GetComponent<SpriteRenderer>();
        ingredienteBox = ingrediente.GetComponent<BoxCollider2D>();

        OcultarIngrediente();
    }
    public void Cocinar()
    {
        //Debug.Log($"Cocinando {elementosAlmacenados[0].name}...");
        Tapar();
        temporizador = StartCoroutine(IniciarTemporizador(elementosAlmacenados[0]));
    }

    private void Tapar()
    {
        cocinadorRenderer.sprite = sprites[1];
    }
    private void Destapar()
    {
        cocinadorRenderer.sprite = sprites[0];
    }

    public void IndicadorComidaCocidaFrita()
    {
        cocinadorRenderer.color = Color.green;
    }

    public void IndicadorComidaQuemada()
    {
        cocinadorRenderer.color = new Color(0.4f, 0.22f, 0.22f, 1f);
    }

    private void CambiarColorOriginal()
    {
        cocinadorRenderer.color = Color.white;
    }
    private IEnumerator IniciarTemporizador(Ingrediente ingrediente)
    {
        float tiempoCoccion = ingrediente.TiempoParaCocinarse;
        float tiempoTranscurrido = 0f;

        barraDeCoccion.ReiniciarProgreso();

        while (tiempoTranscurrido < tiempoCoccion)
        {
            tiempoTranscurrido += Time.deltaTime;

            barraDeCoccion.ActualizarProgreso(tiempoTranscurrido, tiempoCoccion);
            yield return null;
        }

        barraDeCoccion.ActualizarProgreso(tiempoCoccion, tiempoCoccion);

        //Debug.Log($"{ingrediente.name} se ha cocido/frito");

        IndicadorComidaCocidaFrita();
        ingrediente.CambiarEstado(ObtenerEstadoFinal());

        float tiempoRestante = Mathf.Max(0f, ingrediente.TiempoParaQuemarse - tiempoCoccion);

        yield return new WaitForSeconds(tiempoRestante);

        Debug.Log($"{ingrediente.name} se ha quemado");
        OnIngredienteQuemado?.Invoke();

        IndicadorComidaQuemada();
        ingrediente.CambiarEstado(Ingrediente.Estado.Quemado);

        temporizador = null;
    }
    void MoverABasura()
    {
        elementosAlmacenados[0].GetComponent<SpriteRenderer>().enabled = true;
        SistemaColocarIngredientesOEntradas.Instancia.ColocarIngredienteEnBasura(elementosAlmacenados[0].transform);

        Debug.Log($"Ingrediente {elementosAlmacenados[0].name} movido a la basura");
    }

    private bool MoverAlMezclador()
    {
        Ingrediente ingrediente = elementosAlmacenados[0];

        if (!mezclador.EvaluarAnadir(ingrediente.transform))    
        {
            Debug.LogWarning("El mezclador no tiene espacio libre.");
            return false;
        }

        ingredienteRenderer.enabled = true;

        Debug.Log($"Ingrediente {ingrediente.name} movido al mezclador");
        return true;
    }
    public override void Limpiar()
    {
        Destapar();
        CambiarColorOriginal();
        barraDeCoccion.ReiniciarProgreso();

        if (temporizador != null)
        {
            StopCoroutine(temporizador);
            temporizador = null;
        }
        base.Limpiar();
    }

    private void OcultarIngrediente()
    {
        ingredienteRenderer.enabled = false;
        ingredienteBox.enabled = false;
    }
}