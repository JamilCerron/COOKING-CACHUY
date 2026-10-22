using UnityEngine;

public class ComportamientoArrastreIngrediente : MonoBehaviour, IComportamientoArrastre
{
    [SerializeField] private InventarioReceptivo inventarioReceptivo;

    private Vector3 posicionInicial;
    private Transform posicionOriginalInventario;
    private Transform padreOriginal;

    public void AlIniciarArrastre()
    {
        posicionInicial = transform.position;
        padreOriginal = transform.parent;

        if (inventarioReceptivo != null)
        {
            posicionOriginalInventario = transform.parent;
            inventarioReceptivo.RetirarElemento(transform);
        }
        else
        {
            posicionOriginalInventario = null;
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
            if (receptor is BandejaDeCortar || receptor is Cocinador || receptor is Tacho)
            {
                GestorInventario.Instancia.ReponerIngredienteInfinito(gameObject, padreOriginal);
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