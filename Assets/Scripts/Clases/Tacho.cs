using System;
using UnityEngine;

public class Tacho : MonoBehaviour, IReceptorArrastre
{
    public event Action OnIngredienteBotado;

    public bool ProcesarObjeto(Transform objeto)
    {
        OnIngredienteBotado?.Invoke();
        Destroy(objeto.gameObject);
        Debug.Log("Ingrediente destruido");
        return true;
    }
}