using UnityEngine;
using System;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class Cliente : MonoBehaviour, IPointerClickHandler
{
    public enum EstadoCliente
    {
        BuscandoAsiento,
        ListoParaOrdenar,
        EsperandoPlatillo,
        Comiendo,
        Saliendo
    }

    enum EstadoEspera
    {
        Feliz,
        Impaciente,
        Enojado
    }
    public EstadoCliente estadoActual = EstadoCliente.BuscandoAsiento;
    private EstadoEspera estadoEsperaActual = EstadoEspera.Feliz;
    SpriteRenderer spriteRenderer;
    int tiempoBusquedaAsiento;
    [SerializeField] int tiempoEsperaPlatillo;
    [SerializeField] int numeroDeMesa;
    float tiempoTranscurrido = 0;
    public Platillos[] menusDisponible;
    public Entrada[] entradasDisponibles;

    public Platillos platilloElegido;
    public Entrada entradaElegida;

    public static event Action<int, int, int> OnSeHaOrdenadoPlatillo;

    Color colorBase;
    private Camera miCamara;

    void Awake()
    {
        miCamara = Camera.main;
        spriteRenderer = GetComponent<SpriteRenderer>();
        colorBase = spriteRenderer.color;
        tiempoBusquedaAsiento = UnityEngine.Random.Range(4, 11);
    }


    void Update()
    {
        if (estadoActual == EstadoCliente.BuscandoAsiento)
        {
            BuscandoAsiento();
        }

        if (estadoActual == EstadoCliente.EsperandoPlatillo)
        {
            EsperandoPlatillo();
        }

        else if (estadoActual == EstadoCliente.Saliendo)
        {
            Saliendo();
        }
    }

    public void ReiniciarClientePorCambioDeNivel()
    {
        if (platilloElegido != null)
        {
            GestorDePlatillos.Instancia.pedidosActivos.Remove(platilloElegido);
        }

        if (entradaElegida != null)
        {
            GestorDePlatillos.Instancia.entradasActivas.Remove(entradaElegida);
        }

        platilloElegido = null;
        entradaElegida = null;

        tiempoTranscurrido = 0;

        estadoEsperaActual = EstadoEspera.Feliz;
        tiempoBusquedaAsiento = UnityEngine.Random.Range(4, 11);

        spriteRenderer.color = colorBase;
        CambiarEstado(EstadoCliente.BuscandoAsiento);
    }
    void BuscandoAsiento()
    {
        tiempoTranscurrido += Time.deltaTime;

        if (tiempoTranscurrido >= tiempoBusquedaAsiento)
        {
            spriteRenderer.color = Color.green;

            UI.Instancia.ActualizarUIListoParaPedir(numeroDeMesa);

            CambiarEstado(EstadoCliente.ListoParaOrdenar);
        }
    }

    void OrdenarPlatilloYEntrada()
    {
        List<int> idsPlatillos = new List<int>();
        List<int> idsEntradas = new List<int>();

        foreach (Platillos platillo in menusDisponible)
        {
            idsPlatillos.Add(platillo.idPlatillo);
        }

        int idPlatilloAleatorio =
            idsPlatillos[UnityEngine.Random.Range(0, idsPlatillos.Count)];

        foreach (Platillos platillo in menusDisponible)
        {
            if (platillo.idPlatillo == idPlatilloAleatorio)
            {
                platilloElegido = platillo;
                break;
            }
        }

        int idEntradaAleatoria = 0;

        if (entradasDisponibles.Length > 0)
        {
            foreach (Entrada entrada in entradasDisponibles)
            {
                idsEntradas.Add(entrada.idEntrada);
            }

            idEntradaAleatoria =
                idsEntradas[UnityEngine.Random.Range(0, idsEntradas.Count)];

            foreach (Entrada entrada in entradasDisponibles)
            {
                if (entrada.idEntrada == idEntradaAleatoria)
                {
                    entradaElegida = entrada;
                    break;
                }
            }

            GestorDePlatillos.Instancia.entradasActivas.Add(entradaElegida);
        }

        GestorDePlatillos.Instancia.pedidosActivos.Add(platilloElegido);

        Debug.Log("El cliente va a emitir el evento");

        OnSeHaOrdenadoPlatillo?.Invoke(
            platilloElegido.idPlatillo,
            idEntradaAleatoria,
            numeroDeMesa
        );

        UI.Instancia.ActualizarUIPedidosClientes(
            platilloElegido,
            entradaElegida,
            numeroDeMesa
        );

        if (entradaElegida != null)
        {
            Debug.Log("El cliente ordenó: " + platilloElegido.name +
                      " con " + entradaElegida.name + " de entrada");
        }
        else
        {
            Debug.Log("El cliente ordenó: " + platilloElegido.name +
                      " sin entrada");
        }
    }

    void Saliendo()
    {
        if (platilloElegido != null)
        {
            GestorDePlatillos.Instancia.pedidosActivos.Remove(platilloElegido);

        }

        if (entradaElegida != null)
        {
            GestorDePlatillos.Instancia.entradasActivas.Remove(entradaElegida);
        }

        GestorInventario.Instancia.EliminarTickectActivo(numeroDeMesa);

        spriteRenderer.color = Color.white;
        CambiarEstado(EstadoCliente.BuscandoAsiento);
        UI.Instancia.ActualizarDisponibilidadIndividual(numeroDeMesa);
        Debug.Log($"El cliente abandonó la mesa {numeroDeMesa}");
    }


    void EsperandoPlatillo()
    {
        tiempoTranscurrido += Time.deltaTime;

        float tiempoRestante = tiempoEsperaPlatillo - tiempoTranscurrido;

        if (tiempoRestante <= 0)
        {
            CambiarEstado(EstadoCliente.Saliendo);
            return;
        }

        if (tiempoRestante <= 10 && estadoEsperaActual != EstadoEspera.Enojado)
        {
            spriteRenderer.color = Color.red;
            estadoEsperaActual = EstadoEspera.Enojado;
        }
        else if (tiempoRestante <= 30 && estadoEsperaActual == EstadoEspera.Feliz)
        {
            spriteRenderer.color = Color.yellow;
            estadoEsperaActual = EstadoEspera.Impaciente;
        }
    }

    public void CambiarEstado(EstadoCliente nuevoEstado)
    {
        estadoActual = nuevoEstado;
        tiempoTranscurrido = 0;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (estadoActual == EstadoCliente.ListoParaOrdenar)
        {
            TomarPedido();
        }
        else if (estadoActual == EstadoCliente.EsperandoPlatillo)
        {
            IntentarEntregarPlatillo();
        }
    }
    void TomarPedido()
    {
        OrdenarPlatilloYEntrada();
        CambiarEstado(EstadoCliente.EsperandoPlatillo);
    }

    void IntentarEntregarPlatillo()
    {
        Platillos platilloQueLlevaElJugador = GestorDePlatillos.Instancia.platilloEnMano;

        if (platilloQueLlevaElJugador == null)
        {
            Debug.Log("No tienes comida en la mano.");
            return;
        }

        if (platilloQueLlevaElJugador == platilloElegido)
        {
            Debug.Log($"¡Excelente! Entregaste {platilloElegido.nombre} a la mesa {numeroDeMesa}");

            GestorDePlatillos.Instancia.platilloEnMano = null;
            SistemaRecaudacion.Instancia.RecogerDinero((int)platilloElegido.precio);
            Saliendo();
        }
        else
        {
            Debug.Log("¡Este no es mi pedido!");
        }
    }

    public void CopiarDatosPrefab(Cliente clientePrefab_NuevoNivel)
    {
        this.tiempoEsperaPlatillo = clientePrefab_NuevoNivel.tiempoEsperaPlatillo;
        this.menusDisponible = clientePrefab_NuevoNivel.menusDisponible;
        this.entradasDisponibles = clientePrefab_NuevoNivel.entradasDisponibles;
        ReiniciarClientePorCambioDeNivel();
    }


}
