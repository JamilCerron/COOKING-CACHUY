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

    // Lista para desuscribir dinámicamente sin crear 20 métodos
    private readonly List<Action> desuscripciones = new();

    private void OnEnable()
    {
        // 1. Conexiones directas Accion -> TutorialManager (1 línea por evento)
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

        // 2. Eventos que además pasan referencias (se mantienen con métodos dedicados)
        clienteSpwan.OnPrimeraMesaActiva += AsignarMesa1;
        portaComandasListener.OnPrimerTiketAnadido += AsignarTicket1;
        portaComandasListener.OnSegundoTiketAnadido += AsignarTicket2;
        GestorInventario.Instancia.OnPapaRepuesta += AsignarPapa;
        GestorInventario.Instancia.OnHigadoRespuesto += AsignarHigado;
    }

    private void OnDisable()
    {
        foreach (Action desuscribir in desuscripciones)
            desuscribir?.Invoke();
        desuscripciones.Clear();

        clienteSpwan.OnPrimeraMesaActiva -= AsignarMesa1;
        portaComandasListener.OnPrimerTiketAnadido -= AsignarTicket1;
        portaComandasListener.OnSegundoTiketAnadido -= AsignarTicket2;
        GestorInventario.Instancia.OnPapaRepuesta -= AsignarPapa;
        GestorInventario.Instancia.OnHigadoRespuesto -= AsignarHigado;
    }

    private void Conectar(Action<Action> suscribir, Action<Action> desuscribir, AccionEsperada accion)
    {
        Action handler = () => TutorialManager.Instancia.VerificarContinuar(accion);
        suscribir(handler);
        desuscripciones.Add(() => desuscribir(handler));
    }

    // Métodos públicos para botones UI (OnClick en el Inspector)
    public void NotificarBotonCorte() => TutorialManager.Instancia.VerificarContinuar(AccionEsperada.PulsarBotonIrCorte);
    public void NotificarBotonCoccion() => TutorialManager.Instancia.VerificarContinuar(AccionEsperada.PulsarBotonIrCoccion);
    public void NotificarBotonEmplatado() => TutorialManager.Instancia.VerificarContinuar(AccionEsperada.PulsarBotonIrEmplatado);
    public void NotificarBotonComedor() => TutorialManager.Instancia.VerificarContinuar(AccionEsperada.PulsarBotonIrComedor);
    
    // Métodos con datos
    private void AsignarMesa1(SpriteRenderer mesa) => TutorialManager.Instancia.AsignarSprite(TipoSprite.Mesa1, mesa);
    private void AsignarPapa(SpriteRenderer papa) => TutorialManager.Instancia.AsignarSprite(TipoSprite.Papa, papa);
    private void AsignarHigado(SpriteRenderer higado) => TutorialManager.Instancia.AsignarSprite(TipoSprite.Higado, higado);

    private void AsignarTicket1(SpriteRenderer tiket, Canvas canvas)
    {
        TutorialManager.Instancia.AsignarSprite(TipoSprite.Ticket1, tiket);
        TutorialManager.Instancia.AsignarCanvas(TipoCanvas.TextoTicket1, canvas);
        TutorialManager.Instancia.VerificarContinuar(AccionEsperada.TiketAnadido);
    }

    private void AsignarTicket2(SpriteRenderer tiket, Canvas canvas)
    {
        TutorialManager.Instancia.AsignarSprite(TipoSprite.Tiket2, tiket);
        TutorialManager.Instancia.AsignarCanvas(TipoCanvas.TextoTiket2, canvas);
        TutorialManager.Instancia.VerificarContinuar(AccionEsperada.TiketAnadido);
    }
}