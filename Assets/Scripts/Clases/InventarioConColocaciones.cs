using System.Collections.Generic;
using UnityEngine;

public abstract class InventarioConColocaciones : Inventario<Transform>
{
    [SerializeField] private List<Transform> puntosDeColocacion;
    public override bool EvaluarAnadir(Transform objeto)
    {
        foreach (Transform posicion in puntosDeColocacion)
        {
            if (posicion.childCount == 0)
            {
                Anadir(objeto);
                Colocar(objeto, posicion);

                Debug.Log($"{name}: ACEPTADO");
                return true;
            }
        }
        Debug.Log($"{name}: RECHAZADO");
        return false;
    }
    protected virtual void Colocar(Transform objeto,Transform transform)
    {
        objeto.SetParent(transform);
        objeto.localPosition = Vector3.zero;
    }
    protected virtual void Colocar(Transform posicion)
    {
    }
}
