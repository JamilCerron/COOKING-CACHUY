using System.Collections;
using UnityEngine;

/// Animación de la tapa metálica (cloche) del plato de emplatado.
/// Baja la tapa → se sacude con vapor → se levanta con un "puff":
///   - si coincide con un pedido, aparece el platillo terminado con chispitas;
///   - si no, sale humo gris y los ingredientes se quedan en el plato.
/// Se agrega solo al plato (PlatoArmado). Los sprites salen de Resources/CookingCachuy
/// (tapa, puff y el sprite sheet chispa_sheet); puedes poner los tuyos en los campos de abajo.
public class TapaPlato : MonoBehaviour
{
    [Header("Sprites (vacío = los de Resources/CookingCachuy)")]
    public Sprite spriteTapa;
    public Sprite spritePuff;
    public Sprite spriteChispa;
    [Tooltip("Sprite sheet de la chispita (frames cuadrados en fila). Vacío = Resources/CookingCachuy/chispa_sheet.")]
    public Texture2D hojaChispa;
    Sprite[] framesChispa;
    public float duracionChispa = 0.45f;

    [Header("Tamaño y posición")]
    [Tooltip("El dibujo del plato que la tapa debe cubrir. Vacío = busca el objeto \"Plato\".")]
    public SpriteRenderer platoVisual;
    [Tooltip("Ancho de la tapa comparado con el ancho del plato.")]
    public float anchoRelativo = 1.06f;
    [Tooltip("Altura del borde de la tapa sobre el plato (0 = borde de abajo del plato, 0.5 = centro).")]
    [Range(0f, 0.6f)] public float alturaBorde = 0.1f;
    [Tooltip("Ajuste fino de dónde se apoya la tapa (en unidades).")]
    public Vector2 ajusteTapa = Vector2.zero;
    [Tooltip("Pone el platillo terminado encima de este plato.")]
    public bool platilloEnElPlato = true;
    public Vector2 ajustePlatillo = Vector2.zero;
    public int ordenDibujo = 60;

    [Header("Tiempos")]
    public float tiempoBajar = 0.3f;
    public float tiempoCocinar = 0.7f;
    public float tiempoSubir = 0.35f;

    [Header("Sonidos (opcionales)")]
    public AudioClip sonidoTapa;
    public AudioClip sonidoPuff;
    public AudioClip sonidoListo;
    public AudioClip sonidoError;

    int capa; // misma capa de dibujo que los ingredientes del plato
    static readonly Color Gris = new Color(0.55f, 0.55f, 0.58f, 1f);
    readonly System.Collections.Generic.List<GameObject> creados = new System.Collections.Generic.List<GameObject>();

    void Awake()
    {
        if (spriteTapa == null) spriteTapa = Resources.Load<Sprite>("CookingCachuy/tapa");
        if (platoVisual == null) platoVisual = BuscarPlatoVisual();
        if (spritePuff == null) spritePuff = Resources.Load<Sprite>("CookingCachuy/puff");
        if (spriteChispa == null) spriteChispa = Resources.Load<Sprite>("CookingCachuy/chispa");
        framesChispa = hojaChispa != null ? HojaSprites.Cortar(hojaChispa) : HojaSprites.Cargar("CookingCachuy/chispa_sheet");
    }

    public void Tapar(PlatoArmado plato) => StartCoroutine(Secuencia(plato));

    public void Cancelar()
    {
        StopAllCoroutines();
        foreach (var go in creados) if (go != null) Destroy(go);
        creados.Clear();
    }

    GameObject Crear(string nombre)
    {
        creados.RemoveAll(g => g == null);
        var go = new GameObject(nombre);
        creados.Add(go);
        return go;
    }

