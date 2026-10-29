using System;
using System.Collections.Generic;
using UnityEngine;

public class GestorDePlatillos : MonoBehaviour
{
    public static GestorDePlatillos Instancia;

    public Platillo platilloEnEmplatado;
    public Entrada entradaEnEmplatado;

    public List<Platillo> platillosActivos = new List<Platillo>();
    public List<Entrada> entradasActivas = new List<Entrada>();

    public List<Ingrediente> ingredientesEnMezclador = new List<Ingrediente>();
    [SerializeField] private DetectorClickSistemaCorteCoccion detectorClickMezclador;
    public Platillo platilloEnMano;
    public Entrada entradaEnMano;

    [SerializeField] private Transform puntoFondoPlato;
    private GameObject platoFisicoEnEmplatado;
    private GameObject entradaFisicaEnEmplatado;
    [SerializeField] private PortaComandas portaComandas;

    //TUTORIAL
    public event Action OnMezclaAprobada;
    public event Action OnTiketAprobado;
    private void OnEnable()
    {
        if (detectorClickMezclador != null) detectorClickMezclador.seHaPresionadoMezclador += ActivarMezclador;
    }

    private void OnDisable()
    {
        if (detectorClickMezclador != null) detectorClickMezclador.seHaPresionadoMezclador -= ActivarMezclador;
    }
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

    public void AnadirPlatillo(Platillo platilloNuevo)
    {
        platillosActivos.Add(platilloNuevo);
    }

    public bool AnadirEntradaAEmplatado(GameObject objetoSoltado)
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
    private void ActivarMezclador()
    {
        Platillo platilloPreparado = IntentarPrepararPlatillo();

        if (platilloPreparado != null)
        {
            platilloEnEmplatado = platilloPreparado;

            foreach (Ingrediente ingrediente in ingredientesEnMezclador)
            {
                if (ingrediente != null)
                {
                    Destroy(ingrediente.gameObject);
                }
            }
            ingredientesEnMezclador.Clear();
            if (platilloPreparado.prefabPlatilloVisual != null)
            {
                platoFisicoEnEmplatado = Instantiate(
                    platilloPreparado.prefabPlatilloVisual,
                    puntoFondoPlato.position,
                    Quaternion.identity
                );

                SpriteRenderer spritePlatillo =
                    platoFisicoEnEmplatado.GetComponentInChildren<SpriteRenderer>();

                if (spritePlatillo != null)
                {
                    GameManager.Instancia.AsignarSprite(
                        GameManager.TipoSprite.PlatilloHigadoPrefab,
                        spritePlatillo
                    );
                }
            }

            Debug.Log($"{platilloPreparado.name} enviado a la estación de emplatado.");
        }
        else
        {
            Debug.LogWarning($"La mezcla falló. Mandando {ingredientesEnMezclador.Count} ingredientes a la basura...");

            foreach (Ingrediente ingrediente in ingredientesEnMezclador)
            {
                if (ingrediente != null)
                {
                    Destroy(ingrediente.gameObject);
                }
            }

            ingredientesEnMezclador.Clear();
        }
    }
    public Platillo IntentarPrepararPlatillo()
    {
        platillosActivos.RemoveAll(platillo => platillo == null);
        ingredientesEnMezclador.RemoveAll(ingrediente => ingrediente == null);

        foreach (Platillo platillo in platillosActivos)
        {
            if (platillo == null || platillo.receta == null) continue;

            if (ingredientesEnMezclador.Count != platillo.receta.Count) continue;

            List<PreparacionRequerida> recetaTemp = new List<PreparacionRequerida>(platillo.receta);

            List<Ingrediente> ingredientesEnMesaTemp = new List<Ingrediente>(ingredientesEnMezclador);

            bool recetaCorrecta = true;

            foreach (Ingrediente ingredienteMesa in ingredientesEnMezclador)
            {
                PreparacionRequerida coincidencia = null;

                foreach (PreparacionRequerida requisito in recetaTemp)
                {
                    if (requisito.ingredienteRequerido == ingredienteMesa.tipoIngrediente &&
                        requisito.estadoRequerido == ingredienteMesa.ObtenerEstado())
                    {
                        coincidencia = requisito;
                        OnMezclaAprobada?.Invoke();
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
                return platillo; // ¡Receta encontrada!
            }
        }
        return null;
    }
    public void IntentarAprobarEmplatado(Ticket ticket)
    {
        if (portaComandas == null)
        {
            Debug.LogError("No se ha asignado PortaComandas en GestorDePlatillos.", this);
            return;
        }

        if (!portaComandas.EsTicketActivo(ticket))
        {
            Debug.Log("Solo el ticket de la casilla especial puede validar el pedido.");
            return;
        }
        if (platilloEnEmplatado && entradaEnEmplatado)
        {
            if ((platilloEnEmplatado.idPlatillo == ticket.idTicketPlatillo) && (entradaEnEmplatado.idEntrada == ticket.idTicketEntrada))
            {
                GestorInventario.Instancia.EliminarTickectActivo(ticket);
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
            if (platilloEnEmplatado.idPlatillo == ticket.idTicketPlatillo && ticket.idTicketEntrada == null)
            {
                GestorInventario.Instancia.EliminarTickectActivo(ticket);
                platilloEnMano = platilloEnEmplatado;
                platilloEnEmplatado = null;
                Destroy(platoFisicoEnEmplatado);
                OnTiketAprobado?.Invoke();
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

}