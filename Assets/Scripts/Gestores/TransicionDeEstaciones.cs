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

    [Header("AUDIO")]
    [SerializeField] private ReproductorSFX reproductor;
    [SerializeField] private AudioClip clip_trasladarEstacion;
    
    private Transform camara;

    public Transform AnclaComedor => anclaComedor;
    public Transform AnclaEnsamblado => anclaEnsamblado;

    private void Start()
    {
        camara = Camera.main.transform;

        if (GameManager.Instancia != null)
        {
            GameManager.Instancia.OnNivelCargado += VolverAlComedor;
            GameManager.Instancia.OnLimpiarPartida += VolverAlComedorAlLimpiar;
        }
    }

    private void OnDestroy()
    {
        if (GameManager.Instancia != null)
        {
            GameManager.Instancia.OnNivelCargado -= VolverAlComedor;
            GameManager.Instancia.OnLimpiarPartida -= VolverAlComedorAlLimpiar;
        }
    }

    private void VolverAlComedorAlLimpiar()
    {
        IrAComedor(false);
    }

    private void VolverAlComedor(ConfiguracionNivel nivel)
    {
        IrAComedor(false);
    }

    public void IrAComedor(bool reproducirSFX)
    {
        MoverCamaraA(anclaComedor,reproducirSFX);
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

    private void MoverCamaraA(Transform anclaDestino, bool reproducirSFX = true)
    {
        if(reproducirSFX) reproductor.ReproducirSFX_Corto(clip_trasladarEstacion);
        camara.position = new Vector3(anclaDestino.position.x, anclaDestino.position.y, camara.position.z);
    }
}
