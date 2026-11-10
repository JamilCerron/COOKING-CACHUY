
using Unity.VisualScripting;
using UnityEngine;
using static GameManager;

public class Eventos : MonoBehaviour
{
    [Header("SISTEMAS")]
    [SerializeField] private SistemaRecaudacion sistemaRecaudacion;
    [SerializeField] private SistemaPedidos sistemaPedidos;
    [SerializeField] private SistemaTemporizadorDeJuego temporizador;
    [SerializeField] private HUD hud;
    [SerializeField] private ClienteSpwan clienteSpwan;

    [Header("TUTORIAL")]
    //[SerializeField] private Cliente cliente;
    [SerializeField] private Bloqueador bloqueador;
    [SerializeField] private ObjetoArrastrable recipienteCarne;
    [SerializeField] private ObjetoArrastrable recipientePollo;
    [SerializeField] private ObjetoArrastrable recipienteHigado;
    [SerializeField] private Cuchillo cuchillo;
    [SerializeField] private Rejilla rejilla;
    [SerializeField] private Olla olla;
    [SerializeField] private Sarten sarten;
    [SerializeField] private Tacho tacho;
    [SerializeField] private PortaComandas portaComandas;
    

    private void OnEnable()
    {
        // EVENTOS HUD
        Cliente.OnDialogoClienteActualizado += hud.ActualizarUIClientes;
        sistemaRecaudacion.OnRecaudacionActualizada += hud.ActualizarUIRecaudacionAcumulada;
        sistemaRecaudacion.OnCuotaActualizada += hud.ActualizarUIRecaudacionDiaria;

        // EVENTOS GAME MANAGER
        GameManager.Instancia.OnNivelSuperado += sistemaRecaudacion.ReiniciarDineroAcumulado;
        GameManager.Instancia.OnNivelSuperado += ActualizarCuotaNivel2;

        // EVENTOS RESTO
        Cliente.OnPlatilloEntregado += sistemaRecaudacion.RecogerDinero;
        temporizador.OnTiempoAgotado += sistemaRecaudacion.CobrarCuotaDiaria;

        // EVENTOS TUTORIAL
        clienteSpwan.OnPrimeraMesaActiva += VerificarPrimeraMesaActiva;

        Cliente.OnListoParaOrdenar += VerificarListoParaOrdenar;
        Cliente.OnOrdenado += VerificarOrdenado;

        bloqueador.OnSeHaPulsado += VerificarClicPantalla;
        recipienteCarne.OnSeHaPulsado += VerificarCarne;
        recipientePollo.OnSeHaPulsado += VerificarPollo;
        recipienteHigado.OnSeHaPulsado += VerificarHigado;
        recipienteCarne.OnSeHaSoltado += VerificarSoltarEnTabla;
        recipientePollo.OnSeHaSoltado += VerificarSoltarEnTabla;
        recipienteHigado.OnSeHaSoltado += VerificarSoltarEnTabla;
        cuchillo.OnCuchilloSoltado += VerificarSoltarSobreIngrediente;
        rejilla.OnInventarioLleno += VerificarInventarioLleno;
        olla.OnIngredienteAnadido += VerificarIngredienteAnadidoEnCocinador;
        sarten.OnIngredienteAnadido += VerificarIngredienteAnadidoEnCocinador;
        olla.OnCocinadorPresionado += VerificarCocinadorPresionado;
        sarten.OnCocinadorPresionado += VerificarCocinadorPresionado;
        olla.OnIngredienteQuemado += VerificarIngredienteQuemado;
        sarten.OnIngredienteQuemado += VerificarIngredienteQuemado;
        tacho.OnIngredienteBotado += VerificarCocinadorVaciado;
        GestorDePlatillos.Instancia.OnMezclaAprobada += VerificarMezclaAprobada;
        GestorDePlatillos.Instancia.OnTiketAprobado += VerificarTiketAprobado;
        Cliente.OnEntregado += VerificarPlatilloEntregado;
        portaComandas.OnPrimerTiketAnadido += VerificarTiket1Anadido;
        portaComandas.OnSegundoTiketAnadido += VerificarTiket2Anadido;
        GestorInventario.Instancia.OnHigadoRespuesto += VerificarHigadoRepuesto;
        GestorInventario.Instancia.OnPapaRepuesta += VerificarPapaRepuesta;

    }

