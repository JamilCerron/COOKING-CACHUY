using UnityEngine;

public class Tacho : MonoBehaviour, IReceptorArrastre
{
    public bool ProcesarObjeto(Transform objeto)
    {
        Destroy(objeto.gameObject);
        return true;
    }
}