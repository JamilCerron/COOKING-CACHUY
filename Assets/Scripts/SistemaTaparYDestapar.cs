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
    [SerializeField] private GameObject OllaTapada;
    [SerializeField] private GameObject OllaSinTapar;
    [SerializeField] private GameObject Sarten;
        
    public void IndicadorComidaCocidaFrita(string lugarDeCoccion)
    {
        GameObject tapa = null;
        
        if (lugarDeCoccion == "Olla")
        {
            tapa = OllaTapada;
        }
        else if (lugarDeCoccion == "Sarten")
        {
            tapa = Sarten;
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

    public void IndicadorComidaQuemada(string lugarDeCoccion)
    {
        GameObject tapa = null;

        if (lugarDeCoccion == "Olla")
        {
            tapa = OllaTapada;
        }
        else if (lugarDeCoccion == "Sarten")
        {
            tapa = Sarten;
        }

        if (tapa != null)
        {
            SpriteRenderer spriteRenderer = tapa.GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                spriteRenderer.color = new Color(0.2f, 0.2f, 0.2f, 1f);
            }
        }
    }

    public void CambiarColorOriginal(string nombreTapa)
    {
        GameObject tapa = null;
        if (nombreTapa == "Olla")
        {
            tapa = OllaTapada;
            SpriteRenderer spriteRenderer = tapa.GetComponent<SpriteRenderer>();
            spriteRenderer.color = Color.white;
        }
        else if (nombreTapa == "Sarten")
        {
            tapa = Sarten;
            SpriteRenderer spriteRenderer = tapa.GetComponent<SpriteRenderer>();
            spriteRenderer.color = Color.red;
        }

    }
    public void TaparOlla()
    {
        if (OllaTapada != null)
        {
            OllaTapada.SetActive(true);
            OllaSinTapar.SetActive(false);
        }
    }

    public void DestaparOlla()
    {
        if (OllaTapada != null)
        {
            OllaTapada.SetActive(false);
            OllaSinTapar.SetActive(true);
        }
    }

    public void TaparSarten()
    {
        if (Sarten != null)
        {
            Sarten.SetActive(true);
        }
    }

    public void DestaparSarten()
    {
        if (Sarten != null)
        {
            Sarten.SetActive(false);
        }
    }
}
