using UnityEngine;

public class SistemaTaparYDestapar : MonoBehaviour
{
    public static SistemaTaparYDestapar Instancia;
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
    [SerializeField] private GameObject tapaOlla;
    [SerializeField] private GameObject tapaSarten;
        
    public void TaparOlla()
    {
        if (tapaOlla != null)
        {
            tapaOlla.SetActive(true);
        }
    }

    public void DestaparOlla()
    {
        if (tapaOlla != null)
        {
            tapaOlla.SetActive(false);
        }
    }

    public void TaparSarten()
    {
        if (tapaSarten != null)
        {
            tapaSarten.SetActive(true);
        }
    }

    public void DestaparSarten()
    {
        if (tapaSarten != null)
        {
            tapaSarten.SetActive(false);
        }
    }
}
