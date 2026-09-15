using UnityEngine;

public class GestorEscenarios : MonoBehaviour
{
    [Header("Anclas de las Estaciones")]
    public Transform anclaComedor;
    public Transform anclaECorte;
    public Transform anclaECoccion;
    public Transform anclaEnsamblado;

    private Transform camara;

    private void Start()
    {
        camara = Camera.main.transform;
    }

    public void IrAComedor()
    {
        MoverCamaraA(anclaComedor);
    }
    public void IrECorte()
    {
        MoverCamaraA(anclaECorte);
        GestorInventarios.Instancia.MoverInventarioRejillaACorte();
    }

    public void IrECoccion()
    {
        MoverCamaraA(anclaECoccion);
        GestorInventarios.Instancia.MoverInventarioRejillaACoccion();
    }

    public void IrEnsamblado()
    {
        MoverCamaraA(anclaEnsamblado);
    }

    // Esta función hace el trabajo sucio
    private void MoverCamaraA(Transform anclaDestino)
    {
        camara.position = new Vector3(anclaDestino.position.x, anclaDestino.position.y, camara.position.z);
    }
}
