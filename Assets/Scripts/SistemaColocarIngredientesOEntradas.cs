using UnityEngine;

public class SistemaColocarIngredientesOEntradas : MonoBehaviour
{
    public static SistemaColocarIngredientesOEntradas Instancia;
    private void Awake()
    {
        if (Instancia == null)
        {
            Instancia = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    [SerializeField] private Transform puntoColocacionBandeja;
    [SerializeField] private Transform puntoColocacionBasura;
    [SerializeField] private Transform puntoColocacionMezclador;
    [SerializeField] private Transform puntoColocacionBandejaFinal;

    public void ColocarIngredienteEnBandeja(Transform punto)
    {
        punto.position = puntoColocacionBandeja.position;
    }

    public void ColocarIngredienteEnBasura(Transform punto)
    {
        punto.position = puntoColocacionBasura.position;
    }

    public void ColocarIngredienteEnMezclador(Transform punto)
    {
        punto.position = puntoColocacionMezclador.position;
    }

    public void ColocarIngredienteEnBandejaFinal(Transform punto)
    {
        punto.position = puntoColocacionBandejaFinal.position;
    }

}
