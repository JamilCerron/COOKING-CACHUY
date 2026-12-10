using System;
using UnityEngine;

public class Cuchillo : MonoBehaviour, IComportamientoArrastre
{
    private Vector3 posicionInicial;
    public event Action OnCuchilloSoltado;

    [Header("AUDIO")]
    [SerializeField] private ReproductorSFX reproductor;
    [SerializeField] private AudioClip clip_Cortar;
    
    public void AlIniciarArrastre()=> posicionInicial = transform.position;
    public void AlSoltar(IReceptorArrastre receptor)
    {
        if (receptor is TablaDePicar bandeja &&
            bandeja.Ingrediente != null &&
            bandeja.Ingrediente.ObtenerEstado() != Ingrediente.Estado.Cortado &&
            bandeja.Ingrediente.transform.IsChildOf(bandeja.transform))
        {
            reproductor.ReproducirSFX_Corto(clip_Cortar);
            bandeja.Cortar();
            OnCuchilloSoltado?.Invoke();
        }

        transform.position = posicionInicial;
    }
}