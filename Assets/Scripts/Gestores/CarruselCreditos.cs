using UnityEngine;
using UnityEngine.UI;

public class CarruselCreditos : MonoBehaviour
{
    [SerializeField] private GameObject[] paginas;
    [SerializeField] private Button botonAnterior;
    [SerializeField] private Button botonSiguiente;

    private int indiceActual;

    private void Awake()
    {
        if (botonAnterior != null)
            botonAnterior.onClick.AddListener(PaginaAnterior);

        if (botonSiguiente != null)
            botonSiguiente.onClick.AddListener(PaginaSiguiente);
    }

    private void OnEnable()
    {
        Mostrar(0);
    }

    public void PaginaSiguiente()
    {
        Mostrar(indiceActual + 1);
    }

    public void PaginaAnterior()
    {
        Mostrar(indiceActual - 1);
    }

    public void Mostrar(int indice)
    {
        if (paginas == null || paginas.Length == 0)
            return;

        int total = paginas.Length;
        indiceActual = ((indice % total) + total) % total;

        for (int i = 0; i < total; i++)
        {
            if (paginas[i] != null)
                paginas[i].SetActive(i == indiceActual);
        }
    }
}
