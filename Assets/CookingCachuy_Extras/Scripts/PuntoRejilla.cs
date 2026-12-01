using UnityEngine;

/// Marca editable de dónde va una rejilla en una estación.
/// En el editor (sin Play) se ve la rejilla semitransparente: muévela, escálala o voltéala (Flip X) aquí mismo.
/// Al darle Play se esconde y la rejilla de verdad toma su lugar, tamaño y volteo.
[ExecuteAlways]
[RequireComponent(typeof(SpriteRenderer))]
public class PuntoRejilla : MonoBehaviour
{
    [Range(0f, 1f)] public float transparenciaEnEditor = 0.6f;
    SpriteRenderer sr;

    public bool Volteado => sr != null && sr.flipX;

    void OnEnable() { sr = GetComponent<SpriteRenderer>(); Actualizar(); }
    void Update() { Actualizar(); }

    void Actualizar()
    {
        if (sr == null) return;
        bool editor = !Application.isPlaying;
        if (sr.enabled != editor) sr.enabled = editor;
        var c = sr.color; c.a = transparenciaEnEditor; sr.color = c;
    }
}
