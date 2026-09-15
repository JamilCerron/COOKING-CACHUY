using UnityEngine;

public class SistemaColocarIngredientes : MonoBehaviour
{
    public static SistemaColocarIngredientes Instancia;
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

}
