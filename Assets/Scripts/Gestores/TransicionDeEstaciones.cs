using UnityEngine;

public class TransicionDeEstaciones : MonoBehaviour
{
    [Header("ANCLAS DE LAS ESTACIONES")]
    [SerializeField] private Transform anclaComedor;
    [SerializeField] private Transform anclaECorte;
    [SerializeField] private Transform anclaECoccion;
    [SerializeField] private Transform anclaEnsamblado;

    [Header("TRANSICIONABLES")]
    [SerializeField] private PortaComandas portaComandas;

    private Transform camara;

    public Transform AnclaComedor => anclaComedor;
    public Transform AnclaEnsamblado => anclaEnsamblado;

    private void Start()
    {
        camara = Camera.main.transform;

        if (GameManager.Instancia != null)
            GameManager.Instancia.OnNivelCargado += VolverAlComedor;
    }

    private void OnDestroy()
    {
        if (GameManager.Instancia != null)
            GameManager.Instancia.OnNivelCargado -= VolverAlComedor;
    }

    private void VolverAlComedor(ConfiguracionNivel nivel)
    {
        IrAComedor();
    }

    public void IrAComedor()
    {
        MoverCamaraA(anclaComedor);
    }
    public void IrECorte()
    {
        MoverCamaraA(anclaECorte);
        GestorInventario.Instancia.MoverInventarioRejillaACorte();
        portaComandas.MoverACorte();
    }

    public void IrECoccion()
    {
        MoverCamaraA(anclaECoccion);
        GestorInventario.Instancia.MoverInventarioRejillaACoccion();
        portaComandas.MoverACoccion();
    }

    public void IrEnsamblado()
    {
        MoverCamaraA(anclaEnsamblado);
        portaComandas.MoverAEmplatado();
    }

    private void MoverCamaraA(Transform anclaDestino)
    {
        camara.position = new Vector3(anclaDestino.position.x, anclaDestino.position.y, camara.position.z);
    }
}
