using System.Security.Cryptography;
using UnityEngine;

public class ComportamientoArrastreIngrediente : MonoBehaviour, IComportamientoArrastre
{
    [SerializeField] private InventarioReceptivo inventarioReceptivo;

    private Vector3 posicionInicial;
    private Transform posicionOriginalInventario;
    private Transform padreOriginal;
    private Transform posicionOrigenInicial;
    private void Awake()
    {
        Ingrediente ingrediente = GetComponent<Ingrediente>();

        if (ingrediente != null &&
            (ingrediente.tipoIngrediente == Ingrediente.TipoIngrediente.Papa ||
             ingrediente.tipoIngrediente == Ingrediente.TipoIngrediente.Higado))
        {
            posicionOrigenInicial = transform.parent;
        }
    }
    public void AlIniciarArrastre()
    {
        posicionInicial = transform.position;

        Transform nuevoPadre = transform.parent;

        if (nuevoPadre != null && nuevoPadre.name != "PuntoDeColocacion")
        {
            padreOriginal = nuevoPadre;
        }

        Debug.Log($"Padre conservado: {padreOriginal}");

        if (inventarioReceptivo != null)
        {
            posicionOriginalInventario = transform.parent;
            inventarioReceptivo.RetirarElemento(transform);
        }
    }

    public void AlSoltar(IReceptorArrastre receptor)
    {
        // CASO 1: recuperar la casilla original.
        if (receptor is InventarioReceptivo inventarioDestino &&
            inventarioDestino == inventarioReceptivo &&
            inventarioDestino.RestaurarEnPosicion(
                transform, posicionOriginalInventario))
        {
            return;
        }

        // CASO 2: el receptor acepta el ingrediente.
        if (receptor != null && receptor.ProcesarObjeto(transform))
        {
            if (receptor is Tacho)
            {
                Ingrediente ingrediente = GetComponent<Ingrediente>();

                Transform destinoReposicion = padreOriginal;

                if (ingrediente != null &&
                    (ingrediente.tipoIngrediente == Ingrediente.TipoIngrediente.Papa ||
                     ingrediente.tipoIngrediente == Ingrediente.TipoIngrediente.Higado))
                {
                    destinoReposicion = posicionOrigenInicial;
                }

                GestorInventario.Instancia.ReponerIngredienteInfinito(
                    gameObject, destinoReposicion, true);
            }
            else if (receptor is TablaDePicar || receptor is Cocinador)
            {
                GestorInventario.Instancia.ReponerIngredienteInfinito(gameObject, padreOriginal, false);

            }

            inventarioReceptivo = receptor as InventarioReceptivo;

            posicionOriginalInventario = inventarioReceptivo != null
                ? transform.parent
                : null;

            return;
        }

        // CASO 3: el receptor rechaza el ingrediente.
        if (receptor != null)
        {
            RestaurarOrigen();
            return;
        }

        // CASO 4: se suelta fuera de un receptor.
        if (inventarioReceptivo != null)
        {
            RestaurarEnInventarioAnterior();
            return;
        }

        // CASO 5: el ingrediente estaba libre.
        RestaurarPosicionInicial();

        transform.position = posicionInicial;
    }

    private void RestaurarOrigen()
    {
        if (inventarioReceptivo != null)
        {
            RestaurarEnInventarioAnterior();
            return;
        }

        RestaurarPosicionInicial();
    }

    private void RestaurarEnInventarioAnterior()
    {
        if (inventarioReceptivo.RestaurarEnPosicion(
            transform, posicionOriginalInventario))
        {
            return;
        }

        if (!inventarioReceptivo.EvaluarAnadir(transform))
        {
            RestaurarPosicionInicial();
        }
    }

    private void RestaurarPosicionInicial()
    {
        transform.position = posicionInicial;
    }

}