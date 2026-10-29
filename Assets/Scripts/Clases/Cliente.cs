using UnityEngine;
using System;
using UnityEngine.EventSystems;

public class Cliente : MonoBehaviour, IPointerClickHandler
{
    public enum EstadoDeEspera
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

    [Header("CONFIGURACIÓN")]
    [SerializeField] private int numeroDeMesa;
    [SerializeField] private Platillo[] platillosPedibles;
    [SerializeField] private Entrada[] entradasPedibles;

    [SerializeField] private int tiempoBusquedaAsiento;
    [SerializeField] private int tiempoEsperaPlatillo;

    [SerializeField] private bool Autoiniciable = true;

    [Header("SOLO DE LECTURA")]
    [SerializeField] private EstadoDeEspera estadoDeEsperaActual = EstadoDeEspera.BuscandoAsiento;
    [SerializeField] private EstadoEmocional estadoEmocionalActual = EstadoEmocional.Feliz;

    private SpriteRenderer spriteRenderer;
    private Color colorBase;

    private Camera miCamara;

    private Platillo platilloElegido;
    private Entrada entradaElegida;


    float tiempoTranscurrido = 0; //DEBERIA IRSE

    public static event Action<int, int?, int> OnSeHaOrdenado;
    public static event Action<int, string> OnDialogoClienteActualizado;
    public static event Action<int> OnPlatilloEntregado;

    //TUTORIAL
    public event Action OnListoParaOrdenar;
    public event Action OnOrdenado;
    public event Action OnEntregado;

    void Awake()
    {
        //tiempoBusquedaAsiento = UnityEngine.Random.Range(4, 11);

        spriteRenderer = GetComponent<SpriteRenderer>();
        colorBase = spriteRenderer.color;

        miCamara = Camera.main;
    }

    void Start()
    {
        if (!Autoiniciable) return;
        OnDialogoClienteActualizado?.Invoke(numeroDeMesa, $"Mesa\ndisponible");
    }
    public void ActivarAutoiniciable()
    {
        Autoiniciable = true;
    }
    void Update()
    {
        if (!Autoiniciable) return;
        switch (estadoDeEsperaActual)
        {
            case EstadoDeEspera.BuscandoAsiento: BuscarAsiento(); break;
            case EstadoDeEspera.EsperandoPlatillo: EsperarPlatillo(); break;
            case EstadoDeEspera.Saliendo: Salir(); break;
        }
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        switch (estadoDeEsperaActual)
        {
            case EstadoDeEspera.ListoParaOrdenar: Ordenar(); break;
            case EstadoDeEspera.EsperandoPlatillo: IntentarRecibirPedido(); break;
        }
    }

    //ESTADOS
    void BuscarAsiento()
    {
        tiempoTranscurrido += Time.deltaTime;

        if (tiempoTranscurrido >= tiempoBusquedaAsiento)
        {
            spriteRenderer.color = Color.green;
            CambiarEstado(EstadoDeEspera.ListoParaOrdenar);
            OnDialogoClienteActualizado?.Invoke(numeroDeMesa, "¡Listo para\npedir!"); 
        }
    }
    void EsperarPlatillo()
    {
        tiempoTranscurrido += Time.deltaTime;

        float tiempoRestante = tiempoEsperaPlatillo - tiempoTranscurrido;

        if (tiempoRestante <= 0)
        {
            CambiarEstado(EstadoDeEspera.Saliendo);
            return;
        }

        if (tiempoRestante <= 10 && estadoEmocionalActual != EstadoEmocional.Enojado)
        {
            spriteRenderer.color = Color.red;
            estadoEmocionalActual = EstadoEmocional.Enojado;
        }
        else if (tiempoRestante <= 30 && estadoEmocionalActual == EstadoEmocional.Feliz)
        {
            spriteRenderer.color = Color.yellow;
            estadoEmocionalActual = EstadoEmocional.Impaciente;
        }
    }
    void Salir()
    {
        if (platilloElegido != null)
        {
            GestorDePlatillos.Instancia.platillosActivos.Remove(platilloElegido);
        }

        if (entradaElegida != null)
        {
            GestorDePlatillos.Instancia.entradasActivas.Remove(entradaElegida);
        }

        GestorInventario.Instancia.EliminarTickectActivo(numeroDeMesa);

        spriteRenderer.color = Color.white;
        CambiarEstado(EstadoDeEspera.BuscandoAsiento);
        OnDialogoClienteActualizado?.Invoke(numeroDeMesa, $"Mesa\ndisponible");
    }

    //ACCIONES
    T ElegirAleatorio<T>(T[] opciones)
    {
        if (opciones.Length == 0) return default;
        return opciones[UnityEngine.Random.Range(0, opciones.Length)];
    }
    void Ordenar()
    {
        OnOrdenado?.Invoke();

        platilloElegido = ElegirAleatorio(platillosPedibles);
        entradaElegida = ElegirAleatorio(entradasPedibles);

        int? idEntrada = entradaElegida != null ? entradaElegida.idEntrada : null;

        OnSeHaOrdenado?.Invoke(platilloElegido.idPlatillo, idEntrada, numeroDeMesa);

        GestorDePlatillos.Instancia.AnadirPlatillo(platilloElegido);

        string textoPedido = entradaElegida != null
            ? $"{platilloElegido.name}\ncon {entradaElegida.name}\nS/{platilloElegido.precio}"
            : $"{platilloElegido.name}\nS/{platilloElegido.precio}";

        OnDialogoClienteActualizado?.Invoke(numeroDeMesa, textoPedido);

        CambiarEstado(EstadoDeEspera.EsperandoPlatillo);
    }
    void IntentarRecibirPedido()
    {
        Platillo platilloQueLlevaElJugador = GestorDePlatillos.Instancia.platilloEnMano;

        if (platilloQueLlevaElJugador == null)
        {
            Debug.Log("No tienes comida en la mano.");
            return;
        }

        if (platilloQueLlevaElJugador == platilloElegido)
        {
            Debug.Log($"¡Excelente! Entregaste {platilloElegido.name} a la mesa {numeroDeMesa}");

            GestorDePlatillos.Instancia.platilloEnMano = null;
            OnPlatilloEntregado?.Invoke((int)platilloElegido.precio);
            OnEntregado?.Invoke();
            Salir();
        }
        else
        {
            Debug.Log("¡Este no es mi pedido!");
        }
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

        spriteRenderer.color = colorBase;
        CambiarEstado(EstadoDeEspera.BuscandoAsiento);
    }
    private void CambiarEstado(EstadoDeEspera nuevoEstado)
    {
        estadoDeEsperaActual = nuevoEstado;
        tiempoTranscurrido = 0;

        if(nuevoEstado == EstadoDeEspera.ListoParaOrdenar)
        {
            spriteRenderer.enabled = true;
            OnListoParaOrdenar?.Invoke();
            return;
        }
        if (nuevoEstado == EstadoDeEspera.BuscandoAsiento)
        {
            spriteRenderer.enabled = false;
            return;
        }


    }

}
