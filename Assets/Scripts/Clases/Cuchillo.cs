using System;
using UnityEngine;

public class Cuchillo : MonoBehaviour, IComportamientoArrastre
{
    private Vector3 posicionInicial;
    public event Action OnCuchilloSoltado;
    public void AlIniciarArrastre()
    {
        posicionInicial = transform.position;
    }

    public void AlSoltar(IReceptorArrastre receptor)
    {
        if (receptor is TablaDePicar bandeja &&
            bandeja.Ingrediente != null)
        {
            bandeja.Cortar();
            OnCuchilloSoltado?.Invoke();
        }

        transform.position = posicionInicial;
    }
}