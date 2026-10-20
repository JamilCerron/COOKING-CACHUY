using UnityEngine;
using System.Collections.Generic;

public abstract class Inventario<T> : MonoBehaviour
{
    [SerializeField] protected List<T> elementosAlmacenados;
    public abstract bool EvaluarAnadir(T objeto);
    protected virtual void Anadir(T objeto)
    {
        elementosAlmacenados.Add(objeto);
    }
    public virtual void Limpiar()
    {
        elementosAlmacenados.Clear();
    }
}
