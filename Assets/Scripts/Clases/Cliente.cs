using System;
using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(ClienteAnimacion))]
public class Cliente : MonoBehaviour
{
    public enum EstadoEspera
    {
        BuscandoAsiento,
        ListoParaOrdenar,
        EsperandoPlatillo,
        Comiendo,
        Saliendo
    }

    public enum EstadoEmocional
    {
        Feliz,
        Impaciente,
        Enojado
    }

    [Header("MESAS")]
    [SerializeField] private Vector3 posicionInicial;
    [SerializeField] private Transform mesaObjetivo;
    [SerializeField] private int numeroMesa;

    [Space(10)]
    [Header("PEDIDOS")]
    [SerializeField] private Platillo[] platillosPedibles;
    [SerializeField] private Entrada[] entradasPedibles;

    [Space(10)]
    [Header("TIEMPOS DE ESPERA")]
    [SerializeField] private int tiempoBusquedaAsiento;
    [SerializeField] private int tiempoEsperaPlatillo;
    [SerializeField] private float penalizacionPedidoEquivocado = 8f;

    [Space(10)]
    [Header("TUTORIAL")]
    [SerializeField] private bool Autoiniciable = true;

    [Space(10)]
    [Header("VISUALIZACIÓN")]
    [SerializeField] private List<Sprite> clientesSpr;
    private ClienteAnimacion animacion;

    [Header("A*")]
    private Seeker seeker;

    [Space(10)]
    [Header("SOLO LECTURA")]
    [SerializeField] private EstadoEspera estadoDeEsperaActual = EstadoEspera.BuscandoAsiento;
    [SerializeField] private EstadoEmocional estadoEmocionalActual = EstadoEmocional.Feliz;

    private Camera miCamara;

    private Platillo platilloElegido;
    private Entrada entradaElegida;
    [HideInInspector] public int ajusteDePago;

    public int NumeroMesa => numeroMesa;
    public Platillo PlatilloPedido => platilloElegido;
    public Entrada EntradaPedida => entradaElegida;

    private Coroutine corrutinaMovimiento;
    private Coroutine corrutinaSaliendo;

    float tiempoTranscurrido = 0;
    public const string TextoMesaDisponible = "Mesa\ndisponible";

    public static event Action<int, int?, int> OnSeHaOrdenado;
    public static event Action<int, string> OnDialogoClienteActualizado;
    public static event Action<int> OnPlatilloEntregado;
    public static event Action<GameObject, Transform> OnClienteDestruido;

    public static event Action OnListoParaOrdenar;
    public static event Action OnOrdenado;
    public static event Action OnEntregado;

    [Header("AUDIO")]
    private ReproductorSFX reproductor;
    private AudioClip clip_pedidoEntregado;
    private AudioClip clip_cobrandoPedido;
    private AudioClip clip_tomandoPedido;
    private AudioClip clip_impaciente;
    private AudioClip clip_globoPedido;

    void Awake()
    {
        animacion = GetComponent<ClienteAnimacion>();

        miCamara = Camera.main;
        seeker = GetComponent<Seeker>();
    }

    void Start()
    {
        if (!Autoiniciable) return;
    }

    public void Configurar(Transform mesa, int numero, ReproductorSFX reproductorSFX, AudioClip pedidoEntregado,
        AudioClip cobrandoPedido, AudioClip tomarPedido, AudioClip impaciente, AudioClip globoPedido)
    {
        posicionInicial = transform.position;
        mesaObjetivo = mesa;
        numeroMesa = numero;
        reproductor = reproductorSFX;
        clip_pedidoEntregado = pedidoEntregado;
        clip_cobrandoPedido = cobrandoPedido;
        clip_tomandoPedido = tomarPedido;
        clip_impaciente = impaciente;
        clip_globoPedido = globoPedido;
        animacion.ElegirPersonajeAleatorio();
    }
    public void EstablecerEsperaPlatillo(float segundos)
    {
        if (segundos > 0f) tiempoEsperaPlatillo = Mathf.RoundToInt(segundos);
    }

    public void ActivarAutoiniciable()
    {
        Autoiniciable = true;
    }
    public static void NotificarMesaDisponible(int numeroMesa)
    {
        OnDialogoClienteActualizado?.Invoke(numeroMesa, TextoMesaDisponible);
    }
    void Update()
    {
        if (!Autoiniciable) return;
        switch (estadoDeEsperaActual)
        {
            case EstadoEspera.BuscandoAsiento:
                if (corrutinaMovimiento == null)
                    corrutinaMovimiento = StartCoroutine(BuscarAsiento());
                break;

            case EstadoEspera.EsperandoPlatillo: EsperarPlatillo(); break;

            case EstadoEspera.Saliendo:
                if (corrutinaSaliendo == null)
                    corrutinaSaliendo = StartCoroutine(Salir());
                break;
        }
    }

