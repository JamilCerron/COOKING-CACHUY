using System;
using System.Collections.Generic;
using UnityEngine;
using static TutorialManager;

public class TutorialBridge : MonoBehaviour
{
    [Header("REFERENCIAS DE ESCENA")]
    [SerializeField] private ClienteSpwan clienteSpwan;
    [SerializeField] private Bloqueador bloqueador;
    [SerializeField] private ObjetoArrastrable recipienteCarne;
    [SerializeField] private ObjetoArrastrable recipientePollo;
    [SerializeField] private ObjetoArrastrable recipienteHigado;
    [SerializeField] private Cuchillo cuchillo;
    [SerializeField] private TutorialInventarioListener rejillaListener;
    [SerializeField] private TutorialInventarioListener portaComandasListener;
    [SerializeField] private Olla olla;
    [SerializeField] private Sarten sarten;
    [SerializeField] private Tacho tacho;

    private readonly List<Action> desuscripciones = new();
    private readonly List<Action> desuscripcionesExtra = new();
    private Action alAnadirOlla;
    private Action alAnadirSarten;

    private void Start()
    {
        alAnadirOlla = () => { if (TutorialManager.Instancia != null) TutorialManager.Instancia.RegistrarCocinador(olla.transform); };
        alAnadirSarten = () => { if (TutorialManager.Instancia != null) TutorialManager.Instancia.RegistrarCocinador(sarten.transform); };
        if (olla != null)
            olla.OnIngredienteAnadido += alAnadirOlla;
        if (sarten != null)
            sarten.OnIngredienteAnadido += alAnadirSarten;
        desuscripcionesExtra.Add(() => { if (olla != null) olla.OnIngredienteAnadido -= alAnadirOlla; });
        desuscripcionesExtra.Add(() => { if (sarten != null) sarten.OnIngredienteAnadido -= alAnadirSarten; });

        if (RejillaCocidos.Instancia != null)
        {
            RejillaCocidos rejilla = RejillaCocidos.Instancia;
            Action alRecibir = () => Notificar(AccionEsperada.CocidoEnRejilla);
            rejilla.OnCocidoRecibido += alRecibir;
            desuscripcionesExtra.Add(() => { if (rejilla != null) rejilla.OnCocidoRecibido -= alRecibir; });
        }

        ConectarPlato();
        ConectarTimbre();
        ConectarCremas();
    }

    private void OnDestroy()
    {
        foreach (Action desuscribir in desuscripcionesExtra)
            desuscribir?.Invoke();
        desuscripcionesExtra.Clear();
    }

