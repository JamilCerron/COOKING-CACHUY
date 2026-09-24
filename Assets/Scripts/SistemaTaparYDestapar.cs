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
    [SerializeField] private GameObject SartenTapada;
    [SerializeField] private GameObject SartenSinTapar;
        
    public void IndicadorComidaCocidaFrita(string lugarDeCoccion)
    {
        GameObject tapa = null;
        
        if (lugarDeCoccion == "Olla")
        {
            tapa = OllaTapada;
        }
        else if (lugarDeCoccion == "Sarten")
        {
            tapa = SartenTapada;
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
            tapa = SartenTapada;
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
            tapa = SartenTapada;
            SpriteRenderer spriteRenderer = tapa.GetComponent<SpriteRenderer>();
            spriteRenderer.color = Color.white;
        }

    }
    public void TaparOlla()
    {
         OllaTapada.SetActive(true);
         OllaSinTapar.SetActive(false);
    }

    public void DestaparOlla()
    {
         OllaTapada.SetActive(false);
         OllaSinTapar.SetActive(true);
    }

    public void TaparSarten()
    {
         SartenTapada.SetActive(true);
         SartenSinTapar.SetActive(false);
    }

    public void DestaparSarten()
    {
         SartenSinTapar.SetActive(true);
         SartenTapada.SetActive(false);
    }
}
