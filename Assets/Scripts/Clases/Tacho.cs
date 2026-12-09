using System;
using UnityEngine;

public class Tacho : MonoBehaviour, IReceptorArrastre
{
    public event Action OnIngredienteBotado;

    [Header("AUDIO")]
    [SerializeField] private ReproductorSFX reproductor;
    [SerializeField] private AudioClip clip_botar;

    public bool ProcesarObjeto(Transform objeto) => ProcesarObjeto(objeto, false);

    public bool ProcesarObjeto(Transform objeto, bool forzar)
    {
        if (!forzar && !PuedeBotar(objeto)) return false;
        OnIngredienteBotado?.Invoke();
        Destroy(objeto.gameObject);
        Debug.Log("Ingrediente destruido");
        reproductor.ReproducirSFX_Corto(clip_botar);
        return true;
    }

    public static bool PuedeBotar(Transform objeto)
    {
        if (objeto == null) return false;
        if (objeto.GetComponentInParent<Cuchillo>() != null) return false;
        return true;
    }
}