    IEnumerator Secuencia(PlatoArmado plato)
    {
        plato.Ocupado = true;
        Bounds b = platoVisual != null ? platoVisual.bounds : plato.Limites;
        var ref_ = plato.GetComponentInChildren<SpriteRenderer>();
        capa = ref_ != null ? ref_.sortingLayerID : 0;
        float z = transform.position.z - 0.5f;

        // ---- crear la tapa ----
        var go = Crear("Tapa (cloche)");
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = spriteTapa;
        sr.sortingLayerID = capa; sr.sortingOrder = ordenDibujo;
        float escala = 1f;
        if (spriteTapa != null) escala = b.size.x * anchoRelativo / spriteTapa.bounds.size.x;
        Vector3 esc = Vector3.one * escala;
        go.transform.localScale = esc;
        float alto = spriteTapa != null ? spriteTapa.bounds.size.y * escala : 1f;
        Vector3 abajo = new Vector3(b.center.x, b.min.y + b.size.y * alturaBorde + alto * 0.5f, z) + (Vector3)ajusteTapa;
        Vector3 arriba = abajo + Vector3.up * 3f;

        // ---- 1. baja ----
        for (float t = 0; t < tiempoBajar; t += Time.deltaTime)
        {
            float k = t / tiempoBajar;
            go.transform.position = Vector3.LerpUnclamped(arriba, abajo, k * k);
            sr.color = new Color(1, 1, 1, Mathf.Clamp01(k * 3f));
            yield return null;
        }
        go.transform.position = abajo; sr.color = Color.white;
        Sonar(sonidoTapa);
        Puff(abajo + new Vector3(-b.extents.x, -alto * 0.4f), 0.5f, Color.white, new Vector2(-1f, 0.2f));
        Puff(abajo + new Vector3(b.extents.x, -alto * 0.4f), 0.5f, Color.white, new Vector2(1f, 0.2f));
        // aplastón al caer
        for (float t = 0; t < 0.12f; t += Time.deltaTime)
        {
            float k = t / 0.12f;
            float s = Mathf.Sin(k * Mathf.PI);
            go.transform.localScale = new Vector3(esc.x * (1 + 0.08f * s), esc.y * (1 - 0.1f * s), 1);
            yield return null;
        }
        go.transform.localScale = esc;

        // ---- 2. se cocina: sacudida y vapor ----
        float sigVapor = 0f;
        for (float t = 0; t < tiempoCocinar; t += Time.deltaTime)
        {
            float a = Mathf.Sin(t * 45f) * 4f * (1f - t / tiempoCocinar * 0.5f);
            go.transform.rotation = Quaternion.Euler(0, 0, a);
            go.transform.position = abajo + Vector3.up * Mathf.Abs(Mathf.Sin(t * 22f)) * 0.04f;
            if (t >= sigVapor)
            {
                float lado = Random.value < 0.5f ? -1f : 1f;
                Puff(abajo + new Vector3(lado * b.extents.x * 0.9f, -alto * 0.35f), 0.3f, Color.white, new Vector2(lado * 0.4f, 1f));
                sigVapor = t + 0.18f;
            }
            yield return null;
        }
        go.transform.rotation = Quaternion.identity;
        go.transform.position = abajo;

        // ---- 3. ¿salió bien? ----
        Platillo receta = plato.BuscarReceta();
        Transform platillo = null;
        if (receta != null)
        {
            platillo = plato.Completar(receta);
            if (platillo != null)
            {
                if (platilloEnElPlato)
                {
                    Vector3 p = plato.transform.position + (Vector3)ajustePlatillo;
                    p.z = platillo.position.z;
                    platillo.position = p;
                }
                foreach (var r in platillo.GetComponentsInChildren<Renderer>()) r.enabled = false;
            }
        }

        // ---- 4. sube con puff ----
        bool ok = receta != null;
        Color humo = ok ? Color.white : Gris;
        Sonar(sonidoPuff);
        Vector3 c = new Vector3(b.center.x, b.center.y, z);
        for (int i = 0; i < 7; i++)
        {
            float ang = Mathf.Lerp(200f, -20f, i / 6f) * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang) * 0.6f + 0.3f);
            Puff(c + (Vector3)(dir * b.extents.x * 0.5f), ok ? 0.75f : 0.6f, humo, dir * 1.4f);
        }
        if (platillo != null) StartCoroutine(Aparecer(platillo));

        Vector3 desde = go.transform.position;
        for (float t = 0; t < tiempoSubir; t += Time.deltaTime)
        {
            float k = t / tiempoSubir;
            go.transform.position = Vector3.Lerp(desde, desde + Vector3.up * 2.5f, 1 - (1 - k) * (1 - k));
            sr.color = new Color(1, 1, 1, 1 - k);
            yield return null;
        }
        Destroy(go);

        Vector3 aviso = plato.transform.position + Vector3.up * 1.2f;
        if (ok)
        {
            Sonar(sonidoListo);
            for (int i = 0; i < 7; i++) StartCoroutine(Chispa(c + (Vector3)(Random.insideUnitCircle * b.extents.x * 0.9f), i * 0.1f));
        }
        else
        {
            Sonar(sonidoError);
            AvisoFlotante.Mostrar("No coincide con ningún pedido", aviso, new Color(0.9f, 0.2f, 0.2f));
            yield return plato.Temblar();
        }
        plato.Ocupado = false;
    }

    IEnumerator Aparecer(Transform platillo)
    {
        Vector3 e = platillo.localScale;
        foreach (var r in platillo.GetComponentsInChildren<Renderer>()) r.enabled = true;
        for (float t = 0; t < 0.3f; t += Time.deltaTime)
        {
            if (platillo == null) yield break;
            float k = t / 0.3f;
            float s = k < 0.6f ? Mathf.Lerp(0.6f, 1.12f, k / 0.6f) : Mathf.Lerp(1.12f, 1f, (k - 0.6f) / 0.4f);
            platillo.localScale = e * s;
            yield return null;
        }
        if (platillo != null) platillo.localScale = e;
    }

    // ---------- efectos ----------
    void Puff(Vector3 pos, float tam, Color color, Vector2 dir) => StartCoroutine(PuffRutina(pos, tam, color, dir));

    IEnumerator PuffRutina(Vector3 pos, float tam, Color color, Vector2 dir)
    {
        if (spritePuff == null) yield break;
        var go = Crear("Puff");
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = spritePuff; sr.sortingLayerID = capa; sr.sortingOrder = ordenDibujo + 1; sr.color = color;
        go.transform.position = pos;
        float baseEsc = tam / Mathf.Max(0.01f, spritePuff.bounds.size.x);
        float dur = 0.5f;
        for (float t = 0; t < dur; t += Time.deltaTime)
        {
            float k = t / dur;
            go.transform.position = pos + (Vector3)(dir * k * 0.6f) + Vector3.up * k * 0.25f;
            go.transform.localScale = Vector3.one * baseEsc * Mathf.Lerp(0.5f, 1.2f, Mathf.Sqrt(k));
            var col = color; col.a = k < 0.5f ? 1f : 1f - (k - 0.5f) * 2f; sr.color = col;
            yield return null;
        }
        Destroy(go);
    }

    IEnumerator Chispa(Vector3 pos, float espera)
    {
        bool anim = framesChispa != null && framesChispa.Length > 0;
        if (!anim && spriteChispa == null) yield break;
        yield return new WaitForSeconds(espera);
        var go = Crear("Chispa");
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = anim ? framesChispa[0] : spriteChispa; sr.sortingLayerID = capa; sr.sortingOrder = ordenDibujo + 2;
        go.transform.position = pos;
        float dur = anim ? duracionChispa : 0.6f;
        for (float t = 0; t < dur; t += Time.deltaTime)
        {
            float k = t / dur;
            if (anim) sr.sprite = framesChispa[Mathf.Min(framesChispa.Length - 1, (int)(k * framesChispa.Length))];
            else go.transform.localScale = Vector3.one * Mathf.Sin(k * Mathf.PI) * 1.2f;
            go.transform.position = pos + Vector3.up * k * 0.15f;
            yield return null;
        }
        Destroy(go);
    }

    // el dibujo del plato: un objeto "Plato" con sprite encima de este punto, o el sprite más grande que lo contenga
    SpriteRenderer BuscarPlatoVisual()
    {
        Vector3 p = transform.position;
        SpriteRenderer mejor = null;
        foreach (var r in FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))
        {
            if (!r.bounds.Contains(new Vector3(p.x, p.y, r.bounds.center.z))) continue;
            if (r.gameObject.name == "Plato") return r;
        }
        foreach (var r in GetComponentsInChildren<SpriteRenderer>())
            if (mejor == null || r.bounds.size.x > mejor.bounds.size.x) mejor = r;
        return mejor;
    }

    void Sonar(AudioClip clip)
    {
        if (clip == null) return;
        var cam = Camera.main;
        AudioSource.PlayClipAtPoint(clip, cam != null ? cam.transform.position : transform.position);
    }
}
