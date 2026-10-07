using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class SistemaDeCorteYCoccion : MonoBehaviour
{
    [SerializeField] private BandejaDeCortar BandejaDeCortar;
    [SerializeField] private Olla Olla;
    [SerializeField] private Sarten Sarten;
  
    public static SistemaDeCorteYCoccion Instancia;
    private void Awake()
    {
        if (Instancia == null)
        {
            Instancia = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public enum EstadoPreparacionBandeja
    {
        SinPreparar,
        Cortando,
    }
    public EstadoPreparacionBandeja estadoPreparacionBandejaActual = EstadoPreparacionBandeja.SinPreparar;

    [SerializeField] private DetectorClickSistemaCorteCoccion detectorClickBandeja;
    [SerializeField] private DetectorClickSistemaCorteCoccion detectorClickOlla;
    [SerializeField] private DetectorClickSistemaCorteCoccion detectorClickSarten;

    public GameObject ingredienteACortar;

    private void OnEnable()
    {
        detectorClickOlla.seHaPresionadoOlla += EvaluarQueHacerEnOlla;
        detectorClickSarten.seHaPresionadoSarten += EvaluarQueHacerEnSarten;
    }

    private void OnDisable()
    {
        detectorClickOlla.seHaPresionadoOlla -= EvaluarQueHacerEnOlla;
        detectorClickSarten.seHaPresionadoSarten -= EvaluarQueHacerEnSarten;
    }
  
    void MoverAlMezclador(Ingrediente ingrediente)
    {
        ingrediente.GetComponent<SpriteRenderer>().enabled = true;
        SistemaColocarIngredientesOEntradas.Instancia.ColocarIngredienteEnMezclador(ingrediente.transform);

        // SE AGREGA EL INGREDIENTE SCRIPT AL MEZCLADOR
        GestorDePlatillos.Instancia.listaIngredientesEnMezclador.Add(ingrediente.GetComponent<Ingrediente>());

        Debug.Log($"Ingrediente {ingrediente.name} movido al mezclador");
    }

    void MoverABasura(Ingrediente ingrediente)
    {
        ingrediente.GetComponent<SpriteRenderer>().enabled = true;
        SistemaColocarIngredientesOEntradas.Instancia.ColocarIngredienteEnBasura(ingrediente.transform);

        Debug.Log($"Ingrediente {ingrediente.name} movido a la basura");
    }

    void EvaluarRetiracionDeIngredienteEnOlla()
    {
        Ingrediente ingrediente = Olla.ObtenerIngredienteAlmacenado();

        if (ingrediente == null)
            return;

        if (ingrediente.estadoActual == Ingrediente.Estado.Cocido)
        {
            SistemaTaparYDestapar.Instancia.DestaparOlla();
            SistemaTaparYDestapar.Instancia.CambiarColorOriginal("Olla");

            MoverAlMezclador(ingrediente);
            Olla.Limpiar();
        }
        else if (ingrediente.estadoActual == Ingrediente.Estado.Quemado)
        {
            SistemaTaparYDestapar.Instancia.DestaparOlla();
            SistemaTaparYDestapar.Instancia.CambiarColorOriginal("Olla");

            MoverABasura(ingrediente);
            Olla.Limpiar();
        }
    }

    void EvaluarRetiracionDeIngredienteEnSarten()
    {
        Ingrediente ingrediente = Sarten.ObtenerIngredienteAlmacenado();

        if (ingrediente == null)
            return;

        if (ingrediente.estadoActual == Ingrediente.Estado.Frito)
        {
            SistemaTaparYDestapar.Instancia.DestaparSarten();
            SistemaTaparYDestapar.Instancia.CambiarColorOriginal("Sarten");

            MoverAlMezclador(ingrediente);
            Sarten.Limpiar();
        }
        else if (ingrediente.estadoActual == Ingrediente.Estado.Quemado)
        {
            SistemaTaparYDestapar.Instancia.DestaparSarten();
            SistemaTaparYDestapar.Instancia.CambiarColorOriginal("Sarten");

            MoverABasura(ingrediente);
            Sarten.Limpiar();
        }
    }
    void EvaluarQueHacerEnOlla()
    {
       
        if (Olla.ObtenerEstadoDePreparacion() == Cocinador.EstadoPreparacion.SinPreparar)
        {
            CocinarEnOlla();
            return;
        }

        EvaluarRetiracionDeIngredienteEnOlla();
    }

    void EvaluarQueHacerEnSarten()
    {
        if (Sarten.ObtenerEstadoDePreparacion() == Cocinador.EstadoPreparacion.SinPreparar)
        {
            CocinarEnSarten();
            return;
        }

        EvaluarRetiracionDeIngredienteEnSarten();
    }
    public void CocinarEnOlla()
    {
        SistemaTaparYDestapar.Instancia.TaparOlla();
        Olla.Cocinar();
    }
    public void CocinarEnSarten()
    {
        SistemaTaparYDestapar.Instancia.TaparSarten();
        Sarten.Cocinar();
    }
    public void EvaluarSiAgregarIngrediente(Collider2D objeto, Ingrediente ingrediente)
    {
        Recipiente recipiente = null;

        if (objeto.CompareTag("AguaOlla"))
        {
            recipiente = Olla;
        }
        else if (objeto.CompareTag("FondoSarten"))
        {
            recipiente = Sarten;
        }
        else if (objeto.CompareTag("BandejaDeCortar"))
        {
            recipiente = BandejaDeCortar;
        }
        else
        {
            return;
        }

        if (recipiente.ObtenerIngredienteAlmacenado() != null)
        {
            Debug.LogWarning($"{recipiente.name} ya tiene un ingrediente.");
            return;
        }

        ingrediente.GetComponent<ArrastrarYSoltar>().SoltarCorrectamente();
        recipiente.AgregarNuevoIngrediente(ingrediente);
        

        Debug.Log($"{ingrediente.name} agregado a {recipiente.name}");
    }

    public void CambiarEstadoPreparacionBandeja(EstadoPreparacionBandeja nuevoEstado)
    {
        estadoPreparacionBandejaActual = nuevoEstado;
    }
}


