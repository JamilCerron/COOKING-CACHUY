using UnityEngine;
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
    public Platillos[] menuDisponible;

    public Platillos platilloElegido;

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
        if (estadoActual==EstadoCliente.BuscandoAsiento)
        {
            BuscandoAsiento();
        }

        if (estadoActual== EstadoCliente.EsperandoPlatillo)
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
        platilloElegido = null;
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

    void OrdenarPlatillo()
    {      
        List<int> idsPlatillos = new List<int>();

        foreach (Platillos platillo in menuDisponible)
        {
            idsPlatillos.Add(platillo.idPlatillo);
        }

        int idPlatilloAleatorio = idsPlatillos[UnityEngine.Random.Range(0, idsPlatillos.Count)];

        foreach (Platillos platillo in menuDisponible)
        {
            if (platillo.idPlatillo == idPlatilloAleatorio)
            {
                platilloElegido = platillo;
                break;
            }
        }

        GestorInventarios.Instancia.AñadirTickectActivo(idPlatilloAleatorio);
        GestorDePlatillos.Instancia.pedidosActivos.Add(platilloElegido);
        

        UI.Instancia.ActualizarUIPedidosClientes(platilloElegido, numeroDeMesa);
        Debug.Log("El cliente ordenó: " + platilloElegido.name);
    }
    void Saliendo()
    {
        if (platilloElegido != null)
        {
            GestorDePlatillos.Instancia.pedidosActivos.Remove(platilloElegido);
        }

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
        OrdenarPlatillo(); 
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
        this.menuDisponible = clientePrefab_NuevoNivel.menuDisponible;
        ReiniciarClientePorCambioDeNivel();
    }


}
