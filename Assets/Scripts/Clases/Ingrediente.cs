using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class Ingrediente : MonoBehaviour
{
    public enum TipoIngrediente
    {
        Papa,
        Camote,
        Cebolla,
        Tomate,
        Carne,
        Pollo,
        Higado,  
        Arverja,
        Arroz,
    }
    public enum Estado
    {
        Entero,
        Cortado,
        Crudo,
        Cocido,
        Frito,
        Quemado
    }

    [SerializeField] public TipoIngrediente tipoIngrediente;
    [SerializeField] private Estado estadoActual = Estado.Entero;

    [SerializeField] private TextMeshProUGUI textoEnGameplay;

    //VISUALES
    private SpriteRenderer spriteRendererActual;
    [SerializeField] private Sprite spriteCortado;

    //NUEVAS VARIABLES PARA TIEMPO DE COCINADO Y QUEMADO
    [SerializeField] private float tiempoParaCocinarse;
    [SerializeField] private float tiempoParaQuemarse;
    public float TiempoParaCocinarse => tiempoParaCocinarse;
    public float TiempoParaQuemarse => tiempoParaQuemarse;

    private void Awake()
    {
        spriteRendererActual = GetComponent<SpriteRenderer>();
    }
    private void Start()
    {        
        if (textoEnGameplay != null)
        {
            textoEnGameplay.text = tipoIngrediente.ToString();
        }
    }
    public Estado ObtenerEstado()
    {
        return estadoActual;
    }
    public void CambiarEstado(Estado nuevoEstado)
    {
        estadoActual = nuevoEstado;
        VerificarSiEsEstadoCortado();
    }
    void VerificarSiEsEstadoCortado()
    {
        if (estadoActual == Ingrediente.Estado.Cortado)
        {
            CambiarASpriteCortado();
        }
    }
    
    void CambiarASpriteCortado()
    {
        if (!spriteCortado) return;
        spriteRendererActual.sprite = spriteCortado;
    } 

}