    private void OnEnable()
    {
        Conectar(h => Cliente.OnListoParaOrdenar += h, h => Cliente.OnListoParaOrdenar -= h, AccionEsperada.Cliente_ListoParaOrdenar);
        Conectar(h => Cliente.OnOrdenado += h, h => Cliente.OnOrdenado -= h, AccionEsperada.RegistrarPedido);
        Conectar(h => Cliente.OnEntregado += h, h => Cliente.OnEntregado -= h, AccionEsperada.EntregarPlatillo);

        Conectar(h => bloqueador.OnSeHaPulsado += h, h => bloqueador.OnSeHaPulsado -= h, AccionEsperada.PulsarBloqueador);
        Conectar(h => recipienteCarne.OnSeHaPulsado += h, h => recipienteCarne.OnSeHaPulsado -= h, AccionEsperada.PulsarRecipienteCarne);
        Conectar(h => recipientePollo.OnSeHaPulsado += h, h => recipientePollo.OnSeHaPulsado -= h, AccionEsperada.PulsarRecipientePollo);
        Conectar(h => recipienteHigado.OnSeHaPulsado += h, h => recipienteHigado.OnSeHaPulsado -= h, AccionEsperada.PulsarRecipienteHigado);

        Conectar(h => recipienteCarne.OnSeHaSoltado += h, h => recipienteCarne.OnSeHaSoltado -= h, AccionEsperada.SoltarIngredienteSobreTabla);
        Conectar(h => recipientePollo.OnSeHaSoltado += h, h => recipientePollo.OnSeHaSoltado -= h, AccionEsperada.SoltarIngredienteSobreTabla);
        Conectar(h => recipienteHigado.OnSeHaSoltado += h, h => recipienteHigado.OnSeHaSoltado -= h, AccionEsperada.SoltarIngredienteSobreTabla);

        Conectar(h => cuchillo.OnCuchilloSoltado += h, h => cuchillo.OnCuchilloSoltado -= h, AccionEsperada.SoltarCuchilloSobreIngrediente);
        Conectar(h => rejillaListener.OnInventarioLleno += h, h => rejillaListener.OnInventarioLleno -= h, AccionEsperada.LlenarRejilla);

        Conectar(h => olla.OnIngredienteAnadido += h, h => olla.OnIngredienteAnadido -= h, AccionEsperada.ColocarIngredienteEnCocinador);
        Conectar(h => sarten.OnIngredienteAnadido += h, h => sarten.OnIngredienteAnadido -= h, AccionEsperada.ColocarIngredienteEnCocinador);
        Conectar(h => olla.OnCocinadorPresionado += h, h => olla.OnCocinadorPresionado -= h, AccionEsperada.PulsarCocinador);
        Conectar(h => sarten.OnCocinadorPresionado += h, h => sarten.OnCocinadorPresionado -= h, AccionEsperada.PulsarCocinador);
        Conectar(h => olla.OnIngredienteQuemado += h, h => olla.OnIngredienteQuemado -= h, AccionEsperada.QuemarIngrediente);
        Conectar(h => sarten.OnIngredienteQuemado += h, h => sarten.OnIngredienteQuemado -= h, AccionEsperada.QuemarIngrediente);

        Conectar(h => tacho.OnIngredienteBotado += h, h => tacho.OnIngredienteBotado -= h, AccionEsperada.VaciarCocinador);
        Conectar(h => GestorDePlatillos.Instancia.OnMezclaAprobada += h, h => GestorDePlatillos.Instancia.OnMezclaAprobada -= h, AccionEsperada.AprobarMezcla);
        Conectar(h => GestorDePlatillos.Instancia.OnTiketAprobado += h, h => GestorDePlatillos.Instancia.OnTiketAprobado -= h, AccionEsperada.ColocarTiketActivo);

        Conectar(h => rejillaListener.OnIngredienteAnadido += h, h => rejillaListener.OnIngredienteAnadido -= h, AccionEsperada.IngredienteEnRejilla);
        Conectar(h => VentanillaPase.OnPedidoEnVentanilla += h, h => VentanillaPase.OnPedidoEnVentanilla -= h, AccionEsperada.EnviarVentanilla);

        if (clienteSpwan != null)
            clienteSpwan.OnPrimeraMesaActiva += AsignarMesa1;
        if (portaComandasListener != null)
        {
            portaComandasListener.OnPrimerTiketAnadido += AsignarTicket1;
            portaComandasListener.OnSegundoTiketAnadido += AsignarTicket2;
        }
        if (GestorInventario.Instancia != null)
        {
            GestorInventario.Instancia.OnPapaRepuesta += AsignarPapa;
            GestorInventario.Instancia.OnHigadoRespuesto += AsignarHigado;
        }
    }

    private void OnDisable()
    {
        foreach (Action desuscribir in desuscripciones)
            desuscribir?.Invoke();
        desuscripciones.Clear();

        if (clienteSpwan != null)
            clienteSpwan.OnPrimeraMesaActiva -= AsignarMesa1;
        if (portaComandasListener != null)
        {
            portaComandasListener.OnPrimerTiketAnadido -= AsignarTicket1;
            portaComandasListener.OnSegundoTiketAnadido -= AsignarTicket2;
        }
        if (GestorInventario.Instancia != null)
        {
            GestorInventario.Instancia.OnPapaRepuesta -= AsignarPapa;
            GestorInventario.Instancia.OnHigadoRespuesto -= AsignarHigado;
        }
    }

