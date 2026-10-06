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
    public Entrada entradaEnEmplatado;
    
    public List<Platillos> pedidosActivos = new List<Platillos>();
    public List<Entrada> entradasActivas = new List<Entrada>();

    public List<Ingrediente> listaIngredientesEnMezclador = new List<Ingrediente>();
    [SerializeField] DetectorClickSistemaCorteCoccion detectorClickMezclador;
    public Platillos platilloEnMano;
    public Entrada entradaEnMano;

    [SerializeField] Transform puntoFondoPlato;
    private GameObject platoFisicoEnEmplatado;
    private GameObject entradaFisicaEnEmplatado;
    private void OnEnable()
    {
        if (detectorClickMezclador != null) detectorClickMezclador.seHaPresionadoMezclador += ActivarMezclador;
    }

    private void OnDisable()
    {
        if (detectorClickMezclador != null) detectorClickMezclador.seHaPresionadoMezclador -= ActivarMezclador;
    }
    public bool AñadirEntradaAEmplatado(GameObject objetoSoltado)
    {
        if (platilloEnEmplatado != null)
        {
            entradaFisicaEnEmplatado = objetoSoltado;
            entradaEnEmplatado = objetoSoltado.GetComponent<Entrada>();

            Debug.Log($"Añadiste {entradaEnEmplatado.entradaActual} como entrada al plato principal.");
            return true;
        }
        else
        {
            Debug.Log("No puedes poner una entrada si todavía no hay un plato principal aquí.");
            return false;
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
                    SistemaColocarIngredientesOEntradas.Instancia.ColocarIngredienteEnBasura(ingrediente.transform);
                }
            }

            listaIngredientesEnMezclador.Clear();
        }
    }

    public void AprobarEmplatado(Tickect tickect)
    {
        if (platilloEnEmplatado && entradaEnEmplatado)
        {
            if ((platilloEnEmplatado.idPlatillo == tickect.idTickectPlatillo) && (entradaEnEmplatado.idEntrada == tickect.idTickectEntrada))
            {
                GestorInventarios.Instancia.EliminarTickectActivo(tickect);
                platilloEnMano = platilloEnEmplatado;
                entradaEnMano = entradaEnEmplatado;

                platilloEnEmplatado = null;
                entradaEnEmplatado = null;

                Destroy(platoFisicoEnEmplatado);
                Destroy(entradaFisicaEnEmplatado);
            }
            else
            {
                Debug.Log("El ticket no corresponde al platillo o entrada emplatada");
                Destroy(entradaFisicaEnEmplatado);
            }
        }

        else if (platilloEnEmplatado && !entradaEnEmplatado)
        {
            if (platilloEnEmplatado.idPlatillo == tickect.idTickectPlatillo && tickect.idTickectEntrada == 0)
            {
                GestorInventarios.Instancia.EliminarTickectActivo(tickect);
                platilloEnMano = platilloEnEmplatado;
                platilloEnEmplatado = null;
                Destroy(platoFisicoEnEmplatado);
            }
            else
            {
                Debug.Log("El ticket no corresponde al platillo emplatado o TE FALTA COLOCAR LA ENTRADA que exige el ticket");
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