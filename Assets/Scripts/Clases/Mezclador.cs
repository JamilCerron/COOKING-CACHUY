using System;
using System.Collections.Generic;
using UnityEngine;

public class Mezclador : InventarioConColocaciones
{
    #region REFERENCIAS

    [Header("ESTACIÓN")]
    [SerializeField] private DetectorClickSistemaCorteCoccion detectorClickMezclador;

    #endregion

    #region EVENTOS

    // Quien necesite el platillo preparado (GestorDePlatillos, Emplatado) se suscribe aquí.
    public event Action<Platillo> OnPlatilloPreparado;

    // Tutorial
    public event Action OnMezclaAprobada;

    public event Action OnMezclaFallida;

    #endregion

    #region CICLO DE VIDA

    private void OnEnable()
    {
        if (detectorClickMezclador != null)
            detectorClickMezclador.seHaPresionadoMezclador += ActivarMezclador;
    }

    private void OnDisable()
    {
        if (detectorClickMezclador != null)
            detectorClickMezclador.seHaPresionadoMezclador -= ActivarMezclador;
    }

    #endregion

    #region MEZCLA
    protected override bool PuntoDisponible(Transform posicion)
    {
        return true;
    }
    private void ActivarMezclador()
    {
        Platillo platilloPreparado = IntentarPrepararPlatillo();

        if (platilloPreparado != null)
        {
            LimpiarIngredientesDelMezclador();

            OnPlatilloPreparado?.Invoke(platilloPreparado);
            OnMezclaAprobada?.Invoke();

            Debug.Log($"{platilloPreparado.name} enviado a la estación de emplatado.");
        }
        else
        {
            Debug.LogWarning(
                $"La mezcla falló. Mandando {ElementosAlmacenados.Count} ingredientes a la basura..."
            );

            LimpiarIngredientesDelMezclador();
            OnMezclaFallida?.Invoke();
        }
    }

    private List<Ingrediente> ObtenerIngredientes()
    {
        List<Ingrediente> ingredientes = new List<Ingrediente>();

        foreach (Transform elemento in ElementosAlmacenados)
        {
            if (elemento == null)
                continue;

            Ingrediente ingrediente = elemento.GetComponent<Ingrediente>();

            if (ingrediente != null)
                ingredientes.Add(ingrediente);
        }

        return ingredientes;
    }

    private void LimpiarIngredientesDelMezclador()
    {
        // Copia para no modificar la lista mientras se recorre.
        List<Transform> copia = new List<Transform>(ElementosAlmacenados);

        foreach (Transform elemento in copia)
        {
            if (elemento == null)
                continue;

            // Se desemparenta antes de destruir para que la posición quede libre
            // en el mismo frame (Destroy se aplica al final del frame).
            elemento.SetParent(null);
            Destroy(elemento.gameObject);
        }

        Limpiar();
    }

    public Platillo IntentarPrepararPlatillo()
    {
        List<Platillo> platillosActivos = GestorDePlatillos.Instancia.platillosActivos;

        platillosActivos.RemoveAll(platillo => platillo == null);
        elementosAlmacenados.RemoveAll(e => e == null);

        List<Ingrediente> ingredientesEnMezclador = ObtenerIngredientes();

        foreach (Platillo platillo in platillosActivos)
        {
            if (ingredientesEnMezclador.Count != platillo.receta.Count)
                continue;

            List<PreparacionRequerida> recetaTemp =
                new List<PreparacionRequerida>(platillo.receta);

            bool recetaCorrecta = true;

            foreach (Ingrediente ingredienteMesa in ingredientesEnMezclador)
            {
                PreparacionRequerida coincidencia = null;

                foreach (PreparacionRequerida requisito in recetaTemp)
                {
                    bool mismoIngrediente =
                        requisito.ingredienteRequerido == ingredienteMesa.tipoIngrediente;

                    bool mismoEstado =
                        requisito.estadoRequerido == ingredienteMesa.ObtenerEstado();

                    if (mismoIngrediente && mismoEstado)
                    {
                        coincidencia = requisito;
                        break;
                    }
                }

                if (coincidencia == null)
                {
                    recetaCorrecta = false;
                    break;
                }

                recetaTemp.Remove(coincidencia);
            }

            if (recetaCorrecta && recetaTemp.Count == 0)
                return platillo;
        }

        return null;
    }

    #endregion
}