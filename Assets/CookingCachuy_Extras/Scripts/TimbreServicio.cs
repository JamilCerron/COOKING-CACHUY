using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

/// Timbre de servicio de la zona de emplatado.
/// Al tocarlo: suena (animación del sprite sheet) y baja la tapa del plato para cocinarlo.
/// Cómo ponerlo: arrastra el sprite "timbre" a la escena y agrégale este componente.
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(BoxCollider2D))]
public class TimbreServicio : MonoBehaviour, IPointerClickHandler
{
    [Tooltip("Sprite sheet del timbre (frames en fila). Vacío = Resources/CookingCachuy/timbre_sheet.")]
    public Texture2D hoja;
    public int cantidadFrames = 7;
    [Tooltip("Cuánto dura cada frame (segundos). El primero es el reposo.")]
    public float[] duracion = { 0f, 0.07f, 0.07f, 0.07f, 0.07f, 0.07f, 0.1f };
    public AudioClip sonido;
    public int ordenDibujo = 20;
    [Tooltip("Si está activo, tocar el timbre baja la tapa del plato.")]
    public bool cocinarAlTocar = true;

    SpriteRenderer sr;
    Sprite[] frames;
    bool sonando;

    void Reset()
    {
        var r = GetComponent<SpriteRenderer>();
        if (r != null) r.sortingOrder = ordenDibujo;
    }

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        frames = hoja != null ? HojaSprites.Cortar(hoja, cantidadFrames) : HojaSprites.Cargar("CookingCachuy/timbre_sheet", cantidadFrames);
        if (frames.Length > 0) sr.sprite = frames[0];
    }

    public void OnPointerClick(PointerEventData e)
    {
        if (e.dragging) return;
        Sonar();
        if (cocinarAlTocar && PlatoArmado.Instancia != null) PlatoArmado.Instancia.Tocar();
    }

    /// También se puede llamar desde otro script para que suene.
    public void Sonar()
    {
        if (sonando || frames == null || frames.Length == 0) return;
        StartCoroutine(Animar());
    }

    IEnumerator Animar()
    {
        sonando = true;
        if (sonido != null)
        {
            var cam = Camera.main;
            AudioSource.PlayClipAtPoint(sonido, cam != null ? cam.transform.position : transform.position);
        }
        for (int i = 1; i < frames.Length; i++)
        {
            sr.sprite = frames[i];
            yield return new WaitForSeconds(i < duracion.Length ? duracion[i] : 0.07f);
        }
        sr.sprite = frames[0];
        sonando = false;
    }
}
