using UnityEngine;
using UnityEngine.EventSystems;

/// Cambia el sprite del ingrediente según su estado (cortado, cocido, frito, quemado)
/// y mientras lo arrastras (por ejemplo: arroz en bowl en vez del saco).
/// NO modifica Ingrediente.cs: solo lee ObtenerEstado().
///
/// Lo que dejes vacío no se toca (por ejemplo, las verduras ya tienen su sprite cortado en Ingrediente).
/// Los sprites rojos "FALTA" son temporales: reemplázalos cuando tengas el dibujo.
[RequireComponent(typeof(Ingrediente))]
public class SpritesPorEstado : MonoBehaviour, IBeginDragHandler, IEndDragHandler
{
    [Tooltip("Mientras lo arrastras (ej. arroz en un bowl en vez del saco).")]
    public Sprite alArrastrar;
    [Tooltip("Solo si Ingrediente no tiene su propio sprite cortado.")]
    public Sprite cortado;
    public Sprite cocido;
    public Sprite frito;
    public Sprite quemado;

    Ingrediente ingrediente;
    SpriteRenderer sr;
    Sprite original;
    Sprite aplicado;
    bool arrastrando;

    void Awake()
    {
        ingrediente = GetComponent<Ingrediente>();
        sr = GetComponent<SpriteRenderer>();
        original = sr != null ? sr.sprite : null;
    }

    public void OnBeginDrag(PointerEventData e) { arrastrando = true; }
    public void OnEndDrag(PointerEventData e) { arrastrando = false; }

    void LateUpdate()
    {
        if (sr == null || ingrediente == null) return;

        Sprite deseado = null;
        switch (ingrediente.ObtenerEstado())
        {
            case Ingrediente.Estado.Quemado: deseado = quemado; break;
            case Ingrediente.Estado.Cocido: deseado = cocido; break;
            case Ingrediente.Estado.Frito: deseado = frito; break;
            case Ingrediente.Estado.Cortado: deseado = cortado; break;
        }
        if (deseado == null && arrastrando && EsCrudo()) deseado = alArrastrar;

        if (deseado != null)
        {
            if (sr.sprite != deseado) sr.sprite = deseado;
            aplicado = deseado;
        }
        else if (aplicado != null)
        {
            // ya no toca un sprite nuestro: vuelve al de antes (el saco, la verdura entera…)
            if (sr.sprite == aplicado) sr.sprite = original;
            aplicado = null;
        }
    }

    bool EsCrudo()
    {
        var e = ingrediente.ObtenerEstado();
        return e == Ingrediente.Estado.Entero || e == Ingrediente.Estado.Crudo;
    }
}
