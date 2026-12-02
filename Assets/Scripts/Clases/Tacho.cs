using System;
using UnityEngine;

public class Tacho : MonoBehaviour, IReceptorArrastre
{
    public event Action OnIngredienteBotado;

    [Header("AUDIO")]
    [SerializeField] private ReproductorSFX reproductor;
    [SerializeField] private AudioClip clip_botar;
    public bool ProcesarObjeto(Transform objeto)
    {
        OnIngredienteBotado?.Invoke();
        Destroy(objeto.gameObject);
        Debug.Log("Ingrediente destruido");
        reproductor.ReproducirSFX_Corto(clip_botar);
        return true;
    }
}