    private void OnDisable()
    {
        // EVENTOS HUD
        Cliente.OnDialogoClienteActualizado -= hud.ActualizarUIClientes;
        sistemaRecaudacion.OnRecaudacionActualizada -= hud.ActualizarUIRecaudacionAcumulada;
        sistemaRecaudacion.OnCuotaActualizada -= hud.ActualizarUIRecaudacionDiaria;

        // EVENTOS GAME MANAGER
        GameManager.Instancia.OnNivelSuperado -= sistemaRecaudacion.ReiniciarDineroAcumulado;
        GameManager.Instancia.OnNivelSuperado -= ActualizarCuotaNivel2;

        // EVENTOS RESTO
        Cliente.OnPlatilloEntregado -= sistemaRecaudacion.RecogerDinero;
        temporizador.OnTiempoAgotado -= sistemaRecaudacion.CobrarCuotaDiaria;

        // EVENTOS TUTORIAL
        clienteSpwan.OnPrimeraMesaActiva -= VerificarPrimeraMesaActiva;

        Cliente.OnListoParaOrdenar -= VerificarListoParaOrdenar;
        Cliente.OnOrdenado -= VerificarOrdenado;

        bloqueador.OnSeHaPulsado -= VerificarClicPantalla;
        recipienteCarne.OnSeHaPulsado -= VerificarCarne;
        recipientePollo.OnSeHaPulsado -= VerificarPollo;
        recipienteHigado.OnSeHaPulsado -= VerificarHigado;
        recipienteCarne.OnSeHaSoltado -= VerificarSoltarEnTabla;
        recipientePollo.OnSeHaSoltado -= VerificarSoltarEnTabla;
        recipienteHigado.OnSeHaSoltado -= VerificarSoltarEnTabla;
        cuchillo.OnCuchilloSoltado -= VerificarSoltarSobreIngrediente;
        rejilla.OnInventarioLleno -= VerificarInventarioLleno;
        olla.OnIngredienteAnadido -= VerificarIngredienteAnadidoEnCocinador;
        sarten.OnIngredienteAnadido -= VerificarIngredienteAnadidoEnCocinador;
        olla.OnCocinadorPresionado -= VerificarCocinadorPresionado;
        sarten.OnCocinadorPresionado -= VerificarCocinadorPresionado;
        olla.OnIngredienteQuemado -= VerificarIngredienteQuemado;
        sarten.OnIngredienteQuemado -= VerificarIngredienteQuemado;
        tacho.OnIngredienteBotado -= VerificarCocinadorVaciado;
        GestorDePlatillos.Instancia.OnMezclaAprobada -= VerificarMezclaAprobada;
        GestorDePlatillos.Instancia.OnTiketAprobado -= VerificarTiketAprobado;
        Cliente.OnEntregado -= VerificarPlatilloEntregado;
        portaComandas.OnPrimerTiketAnadido -= VerificarTiket1Anadido;
        portaComandas.OnSegundoTiketAnadido -= VerificarTiket2Anadido;

        GestorInventario.Instancia.OnHigadoRespuesto -= VerificarHigadoRepuesto;
        GestorInventario.Instancia.OnPapaRepuesta -= VerificarPapaRepuesta;
    }
    private void ActualizarCuotaNivel2()
    {
        sistemaRecaudacion.ActualizarCuotaDiaria(sistemaRecaudacion.cuotaDiariaN2);
    }
    
    // MÉTODOS DEL TUTORIAL
    
    private void VerificarPrimeraMesaActiva(SpriteRenderer mesa)
    {
        GameManager.Instancia.AsignarSprite(TipoSprite.Mesa1,mesa);
        Debug.Log($"{mesa} asignada");
    }
    private void VerificarListoParaOrdenar()
    {
        GameManager.Instancia.VerificarContinuar(AccionEsperada.Cliente_ListoParaOrdenar);
    }

    private void VerificarOrdenado()
    {
        GameManager.Instancia.VerificarContinuar(AccionEsperada.RegistrarPedido);
    }

    public void VerificarBotonCorte()
    {
        GameManager.Instancia.VerificarContinuar(AccionEsperada.PulsarBotonIrCorte);
    }
    private void VerificarClicPantalla()
    {
        GameManager.Instancia.VerificarContinuar(AccionEsperada.PulsarBloqueador);
    }

