using UnityEngine;

/// Contorno punteado que marca dónde va algo en la bandeja.
/// Se esconde solo cuando ese lugar ya está ocupado.
[RequireComponent(typeof(SpriteRenderer))]
public class MarcadorPunto : MonoBehaviour
{
    public enum QueVigila { HijosDe, EntradaServida, Crema }
    public QueVigila vigila = QueVigila.HijosDe;
    [Tooltip("Para 'Hijos De': se esconde cuando este objeto tiene algo adentro (ej. el plato servido).")]
    public Transform objetivo;
    [Tooltip("Para 'Crema': qué crema marca.")]
    public TipoCrema crema;

    SpriteRenderer sr;
    void Awake() { sr = GetComponent<SpriteRenderer>(); }

    void LateUpdate()
    {
        bool ocupado = false;
        switch (vigila)
        {
            case QueVigila.HijosDe:
                ocupado = objetivo != null && objetivo.childCount > 0; break;
            case QueVigila.EntradaServida:
                ocupado = GestorDePlatillos.Instancia != null && GestorDePlatillos.Instancia.entradaEnEmplatado != null; break;
            case QueVigila.Crema:
                ocupado = GestorCremas.Instancia != null && GestorCremas.Instancia.Tiene(crema); break;
        }
        if (sr.enabled == ocupado) sr.enabled = !ocupado;
    }
}