    private IEnumerator BuscarAsiento()
    {
        yield return StartCoroutine(MoverAMesa(mesaObjetivo.position));

        animacion.Sentarse(mesaObjetivo);

        CambiarEstado(EstadoEspera.ListoParaOrdenar);
        OnDialogoClienteActualizado?.Invoke(numeroMesa, "¡Listo para\npedir!");

        corrutinaMovimiento = null;
    }

    private IEnumerator MoverAMesa(Vector3 destino)
    {
        animacion.Caminar(true);

        Path rutaCalculada = null;

        seeker.StartPath(transform.position, destino, ruta => rutaCalculada = ruta);
        yield return new WaitUntil(() => rutaCalculada != null);

        if (rutaCalculada.error)
        {
            Debug.LogError("No se pudo encontrar una ruta hacia la mesa.");
            animacion.Caminar(false);
            yield break;
        }

        List<Vector3> puntos = rutaCalculada.vectorPath;

        for (int i = 0; i < puntos.Count; i++)
        {
            Vector3 posicionInicial = transform.position;
            Vector3 posicionFinal = puntos[i];

            float distancia = Vector3.Distance(posicionInicial, posicionFinal);
            float duracion = distancia / 2f;
            float tiempo = 0f;

            while (tiempo < duracion)
            {
                tiempo += Time.deltaTime;

                float progreso = tiempo / duracion;

                transform.position = Vector3.Lerp(
                    posicionInicial,
                    posicionFinal,
                    progreso
                );

                yield return null;
            }

            transform.position = posicionFinal;
        }

        float restante = Vector2.Distance(transform.position, destino);
        if (restante > 0.01f)
        {
            Vector3 desde = transform.position;
            Vector3 hasta = new Vector3(destino.x, destino.y, desde.z);
            float duracionTramo = restante / 2f;
            float t = 0f;
            while (t < duracionTramo)
            {
                t += Time.deltaTime;
                transform.position = Vector3.Lerp(desde, hasta, t / duracionTramo);
                yield return null;
            }
            transform.position = hasta;
        }

        animacion.Caminar(false);
    }

    private void OnDestroy()
    {
        OnClienteDestruido?.Invoke(gameObject, mesaObjetivo);
    }

    void EsperarPlatillo()
    {
        tiempoTranscurrido += Time.deltaTime;
        float tiempoRestante = tiempoEsperaPlatillo - tiempoTranscurrido;

        if (tiempoRestante <= 0)
        {
            CambiarEstado(EstadoEspera.Saliendo);
            return;
        }

        if (tiempoRestante <= 10 && estadoEmocionalActual != EstadoEmocional.Enojado)
        {
            estadoEmocionalActual = EstadoEmocional.Enojado;
            animacion.CambiarEmocion(estadoEmocionalActual);
        }
        else if (tiempoRestante <= 30 && estadoEmocionalActual == EstadoEmocional.Feliz)
        {
            estadoEmocionalActual = EstadoEmocional.Impaciente;
            reproductor.ReproducirSFX_Corto(clip_impaciente);
            animacion.CambiarEmocion(estadoEmocionalActual);
        }
    }
    IEnumerator Salir()
    {
        GestorDePlatillos.Instancia.LiberarPedido(platilloElegido, entradaElegida);

        PortaComandas.Instancia.EliminarTicket(numeroMesa);

        OnDialogoClienteActualizado?.Invoke(numeroMesa, TextoMesaDisponible);

        yield return StartCoroutine(animacion.Levantarse());
        animacion.MirarIzquierda(true);
        yield return StartCoroutine(MoverAMesa(posicionInicial));
        corrutinaSaliendo = null;
        Destroy(gameObject);
    }