    private void VerificarCarne()
    {
        GameManager.Instancia.VerificarContinuar(AccionEsperada.PulsarRecipienteCarne);
    }

    private void VerificarPollo()
    {
        GameManager.Instancia.VerificarContinuar(AccionEsperada.PulsarRecipientePollo);
    }

    private void VerificarHigado()
    {
        GameManager.Instancia.VerificarContinuar(AccionEsperada.PulsarRecipienteHigado);
    }
    private void VerificarSoltarEnTabla()
    {
        GameManager.Instancia.VerificarContinuar(AccionEsperada.SoltarIngredienteSobreTabla);
    }

    private void VerificarSoltarSobreIngrediente()
    {
        GameManager.Instancia.VerificarContinuar(AccionEsperada.SoltarCuchilloSobreIngrediente);
    }
    private void VerificarInventarioLleno()
    {
        GameManager.Instancia.VerificarContinuar(AccionEsperada.LlenarRejilla);
    }

    public void VerificarBotonCoccion()
    {
        GameManager.Instancia.VerificarContinuar(AccionEsperada.PulsarBotonIrCoccion);
    }
    public void VerificarIngredienteAnadidoEnCocinador()
    {
        GameManager.Instancia.VerificarContinuar(AccionEsperada.ColocarIngredienteEnCocinador);
    }
    public void VerificarCocinadorPresionado()
    {
        GameManager.Instancia.VerificarContinuar(AccionEsperada.PulsarCocinador);
    }
    public void VerificarIngredienteQuemado()
    {
        GameManager.Instancia.VerificarContinuar(AccionEsperada.QuemarIngrediente);
    }
    public void VerificarCocinadorVaciado()
    {
        GameManager.Instancia.VerificarContinuar(AccionEsperada.VaciarCocinador);
    }
    public void VerificarMezclaAprobada()
    {
        GameManager.Instancia.VerificarContinuar(AccionEsperada.AprobarMezcla);
    }
    public void VerificarTiketAprobado()
    {
        GameManager.Instancia.VerificarContinuar(AccionEsperada.ColocarTiketActivo);
    }
    public void VerificarBotonEmplatado()
    {
        GameManager.Instancia.VerificarContinuar(AccionEsperada.PulsarBotonIrEmplatado);
    }
    public void VerificarBotonComedor()
    {
        GameManager.Instancia.VerificarContinuar(AccionEsperada.PulsarBotonIrComedor);
    }
    public void VerificarPlatilloEntregado()
    {
        GameManager.Instancia.VerificarContinuar(AccionEsperada.EntregarPlatillo);
    }

    public void VerificarTiket1Anadido(SpriteRenderer tiket, Canvas canvas)
    {
        GameManager.Instancia.AsignarSprite(GameManager.TipoSprite.Tiket1, tiket);
        GameManager.Instancia.AsignarCanvas(GameManager.TipoCanvas.TextoTiket1, canvas);
        GameManager.Instancia.VerificarContinuar(AccionEsperada.TiketAnadido);
    }
    public void VerificarTiket2Anadido(SpriteRenderer tiket, Canvas canvas)
    {
        GameManager.Instancia.AsignarSprite(GameManager.TipoSprite.Tiket2, tiket);
        GameManager.Instancia.AsignarCanvas(GameManager.TipoCanvas.TextoTiket2, canvas);
        GameManager.Instancia.VerificarContinuar(AccionEsperada.TiketAnadido);
    }

    public void VerificarPapaRepuesta(SpriteRenderer papa)
    {
        Debug.Log(
            $"[Evento papa] Se recibió el evento. " +
            $"Referencia nula o destruida: {papa == null}"
        );

        GameManager.Instancia.AsignarSprite(
            GameManager.TipoSprite.Papa, papa);
    }
    public void VerificarHigadoRepuesto(SpriteRenderer higado)
    {
        Debug.Log(
            $"[Evento hígado] Se recibió el evento. " +
            $"Referencia nula o destruida: {higado == null}"
        );

        GameManager.Instancia.AsignarSprite(
            GameManager.TipoSprite.Higado, higado);
    }
}
