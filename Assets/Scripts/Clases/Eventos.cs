
using UnityEngine;
using static GameManager;

public class Eventos : MonoBehaviour
{
    [Header("SISTEMAS")]
    [SerializeField] private SistemaRecaudacion sistemaRecaudacion;
    [SerializeField] private SistemaPedidos sistemaPedidos;
    [SerializeField] private SistemaTemporizadorDeJuego temporizador;
    [SerializeField] private HUD hud;

    [Header("TUTORIAL")]
    [SerializeField] private Cliente cliente;
    [SerializeField] private Bloqueador bloqueador;
    [SerializeField] private ObjetoArrastrable recipienteCarne;
    [SerializeField] private ObjetoArrastrable recipientePollo;
    [SerializeField] private ObjetoArrastrable recipienteHigado;
    [SerializeField] private Cuchillo cuchillo;
    [SerializeField] private Rejilla rejilla;
    [SerializeField] private Olla olla;
    [SerializeField] private Sarten sarten;
    [SerializeField] private Tacho tacho;
    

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
        cliente.OnListoParaOrdenar += VerificarListoParaOrdenar;
        cliente.OnOrdenado += VerificarOrdenado;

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
        cliente.OnEntregado += VerificarPlatilloEntregado;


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
        cliente.OnListoParaOrdenar -= VerificarListoParaOrdenar;
        cliente.OnOrdenado -= VerificarOrdenado;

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
        cliente.OnEntregado -= VerificarPlatilloEntregado;


    }
    private void ActualizarCuotaNivel2()
    {
        sistemaRecaudacion.ActualizarCuotaDiaria(sistemaRecaudacion.cuotaDiariaN2);
    }
    
    // MÉTODOS DEL TUTORIAL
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
}
