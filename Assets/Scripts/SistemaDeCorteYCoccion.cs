using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class SistemaDeCorteYCoccion : MonoBehaviour
{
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

    //public enum EstadoPreparacionOlla
    //{
    //    SinPreparar,
    //    Cociendo,
    //}

    //public enum EstadoPreparacionSarten
    //{
    //    SinPreparar,
    //    Friendo,
    //}

    public EstadoPreparacionBandeja estadoPreparacionBandejaActual = EstadoPreparacionBandeja.SinPreparar;
    //public EstadoPreparacionOlla estadoPreparacionOllaActual = EstadoPreparacionOlla.SinPreparar;
    //public EstadoPreparacionSarten estadoPreparacionSartenActual = EstadoPreparacionSarten.SinPreparar;

    [SerializeField] private DetectorClickSistemaCorteCoccion detectorClickBandeja;
    [SerializeField] private DetectorClickSistemaCorteCoccion detectorClickOlla;
    [SerializeField] private DetectorClickSistemaCorteCoccion detectorClickSarten;

    public GameObject ingredienteACortar;
    //public GameObject ingredienteACocinarOlla;
    //public GameObject ingredienteACocinarSarten;

    //[SerializeField] private float tiempoCoccionSarten = 3f;

    //[SerializeField] private float tiempoCoccionOlla = 6f;

    //[SerializeField] private float tiempoQuemado = 3f;

    //private Coroutine temporizadorOlla;
    //private Coroutine temporizadorSarten;

    private void OnEnable()
    {
        detectorClickBandeja.seHaPresionadoBandeja += MoverARejilla;
        detectorClickOlla.seHaPresionadoOlla += EvaluarQueHacerEnOlla;
        detectorClickSarten.seHaPresionadoSarten += EvaluarQueHacerEnSarten;
    }

    private void OnDisable()
    {
        detectorClickBandeja.seHaPresionadoBandeja -= MoverARejilla;
        detectorClickOlla.seHaPresionadoOlla -= EvaluarQueHacerEnOlla;
        detectorClickSarten.seHaPresionadoSarten -= EvaluarQueHacerEnSarten;
    }



    public void CortarIngrediente()
    {
        if (estadoPreparacionBandejaActual == EstadoPreparacionBandeja.Cortando)
        {
            estadoPreparacionBandejaActual = EstadoPreparacionBandeja.SinPreparar;
            ingredienteACortar.GetComponent<Ingrediente>().CambiarEstadoCorte(Ingrediente.EstadoCorte.Cortado);
            ingredienteACortar.GetComponent<ArrastrarYSoltar>().CambiarEstadoDeBloqueo(ArrastrarYSoltar.EstadoBloqueado.SinBloqueo);
            ingredienteACortar.GetComponent<BoxCollider2D>().enabled = false;
            Debug.Log($"Ingrediente {ingredienteACortar.name} cortado");
        }
    }

    public void MoverARejilla()
    {
        if (ingredienteACortar != null)
        {
            if (ingredienteACortar.GetComponent<Ingrediente>().estadoCorteActual == Ingrediente.EstadoCorte.Cortado)
            {
                bool sePudoMover = GestorInventarios.Instancia.AñadirIngredienteARejilla(ingredienteACortar);

                if (sePudoMover)
                {
                    ingredienteACortar.GetComponent<BoxCollider2D>().enabled = true;
                    Debug.Log($"Ingrediente {ingredienteACortar.name} movido a la rejilla");

                    ingredienteACortar = null;
                }
                else
                {
                    Debug.LogWarning("La rejilla está llena. El ingrediente se queda en la bandeja.");
                }
            }
        }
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
        Ingrediente ingrediente = Olla.ObtenerIngrediente();

        if (ingrediente == null)
            return;

        if (ingrediente.estadoCoccionActual == Ingrediente.EstadoCoccion.Cocido)
        {
            SistemaTaparYDestapar.Instancia.DestaparOlla();
            SistemaTaparYDestapar.Instancia.CambiarColorOriginal("Olla");

            MoverAlMezclador(ingrediente);
            Olla.Limpiar();
        }
        else if (ingrediente.estadoCoccionActual == Ingrediente.EstadoCoccion.Quemado)
        {
            SistemaTaparYDestapar.Instancia.DestaparOlla();
            SistemaTaparYDestapar.Instancia.CambiarColorOriginal("Olla");

            MoverABasura(ingrediente);
            Olla.Limpiar();
        }
    }

    void EvaluarRetiracionDeIngredienteEnSarten()
    {
        Ingrediente ingrediente = Sarten.ObtenerIngrediente();

        if (ingrediente == null)
            return;

        if (ingrediente.estadoCoccionActual == Ingrediente.EstadoCoccion.Frito)
        {
            SistemaTaparYDestapar.Instancia.DestaparSarten();
            SistemaTaparYDestapar.Instancia.CambiarColorOriginal("Sarten");

            MoverAlMezclador(ingrediente);
            Sarten.Limpiar();
        }
        else if (ingrediente.estadoCoccionActual == Ingrediente.EstadoCoccion.Quemado)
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
        if (objeto.CompareTag("AguaOlla"))
        {
            if (!Olla.ObtenerIngrediente())
            {
                Olla.AgregarNuevoIngrediente(ingrediente);
                ingrediente.arrastrarYSoltar.SoltarCorrectamente();
                Debug.Log( $"{ ingrediente.name} agregado a la olla");
            }

            else
            {
                Debug.LogWarning("La olla ya tiene un ingrediente. No se puede agregar otro.");
            }
        }

        else if (objeto.CompareTag("FondoSarten"))
        {
            if (!Sarten.ObtenerIngrediente())
            {
                Sarten.AgregarNuevoIngrediente(ingrediente);
                ingrediente.arrastrarYSoltar.SoltarCorrectamente();
            }

            else
            {
                Debug.LogWarning("La sartén ya tiene un ingrediente. No se puede agregar otro.");
            }
        }
    }
    //public void CocinarEnOlla_MoverAMezclador()
    //{
    //    //CONDICIÓN PARA TRASLADAR EL INGREDIENTE COCINADO AL MEZCLADOR
    //    if (ingredienteACocinarOlla.GetComponent<Ingrediente>().estadoCoccionActual == Ingrediente.EstadoCoccion.Cocido)
    //    {
    //        GameObject ingrediente = ingredienteACocinarOlla;
    //        FinalizarCoccionOlla();

    //        ingrediente.GetComponent<SpriteRenderer>().enabled = true;
    //        SistemaTaparYDestapar.Instancia.CambiarColorOriginal("Olla");
    //        SistemaColocarIngredientesOEntradas.Instancia.ColocarIngredienteEnMezclador(ingrediente.transform);

    //        // SE AGREGA EL INGREDIENTE SCRIPT AL MEZCLADOR
    //        GestorDePlatillos.Instancia.listaIngredientesEnMezclador.Add(ingrediente.GetComponent<Ingrediente>());

    //        Debug.Log($"Ingrediente {ingrediente.name} movido al mezclador");
    //    }

    //    else if (ingredienteACocinarOlla.GetComponent<Ingrediente>().estadoCoccionActual == Ingrediente.EstadoCoccion.Quemado)
    //    {
    //        GameObject ingrediente = ingredienteACocinarOlla;

    //        FinalizarCoccionOlla();

    //        SistemaTaparYDestapar.Instancia.CambiarColorOriginal("Olla");
    //        ingrediente.GetComponent<SpriteRenderer>().enabled = true;
    //        SistemaColocarIngredientesOEntradas.Instancia.ColocarIngredienteEnBasura(ingrediente.transform);

    //        Debug.Log($"Ingrediente {ingrediente.name} movido a la basura");
    //    }

    //    else if (estadoPreparacionOllaActual == EstadoPreparacionOlla.Cociendo)
    //    {
    //        EjecutarTemporizadorOlla();
    //    }
    //}

    //public void CocinarEnSarten_MoverMezclador()
    //{

    //    //CONDICIÓN PARA TRASLADAR EL INGREDIENTE CORTADO AL MEZCLADOR
    //    if (ingredienteACocinarSarten.GetComponent<Ingrediente>().estadoCoccionActual == Ingrediente.EstadoCoccion.Frito)
    //    {
    //        GameObject ingrediente = ingredienteACocinarSarten;
    //        FinalizarCoccionSarten();

    //        ingrediente.GetComponent<SpriteRenderer>().enabled = true;
    //        SistemaTaparYDestapar.Instancia.CambiarColorOriginal("Sarten");
    //        SistemaColocarIngredientesOEntradas.Instancia.ColocarIngredienteEnMezclador(ingrediente.transform);

    //        GestorDePlatillos.Instancia.listaIngredientesEnMezclador.Add(ingrediente.GetComponent<Ingrediente>());

    //        Debug.Log($"Ingrediente {ingrediente.name} movido al mezclador");
    //    }

    //    else if (ingredienteACocinarSarten.GetComponent<Ingrediente>().estadoCoccionActual == Ingrediente.EstadoCoccion.Quemado)
    //    {
    //        GameObject ingrediente = ingredienteACocinarSarten;

    //        FinalizarCoccionSarten();

    //        SistemaTaparYDestapar.Instancia.CambiarColorOriginal("Sarten");
    //        ingrediente.GetComponent<SpriteRenderer>().enabled = true;
    //        ingrediente.GetComponent<BoxCollider2D>().enabled = false;
    //        SistemaColocarIngredientesOEntradas.Instancia.ColocarIngredienteEnBasura(ingrediente.transform);

    //        Debug.Log($"Ingrediente {ingrediente.name} movido a la basura");
    //    }

    //    else if (estadoPreparacionSartenActual == EstadoPreparacionSarten.Friendo)
    //    {
    //        EjecutarTemporizadorSarten();
    //    }
    //}

    //public void FinalizarCoccionOlla()
    //{
    //    DetenerTemporizadorOlla();

    //    estadoPreparacionOllaActual = EstadoPreparacionOlla.SinPreparar;

    //    ingredienteACocinarOlla = null;

    //    SistemaTaparYDestapar.Instancia.DestaparOlla();

    //    Debug.Log("La olla está nuevamente SinPreparar");
    //}

    //public void FinalizarCoccionSarten()
    //{
    //    DetenerTemporizadorSarten();

    //    estadoPreparacionSartenActual = EstadoPreparacionSarten.SinPreparar;

    //    ingredienteACocinarSarten = null;

    //    SistemaTaparYDestapar.Instancia.DestaparSarten();

    //    Debug.Log("La sartén está nuevamente SinPreparar");
    //}

    //void EjecutarTemporizadorOlla()
    //{
    //    if (temporizadorOlla != null) return;
    //    SistemaTaparYDestapar.Instancia.TaparOlla();
    //    temporizadorOlla = StartCoroutine(IniciarTemporizador(ingredienteACocinarOlla, tiempoCoccionOlla));
    //}

    //void EjecutarTemporizadorSarten()
    //{
    //    if (temporizadorSarten != null) return;
    //    SistemaTaparYDestapar.Instancia.TaparSarten();
    //    temporizadorSarten = StartCoroutine(IniciarTemporizador(ingredienteACocinarSarten, tiempoCoccionSarten));
    //}

    //public void DetenerTemporizadorOlla()
    //{
    //    if (temporizadorOlla != null)
    //    {
    //        StopCoroutine(temporizadorOlla);
    //        temporizadorOlla = null;
    //    }
    //}

    //public void DetenerTemporizadorSarten()
    //{
    //    if (temporizadorSarten != null)
    //    {
    //        StopCoroutine(temporizadorSarten);
    //        temporizadorSarten = null;
    //    }
    //}
    //IEnumerator IniciarTemporizador(GameObject ingrediente, float tiempoCoccion)
    //{
    //    Debug.Log($"Cocinando {ingrediente.name}...");

    //    yield return new WaitForSeconds(tiempoCoccion);

    //    if (ingrediente == ingredienteACocinarOlla && estadoPreparacionOllaActual == EstadoPreparacionOlla.Cociendo && ingrediente.GetComponent<Ingrediente>().estadoCoccionActual == Ingrediente.EstadoCoccion.Crudo)
    //    {
    //        ingrediente.GetComponent<Ingrediente>().estadoCoccionActual = Ingrediente.EstadoCoccion.Cocido;
    //        SistemaTaparYDestapar.Instancia.IndicadorComidaCocidaFrita("Olla");
    //    }
    //    else if (ingrediente == ingredienteACocinarSarten && estadoPreparacionSartenActual == EstadoPreparacionSarten.Friendo && ingrediente.GetComponent<Ingrediente>().estadoCoccionActual == Ingrediente.EstadoCoccion.Crudo)
    //    {
    //        ingrediente.GetComponent<Ingrediente>().estadoCoccionActual = Ingrediente.EstadoCoccion.Frito;
    //        SistemaTaparYDestapar.Instancia.IndicadorComidaCocidaFrita("Sarten");
    //    }

    //    ingrediente.GetComponent<ArrastrarYSoltar>().CambiarEstadoDeBloqueo(ArrastrarYSoltar.EstadoBloqueado.SinBloqueo);
    //    Debug.Log($"{ingrediente.name} se ha cocido/frito");

    //    yield return new WaitForSeconds(tiempoQuemado);

    //    ingrediente.GetComponent<Ingrediente>().estadoCoccionActual = Ingrediente.EstadoCoccion.Quemado;
    //    Debug.Log($"{ingrediente.name} se ha quemado");

    //    if (ingrediente == ingredienteACocinarOlla)
    //    {
    //        SistemaTaparYDestapar.Instancia.IndicadorComidaQuemada("Olla");
    //        temporizadorOlla = null;
    //    }
    //    else if (ingrediente == ingredienteACocinarSarten)
    //    {
    //        SistemaTaparYDestapar.Instancia.IndicadorComidaQuemada("Sarten");
    //        temporizadorSarten = null;
    //    }
    //}

    public void CambiarEstadoPreparacionBandeja(EstadoPreparacionBandeja nuevoEstado)
    {
        estadoPreparacionBandejaActual = nuevoEstado;
    }
    //public void CambiarEstadoPreparacionOlla(EstadoPreparacionOlla nuevoEstado)
    //{
    //    estadoPreparacionOllaActual = nuevoEstado;
    //}
    //public void CambiarEstadoPreparacionSarten(EstadoPreparacionSarten nuevoEstado)
    //{
    //    estadoPreparacionSartenActual = nuevoEstado;
    //}


    //public EstadoPreparacionBandeja ObtenerEstadoDePreparacionBandeja()
    //{
    //    return estadoPreparacionBandejaActual;
    //}

    //public EstadoPreparacionOlla ObtenerEstadoDePreparacionOlla()
    //{
    //    return estadoPreparacionOllaActual;
    //}

    //public EstadoPreparacionSarten ObtenerEstadoDePreparacionSarten()
    //{
    //    return estadoPreparacionSartenActual;
    //}


}