    private void ConectarPlato()
    {
        if (PlatoArmado.Instancia == null) return;
        Action<ArrastreCocido> alAgregar = _ => Notificar(AccionEsperada.PlatoIngrediente);
        PlatoArmado plato = PlatoArmado.Instancia;
        plato.OnItemAgregado += alAgregar;
        desuscripcionesExtra.Add(() => { if (plato != null) plato.OnItemAgregado -= alAgregar; });
    }

    private void ConectarTimbre()
    {
        TimbreServicio timbre = FindFirstObjectByType<TimbreServicio>(FindObjectsInactive.Include);
        if (timbre == null) return;
        Action alTocar = () => Notificar(AccionEsperada.TocarTimbre);
        timbre.OnTimbreTocado += alTocar;
        desuscripcionesExtra.Add(() => { if (timbre != null) timbre.OnTimbreTocado -= alTocar; });
    }

    private void ConectarCremas()
    {
        if (GestorCremas.Instancia == null) return;
        Action<TipoCrema> alAgregar = _ => Notificar(AccionEsperada.CremaEnBandeja);
        GestorCremas cremas = GestorCremas.Instancia;
        cremas.OnCremaAgregada += alAgregar;
        desuscripcionesExtra.Add(() => { if (cremas != null) cremas.OnCremaAgregada -= alAgregar; });
    }

    private void Conectar(Action<Action> suscribir, Action<Action> desuscribir, AccionEsperada accion)
    {
        Action handler = () => Notificar(accion);
        try
        {
            suscribir(handler);
        }
        catch (NullReferenceException)
        {
            Debug.LogWarning("TutorialBridge: falta una referencia para " + accion + ". Revisa el Inspector de TutorialBridge.", this);
            return;
        }
        desuscripciones.Add(() =>
        {
            try { desuscribir(handler); }
            catch (NullReferenceException) { }
        });
    }

    private static void Notificar(AccionEsperada accion)
    {
        if (TutorialManager.Instancia != null)
            TutorialManager.Instancia.VerificarContinuar(accion);
    }

    public void NotificarBotonCorte() => Notificar(AccionEsperada.PulsarBotonIrCorte);
    public void NotificarBotonCoccion() => Notificar(AccionEsperada.PulsarBotonIrCoccion);
    public void NotificarBotonEmplatado() => Notificar(AccionEsperada.PulsarBotonIrEmplatado);
    public void NotificarBotonComedor() => Notificar(AccionEsperada.PulsarBotonIrComedor);
    
    private void AsignarMesa1(SpriteRenderer mesa) { if (TutorialManager.Instancia != null) TutorialManager.Instancia.AsignarSprite(TipoSprite.Mesa1, mesa); }
    private void AsignarPapa(SpriteRenderer papa) { if (TutorialManager.Instancia != null) TutorialManager.Instancia.AsignarSprite(TipoSprite.Papa, papa); }
    private void AsignarHigado(SpriteRenderer higado) { if (TutorialManager.Instancia != null) TutorialManager.Instancia.AsignarSprite(TipoSprite.Higado, higado); }

    private void AsignarTicket1(SpriteRenderer tiket, Canvas canvas)
    {
        if (TutorialManager.Instancia == null) return;
        TutorialManager.Instancia.AsignarSprite(TipoSprite.Ticket1, tiket);
        TutorialManager.Instancia.AsignarCanvas(TipoCanvas.TextoTicket1, canvas);
        Notificar(AccionEsperada.TiketAnadido);
    }

    private void AsignarTicket2(SpriteRenderer tiket, Canvas canvas)
    {
        if (TutorialManager.Instancia == null) return;
        TutorialManager.Instancia.AsignarSprite(TipoSprite.Tiket2, tiket);
        TutorialManager.Instancia.AsignarCanvas(TipoCanvas.TextoTiket2, canvas);
        Notificar(AccionEsperada.TiketAnadido);
    }
}