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
        
    public void CambiarColor(string nombreTapa)
    {
        GameObject tapa = null;
        if (nombreTapa == "tapaOlla")
        {
            tapa = tapaOlla;
        }
        else if (nombreTapa == "tapaSarten")
        {
            tapa = tapaSarten;
        }

        if (tapa != null)
        {
            SpriteRenderer spriteRenderer = tapa.GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                spriteRenderer.color = Color.green; 
            }
        }
    }

    public void CambiarColorOriginal(string nombreTapa)
    {
        GameObject tapa = null;
        if (nombreTapa == "tapaOlla")
        {
            tapa = tapaOlla;
        }
        else if (nombreTapa == "tapaSarten")
        {
            tapa = tapaSarten;
        }

        if (tapa != null)
        {
            SpriteRenderer spriteRenderer = tapa.GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                spriteRenderer.color = Color.red; 
            }
        }
    }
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
