using UnityEngine;
using UnityEngine.UIElements;

public class Rejilla : Inventario<Transform>
{
    protected override void AnadirAInventario(Transform ingrediente, Transform posicion)
    {
        ingrediente.SetParent(posicion);
        ingrediente.localPosition = Vector3.zero;
    }
}
