using UnityEngine;
using static ArrastrarYSoltar;

public class SistemaCorte : MonoBehaviour
{
  [SerializeField] private Cuchillo cuchillo;
  [SerializeField] private BandejaDeCortar bandejaDeCortar;

    private void OnEnable()
    {
        cuchillo.OnCuchilloSoltadoEnBandeja += IniciarCorte;
        bandejaDeCortar.OnseHaPresionadoArea += MoverARejilla;
    }

    private void OnDisable()
    {
        cuchillo.OnCuchilloSoltadoEnBandeja -= IniciarCorte;
        bandejaDeCortar.OnseHaPresionadoArea -= MoverARejilla;
    }

    void IniciarCorte()
    {
        bandejaDeCortar.Cortar();
    }

    public void MoverARejilla(Ingrediente ingrediente)
    {        
        bool sePudoMover = GestorInventarios.Instancia.AñadirIngredienteARejilla(ingrediente.gameObject);
        //Debug.Log(sePudoMover);

        if (sePudoMover)
        {
            bandejaDeCortar.Limpiar();
            Debug.Log($"Ingrediente {ingrediente.name} movido a la rejilla");
            ingrediente = null;
        }
        else
        {
            Debug.LogWarning("La rejilla está llena. El ingrediente se queda en la bandeja.");
        }
    }
}
