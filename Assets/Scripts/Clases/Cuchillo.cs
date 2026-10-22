using UnityEngine;

public class Cuchillo : MonoBehaviour, IComportamientoArrastre
{
    private Vector3 posicionInicial;

    public void AlIniciarArrastre()
    {
        posicionInicial = transform.position;
    }

    public void AlSoltar(IReceptorArrastre receptor)
    {
        if (receptor is BandejaDeCortar bandeja &&
            bandeja.Ingrediente != null)
        {
            bandeja.Cortar();
        }

        transform.position = posicionInicial;
    }
}