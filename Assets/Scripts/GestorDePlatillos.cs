using System.Collections.Generic;
using UnityEngine;

public class GestorDePlatillos : MonoBehaviour
{
    public static GestorDePlatillos Instancia;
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
    public Platillos platilloEnEmplatado;
    public Ingrediente entradaEnEmplatado;
    public List<Platillos> pedidosActivos = new List<Platillos>();
    public List<Ingrediente> listaIngredientesEnMezclador = new List<Ingrediente>();
    [SerializeField] DetectorClickSistemaCorteCoccion detectorClickMezclador;
    public Platillos platilloEnMano;
    public Ingrediente entradaEnMano;

    [SerializeField] Transform puntoFondoPlato;
    private GameObject platoFisicoEnEmplatado;
    private void OnEnable()
    {
        if (detectorClickMezclador != null) detectorClickMezclador.seHaPresionadoMezclador += ActivarMezclador;
    }

    private void OnDisable()
    {
        if (detectorClickMezclador != null) detectorClickMezclador.seHaPresionadoMezclador -= ActivarMezclador;
    }
    public void AñadirEntradaAEmplatado(GameObject objetoSoltado)
    {
        if (platilloEnEmplatado != null)
        {
            entradaEnEmplatado = objetoSoltado.GetComponent<Ingrediente>();
            Debug.Log($"Añadiste {entradaEnEmplatado.tipoIngrediente} como entrada al plato principal.");
        }
        else
        {
            Debug.Log("No puedes poner una entrada si todavía no hay un plato principal aquí.");
        }
    }
    void ActivarMezclador()
    {
        Platillos platilloPreparado = IntentarPrepararPlatillo();

        if (platilloPreparado != null)
        {
            platilloEnEmplatado = platilloPreparado;

            foreach (Ingrediente ingrediente in listaIngredientesEnMezclador)
            {
                if (ingrediente != null)
                {
                    Destroy(ingrediente.gameObject);
                }
            }
            listaIngredientesEnMezclador.Clear();

            if (platilloPreparado.prefabPlatilloVisual != null)
            {
                platoFisicoEnEmplatado = Instantiate(platilloPreparado.prefabPlatilloVisual, puntoFondoPlato.position, Quaternion.identity);
            }

            Debug.Log($"{platilloPreparado.nombre} enviado a la estación de emplatado.");
        }
        else
        {
            Debug.LogWarning($"La mezcla falló. Mandando {listaIngredientesEnMezclador.Count} ingredientes a la basura...");

            foreach (Ingrediente ingrediente in listaIngredientesEnMezclador)
            {
                if (ingrediente != null)
                {
                    SistemaColocarIngredientes.Instancia.ColocarIngredienteEnBasura(ingrediente.transform);
                }
            }

            listaIngredientesEnMezclador.Clear();
        }
    }

    public void AprobarEmplatado(Tickect tickect)
    {
        if (platilloEnEmplatado)
        {
            if (platilloEnEmplatado.idPlatillo == tickect.idTickect)
            {
                GestorInventarios.Instancia.EliminarTickectActivo(tickect);
                platilloEnMano = platilloEnEmplatado;

                platilloEnEmplatado = null;

                Destroy(platoFisicoEnEmplatado);

            }

            else
            {
                Debug.Log("El tickect no corresponde al platillo emplatado");
            }
        }

        else
        {
            Debug.Log("No hay ningun platillo emplatado");
        }
    }
    public Platillos IntentarPrepararPlatillo()
    {
        pedidosActivos.RemoveAll(ticket => ticket == null);
        listaIngredientesEnMezclador.RemoveAll(ingrediente => ingrediente == null);

        foreach (Platillos ticketActivo in pedidosActivos)
        {
            if (ticketActivo == null || ticketActivo.listaIngredientesNecesarios == null) continue;

            if (listaIngredientesEnMezclador.Count != ticketActivo.listaIngredientesNecesarios.Count) continue;

            List<RequisitoIngrediente> recetaTemp = new List<RequisitoIngrediente>(ticketActivo.listaIngredientesNecesarios);

            List<Ingrediente> ingredientesEnMesaTemp = new List<Ingrediente>(listaIngredientesEnMezclador);

            bool recetaCorrecta = true;

            foreach (Ingrediente ingredienteMesa in listaIngredientesEnMezclador)
            {
                RequisitoIngrediente coincidencia = null;

                foreach (RequisitoIngrediente requisito in recetaTemp)
                {
                    if (requisito.tipoIngredienteRequerido == ingredienteMesa.tipoIngrediente &&
                        requisito.estadoCorteRequerido == ingredienteMesa.estadoCorteActual &&
                        requisito.estadoCoccionRequerido == ingredienteMesa.estadoCoccionActual)
                    {
                        coincidencia = requisito;
                        break;
                    }
                }

                if (coincidencia != null)
                {
                    recetaTemp.Remove(coincidencia);
                    ingredientesEnMesaTemp.Remove(ingredienteMesa);
                }
                else
                {
                    recetaCorrecta = false;
                    break;
                }
            }

            if (recetaCorrecta && recetaTemp.Count == 0 && ingredientesEnMesaTemp.Count == 0)
            {
                return ticketActivo; // ¡Receta encontrada!
            }
        }
        return null;
    }
}