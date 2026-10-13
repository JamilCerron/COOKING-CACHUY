using UnityEngine;
using System.Collections.Generic;

public abstract class Inventario<T> : MonoBehaviour
{
    [SerializeField] protected List<Transform> puntosDeColocacion = new List<Transform>();
    public virtual bool EvaluarAnadirAInventario(T objeto)
    {
        foreach (Transform posicion in puntosDeColocacion)
        {
            if (posicion.childCount == 0)
            {
                AnadirAInventario(objeto, posicion);
                return true;
            }
        }
        return false; 
    }
    protected abstract void AnadirAInventario(T objeto, Transform posicion);
}
