using UnityEngine;

public abstract class InventarioReceptivo : InventarioConColocaciones
{
    private void OnEnable()
    {
        ObjetoArrastrable.OnEnInventario += EvaluarAnadir;
    }
    private void OnDisable()
    {
        ObjetoArrastrable.OnEnInventario -= EvaluarAnadir;
    }
}
