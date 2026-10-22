using UnityEngine;

public abstract class InventarioReceptivo : InventarioConColocaciones, IReceptorArrastre
{
    public bool ProcesarObjeto(Transform objeto)
    {
        return EvaluarAnadir(objeto);
    }
}
