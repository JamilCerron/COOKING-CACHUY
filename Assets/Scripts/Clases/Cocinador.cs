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
    [SerializeField] private List<Sprite> sprites;
    [SerializeField] private BarraDeCoccion barraDeCoccion;
    [SerializeField] private Mezclador mezclador;
    [SerializeField] private Tacho tachoCoccion;
    private SpriteRenderer cocinadorRenderer;
    private Coroutine temporizador;
    private Vector3 posicionInicial;
    private bool estaArrastrando;
    protected abstract Ingrediente.Estado ObtenerEstadoFinal();
    protected virtual float ReduccionTiempoCoccion => 0f;

    private BoxCollider2D ingredienteBox;
    private SpriteRenderer ingredienteRenderer;

    public event Action OnIngredienteAnadido;
    public Ingrediente ContenidoActual => elementosAlmacenados.Count > 0 ? elementosAlmacenados[0] : null;
    public bool Cocinando => temporizador != null;
    public event Action OnCocinadorPresionado;
    public event Action OnIngredienteQuemado;

    [Header("AUDIO GENERAL")]
    [SerializeField] protected ReproductorSFX reproductor;
    [SerializeField] private AudioClip clip_cocinar;
    [SerializeField] private AudioClip clip_tapar;
    [SerializeField] private AudioClip clip_destapar;
    [SerializeField] private AudioClip clip_comidaLista;
    [SerializeField] private AudioClip clip_comidaSeQuema;

    private void Awake()
    {
        cocinadorRenderer = GetComponent<SpriteRenderer>();
    }
    private void Start()
    {
        if (GameManager.Instancia != null)
        {
            GameManager.Instancia.OnNivelCargado += ReiniciarPorNivel;
            GameManager.Instancia.OnLimpiarPartida += VaciarAlReiniciar;
        }
    }

    private void OnDestroy()
    {
        if (GameManager.Instancia != null)
        {
            GameManager.Instancia.OnNivelCargado -= ReiniciarPorNivel;
            GameManager.Instancia.OnLimpiarPartida -= VaciarAlReiniciar;
        }
    }

    private void VaciarAlReiniciar() => ReiniciarPorNivel(null);

    private void ReiniciarPorNivel(ConfiguracionNivel nivel)
    {
        foreach (Ingrediente ingrediente in new List<Ingrediente>(elementosAlmacenados))
        {
            if (ingrediente != null)
                Destroy(ingrediente.gameObject);
        }

        Limpiar();
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        if (!TutorialManager.Permite(TutorialManager.Zona.CocinaPulsar)) return;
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
            if (MoverAlMezclador())
                Limpiar();

            return;
        }

        if (elementosAlmacenados[0].ObtenerEstado() == Ingrediente.Estado.Quemado)
        {
            if (MoverAlMezclador())
                Limpiar();
            return;
        }

        if (temporizador == null)
        {
            Cocinar();
        }
    }

    public override bool EvaluarAnadir(Ingrediente objeto)
    {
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
        Tapar();
        temporizador = StartCoroutine(IniciarTemporizador(elementosAlmacenados[0]));
    }

    private void BotarComidaQuemada()
    {
        if (elementosAlmacenados.Count == 0) return;
        Transform ingrediente = elementosAlmacenados[0].transform;

        if (tachoCoccion == null) tachoCoccion = BuscarTachoCoccion();

        if (tachoCoccion != null) tachoCoccion.ProcesarObjeto(ingrediente);
        else Destroy(ingrediente.gameObject);

        Limpiar();
    }

    private static Tacho BuscarTachoCoccion()
    {
        Tacho[] tachos = FindObjectsByType<Tacho>(FindObjectsSortMode.None);
        foreach (Tacho t in tachos)
            if (t.name.Contains("Coccion")) return t;
        return tachos.Length > 0 ? tachos[0] : null;
    }

    private void Tapar()
    {
        Debug.Log("Tapando");
        reproductor.ReproducirSFX_Corto(clip_tapar);
        cocinadorRenderer.sprite = sprites[1];
    }
    private void Destapar()
    {
        Debug.Log("Destapando");
        reproductor.ReproducirSFX_Corto(clip_destapar);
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
        if(clip_cocinar!=null) reproductor.ReproducirLoop_Sarten(clip_cocinar);

        float tiempoCoccion = Mathf.Max(0.5f, ingrediente.TiempoParaCocinarse - ReduccionTiempoCoccion);
        float tiempoTranscurrido = 0f;

        barraDeCoccion.ReiniciarProgreso();

        while (tiempoTranscurrido < tiempoCoccion)
        {
            tiempoTranscurrido += Time.deltaTime;

            barraDeCoccion.ActualizarProgreso(tiempoTranscurrido, tiempoCoccion);
            yield return null;
        }
        reproductor.ReproducirSFX_Corto(clip_comidaLista);

        barraDeCoccion.ActualizarProgreso(tiempoCoccion, tiempoCoccion);

        IndicadorComidaCocidaFrita();
        ingrediente.CambiarEstado(ObtenerEstadoFinal());

        float tiempoRestante = Mathf.Max(0f, ingrediente.TiempoParaQuemarse - ingrediente.TiempoParaCocinarse);

        float tiempoEnEspera = 0f;
        while (tiempoEnEspera < tiempoRestante)
        {
            tiempoEnEspera += Time.deltaTime;
            barraDeCoccion.ActualizarEspera(tiempoEnEspera, tiempoRestante);
            yield return null;
        }

        reproductor.ReproducirSFX_Corto(clip_comidaSeQuema);
        Debug.Log($"{ingrediente.name} se ha quemado");
        OnIngredienteQuemado?.Invoke();

        IndicadorComidaQuemada();
        barraDeCoccion.MarcarQuemado();
        ingrediente.CambiarEstado(Ingrediente.Estado.Quemado);

        temporizador = null;

        reproductor.DetenerLoop_Sarten();
    }
    private bool MoverAlMezclador()
    {
        Ingrediente ingrediente = elementosAlmacenados[0];

        if (RejillaCocidos.Instancia != null && !RejillaCocidos.Instancia.HayLugar)
        {
            AvisoFlotante.Mostrar("¡Rejilla llena!", transform.position + Vector3.up, new Color(0.9f, 0.2f, 0.2f));
            return false;
        }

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
        if (elementosAlmacenados.Count == 0) return;
        reproductor.DetenerLoop_Sarten();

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