    T ElegirAleatorio<T>(T[] opciones)
    {
        if (opciones.Length == 0) return default;
        return opciones[UnityEngine.Random.Range(0, opciones.Length)];
    }
    public void Ordenar()
    {
        if (estadoDeEsperaActual != EstadoEspera.ListoParaOrdenar) return;

        reproductor.ReproducirSFX_Corto(clip_tomandoPedido);
        OnOrdenado?.Invoke();

        platilloElegido = ElegirAleatorio(platillosPedibles);
        entradaElegida = ElegirAleatorio(entradasPedibles);
        if (TutorialManager.Instancia != null && TutorialManager.Instancia.enTutorial)
        {
            Entrada entradaTutorial = TutorialManager.Instancia.EntradaTutorial();
            if (entradaTutorial != null)
                entradaElegida = entradaTutorial;
        }

        int? idEntrada = entradaElegida != null ? entradaElegida.idEntrada : null;

        OnSeHaOrdenado?.Invoke(platilloElegido.idPlatillo, idEntrada, numeroMesa);

        GestorDePlatillos.Instancia.AnadirPlatillo(platilloElegido);

        if (entradaElegida != null)
            GestorDePlatillos.Instancia.AnadirEntrada(entradaElegida);

        string textoPedido = entradaElegida != null
            ? $"{platilloElegido.name}\ncon {entradaElegida.name}\nS/{platilloElegido.precio}"
            : $"{platilloElegido.name}\nS/{platilloElegido.precio}";

        OnDialogoClienteActualizado?.Invoke(numeroMesa, textoPedido);

        CambiarEstado(EstadoEspera.EsperandoPlatillo);
    }
    public void IntentarRecibirPedido()
    {
        if (estadoDeEsperaActual != EstadoEspera.EsperandoPlatillo) return;

        Platillo platilloQueLlevaElJugador = GestorDePlatillos.Instancia.platilloEnMano;

        if (platilloQueLlevaElJugador == null)
        {
            Debug.Log("No tienes comida en la mano.");
            return;
        }

        if (platilloQueLlevaElJugador == platilloElegido)
        {
            Debug.Log($"¡Excelente! Entregaste {platilloElegido.name} a la mesa {numeroMesa}");

            GestorDePlatillos.Instancia.platilloEnMano = null;
            OnPlatilloEntregado?.Invoke(Mathf.Max(0, (int)platilloElegido.precio + ajusteDePago));
            OnEntregado?.Invoke();
            CambiarEstado(EstadoEspera.Comiendo);
            animacion.EmpezarAComer();
            StartCoroutine(EsperarEntregaYRetirarse());
        }
        else
        {
            Debug.Log("¡Este no es mi pedido!");
            tiempoTranscurrido += penalizacionPedidoEquivocado;
            AvisoFlotante.Mostrar("¡Esto no es lo que pedí!", transform.position + Vector3.up * 1.2f, new Color(0.9f, 0.2f, 0.2f));
        }
    }
    private IEnumerator EsperarEntregaYRetirarse()
    {
        if (reproductor != null && clip_pedidoEntregado != null)
        {
            reproductor.ReproducirSFX_Corto(clip_pedidoEntregado);
            if (clip_pedidoEntregado.length > 0f)
            {
                yield return new WaitForSeconds(clip_pedidoEntregado.length);
            }
        }

        if (reproductor != null && clip_cobrandoPedido != null)
        {
            reproductor.ReproducirSFX_Corto(clip_cobrandoPedido);
        }

        CambiarEstado(EstadoEspera.Saliendo);
    }
    public void CopiarDatosPrefab(Cliente clientePrefab_NuevoNivel)
    {
        this.tiempoEsperaPlatillo = clientePrefab_NuevoNivel.tiempoEsperaPlatillo;
        this.platillosPedibles = clientePrefab_NuevoNivel.platillosPedibles;
        this.entradasPedibles = clientePrefab_NuevoNivel.entradasPedibles;
        ReiniciarClientePorCambioDeNivel();
    }
    public void ReiniciarClientePorCambioDeNivel()
    {
        if (platilloElegido != null)
        {
            GestorDePlatillos.Instancia.platillosActivos.Remove(platilloElegido);
        }

        if (entradaElegida != null)
        {
            GestorDePlatillos.Instancia.entradasActivas.Remove(entradaElegida);
        }

        platilloElegido = null;
        entradaElegida = null;

        tiempoTranscurrido = 0;

        estadoEmocionalActual = EstadoEmocional.Feliz;
        tiempoBusquedaAsiento = UnityEngine.Random.Range(4, 11);

        animacion.Reiniciar();
        corrutinaSaliendo = null;
        CambiarEstado(EstadoEspera.BuscandoAsiento);
    }
    private void CambiarEstado(EstadoEspera nuevoEstado)
    {
        estadoDeEsperaActual = nuevoEstado;
        tiempoTranscurrido = 0;

        if (nuevoEstado == EstadoEspera.ListoParaOrdenar)
        {
            OnListoParaOrdenar?.Invoke();
            return;
        }
        if (nuevoEstado == EstadoEspera.BuscandoAsiento)
        {
            return;
        }
        if (nuevoEstado == EstadoEspera.EsperandoPlatillo)
        {
            reproductor.ReproducirSFX_Corto(clip_globoPedido);
        }
    }

    public EstadoEspera ObtenerEstadoEspera()
    {
        return estadoDeEsperaActual;
    }

}