using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(SpriteRenderer))]
public class CampanaServicio : MonoBehaviour, IPointerClickHandler
{
    public Sprite spriteNormal;
    public Sprite spritePresionada;
    public int ordenDibujo = 20;
    public Color colorApagado = new Color(0.65f, 0.65f, 0.65f, 1f);
    public AudioClip sonido;

    SpriteRenderer sr;
    Vector3 escala;
    bool animando;

    public static CampanaServicio Crear(PlatoArmado plato, Vector3 posicion)
    {
        var go = new GameObject("Campana");
        go.transform.position = new Vector3(posicion.x, posicion.y, plato.transform.position.z);
        var r = go.AddComponent<SpriteRenderer>();
        var ref_ = plato.GetComponentInChildren<SpriteRenderer>();
        if (ref_ == null) ref_ = FindFirstObjectByType<Emplatado>()?.GetComponentInChildren<SpriteRenderer>();
        if (ref_ != null) r.sortingLayerID = ref_.sortingLayerID;
        return go.AddComponent<CampanaServicio>();
    }

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (spriteNormal == null) spriteNormal = Resources.Load<Sprite>("CookingCachuy/campana");
        if (spritePresionada == null) spritePresionada = Resources.Load<Sprite>("CookingCachuy/campana_presionada");
        if (sr.sprite == null) sr.sprite = spriteNormal;
        sr.sortingOrder = ordenDibujo;
        escala = transform.localScale;
        if (GetComponent<Collider2D>() == null) gameObject.AddComponent<BoxCollider2D>();
    }

    void Update()
    {
        var p = PlatoArmado.Instancia;
        bool activo = p != null && p.Cantidad > 0 && !p.Ocupado;
        sr.color = activo ? Color.white : colorApagado;
    }

    public void OnPointerClick(PointerEventData e)
    {
        if (animando) return;
        StartCoroutine(Tocar());
        if (sonido != null)
        {
            var cam = Camera.main;
            AudioSource.PlayClipAtPoint(sonido, cam != null ? cam.transform.position : transform.position);
        }
        if (PlatoArmado.Instancia != null) PlatoArmado.Instancia.Tocar();
    }

    IEnumerator Tocar()
    {
        animando = true;
        if (spritePresionada != null) sr.sprite = spritePresionada;
        transform.localScale = new Vector3(escala.x * 1.06f, escala.y * 0.92f, escala.z);
        yield return new WaitForSeconds(0.1f);
        transform.localScale = escala;
        sr.sprite = spriteNormal;
        for (float t = 0; t < 0.25f; t += Time.deltaTime)
        {
            float a = Mathf.Sin(t * 70f) * 6f * (1f - t / 0.25f);
            transform.rotation = Quaternion.Euler(0, 0, a);
            yield return null;
        }
        transform.rotation = Quaternion.identity;
        animando = false;
    }
}
