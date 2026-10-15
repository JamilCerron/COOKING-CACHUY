using UnityEngine;

public class TransicionDeEstaciones : MonoBehaviour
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
        GestorInventario.Instancia.MoverInventarioRejillaACorte();
        GestorInventario.Instancia.MoverInventarioTicketACorte();
    }

    public void IrECoccion()
    {
        MoverCamaraA(anclaECoccion);
        GestorInventario.Instancia.MoverInventarioRejillaACoccion();
        GestorInventario.Instancia.MoverInventarioTicketACoccion();
    }

    public void IrEnsamblado()
    {
        MoverCamaraA(anclaEnsamblado);
        GestorInventario.Instancia.MoverInventarioTicketAEmplatado();
    }

    // Esta función hace el trabajo sucio
    private void MoverCamaraA(Transform anclaDestino)
    {
        camara.position = new Vector3(anclaDestino.position.x, anclaDestino.position.y, camara.position.z);
    }
}
