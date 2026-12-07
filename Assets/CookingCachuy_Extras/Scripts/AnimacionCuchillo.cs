using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(1000)]
public class AnimacionCuchillo : MonoBehaviour
{
    public float rotacionHorizontal = 57f;
    public int golpes = 3;
    public float duracionGolpe = 0.12f;
    public float alturaGolpe = 0.6f;
    public Vector2 ajusteCuchillo = new Vector2(0.35f, 0.05f);
    public float separacionGolpes = 0.25f;
    [Range(0.5f, 1f)] public float aplastado = 0.86f;
    public float duracionSalto = 0f;
    public int ordenDibujo = 60;

    Cuchillo cuchillo;
    SpriteRenderer srCuchillo;
    TablaDePicar tabla;
    Ingrediente congelado;
    SpriteRenderer srCongelado;
    Sprite spriteCrudo;
    Sprite ultimoCrudo;
    Ingrediente ultimoIngrediente;
    bool animando;
    static Sprite pixelBlanco;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Iniciar()
    {
        AgregarATodos();
        SceneManager.sceneLoaded += (s, m) => AgregarATodos();
    }

    static void AgregarATodos()
    {
        foreach (var c in Object.FindObjectsByType<Cuchillo>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (c.GetComponent<AnimacionCuchillo>() == null)
                c.gameObject.AddComponent<AnimacionCuchillo>();
    }

    void Awake()
    {
        cuchillo = GetComponent<Cuchillo>();
        srCuchillo = GetComponent<SpriteRenderer>();
    }

    void OnEnable() { if (cuchillo != null) cuchillo.OnCuchilloSoltado += AlCortar; }
    void OnDisable() { if (cuchillo != null) cuchillo.OnCuchilloSoltado -= AlCortar; }

    void Update()
    {
        if (tabla == null) tabla = FindFirstObjectByType<TablaDePicar>();
        if (animando || tabla == null) return;
        Ingrediente ing = tabla.Ingrediente;
        if (ing == null) { ultimoIngrediente = null; return; }
        if (ing.ObtenerEstado() == Ingrediente.Estado.Cortado) return;
        var sr = ing.GetComponent<SpriteRenderer>();
        if (sr == null) return;
        ultimoIngrediente = ing;
        ultimoCrudo = sr.sprite;
    }

    void LateUpdate()
    {
        if (animando && srCongelado != null && spriteCrudo != null) srCongelado.sprite = spriteCrudo;
    }

    void AlCortar()
    {
        if (animando || tabla == null) return;
        Ingrediente ing = tabla.Ingrediente;
        if (ing == null || ing != ultimoIngrediente || !ing.transform.IsChildOf(tabla.transform)) return;
        StartCoroutine(Animar(ing));
    }

    IEnumerator Animar(Ingrediente ing)
    {
        animando = true;
        congelado = ing;
        srCongelado = ing.GetComponent<SpriteRenderer>();
        spriteCrudo = ing == ultimoIngrediente ? ultimoCrudo : null;
        Sprite spriteCortado = srCongelado != null ? srCongelado.sprite : null;

        Transform t = ing.transform;
        Collider2D[] colisiones = ing.GetComponentsInChildren<Collider2D>();
        var estabanActivas = new System.Collections.Generic.List<bool>();
        foreach (var col in colisiones) { estabanActivas.Add(col.enabled); col.enabled = false; }
        Vector3 escala = t.localScale;
        Bounds b = srCongelado != null && srCongelado.sprite != null ? srCongelado.bounds : new Bounds(t.position, Vector3.one);

        GameObject falso = new GameObject("CuchilloGolpe");
        var sr = falso.AddComponent<SpriteRenderer>();
        sr.sprite = srCuchillo != null ? srCuchillo.sprite : null;
        sr.sortingLayerID = srCuchillo != null ? srCuchillo.sortingLayerID : 0;
        sr.sortingOrder = ordenDibujo;
        falso.transform.rotation = Quaternion.Euler(0f, 0f, rotacionHorizontal);
        falso.transform.localScale = transform.lossyScale;
        if (srCuchillo != null) srCuchillo.enabled = false;

        for (int g = 0; g < golpes; g++)
        {
            float dx = (g - (golpes - 1) * 0.5f) * separacionGolpes;
            Vector3 abajo = new Vector3(b.center.x + ajusteCuchillo.x + dx, b.center.y + ajusteCuchillo.y, transform.position.z - 0.1f);
            Vector3 arriba = abajo + Vector3.up * alturaGolpe;

            for (float e = 0f; e < duracionGolpe; e += Time.deltaTime)
            {
                float k = e / duracionGolpe;
                falso.transform.position = Vector3.Lerp(arriba, abajo, k * k);
                yield return null;
            }
            falso.transform.position = abajo;

            Vector3 posOriginal = t != null ? t.position : Vector3.zero;
            if (t != null)
            {
                t.localScale = new Vector3(escala.x * (2f - aplastado), escala.y * aplastado, escala.z);
                t.position = posOriginal + Vector3.down * (b.size.y * (1f - aplastado) * 0.5f);
            }
            Impacto(new Vector3(b.center.x + dx, b.center.y, abajo.z));
            yield return new WaitForSeconds(0.04f);
            if (t != null)
            {
                t.localScale = escala;
                t.position = posOriginal;
            }

            for (float e = 0f; e < duracionGolpe * 0.6f; e += Time.deltaTime)
            {
                float k = e / (duracionGolpe * 0.6f);
                falso.transform.position = Vector3.Lerp(abajo, arriba, k);
                yield return null;
            }
        }

        Destroy(falso);
        if (srCuchillo != null) srCuchillo.enabled = true;

        if (srCongelado != null && spriteCortado != null && spriteCortado != spriteCrudo) srCongelado.sprite = spriteCortado;
        for (int i = 0; i < colisiones.Length; i++) if (colisiones[i] != null) colisiones[i].enabled = estabanActivas[i];
        animando = false;
        spriteCrudo = null;
        srCongelado = null;
        congelado = null;

        if (t != null && duracionSalto > 0f)
        {
            for (float e = 0f; e < duracionSalto; e += Time.deltaTime)
            {
                if (t == null) yield break;
                float k = e / duracionSalto;
                t.localScale = escala * Mathf.Lerp(1.15f, 1f, k);
                yield return null;
            }
            if (t != null) t.localScale = escala;
        }
    }

    void Impacto(Vector3 centro)
    {
        if (pixelBlanco == null)
        {
            var tex = new Texture2D(1, 1);
            tex.SetPixel(0, 0, Color.white);
            tex.filterMode = FilterMode.Point;
            tex.Apply();
            pixelBlanco = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
        }
        float[] angulos = { -70f, -40f, 40f, 70f };
        foreach (float a in angulos)
        {
            var go = new GameObject("Impacto");
            var r = go.AddComponent<SpriteRenderer>();
            r.sprite = pixelBlanco;
            r.sortingOrder = ordenDibujo + 1;
            float rad = a * Mathf.Deg2Rad;
            Vector3 dir = new Vector3(Mathf.Sin(rad), Mathf.Cos(rad) * 0.5f, 0f);
            go.transform.position = centro + dir * 0.55f;
            go.transform.rotation = Quaternion.Euler(0f, 0f, -a + 90f);
            go.transform.localScale = new Vector3(0.22f, 0.05f, 1f);
            StartCoroutine(Desvanecer(go, r, dir));
        }
    }

    IEnumerator Desvanecer(GameObject go, SpriteRenderer r, Vector3 dir)
    {
        Vector3 ini = go.transform.position;
        for (float e = 0f; e < 0.15f; e += Time.deltaTime)
        {
            if (go == null) yield break;
            float k = e / 0.15f;
            go.transform.position = ini + dir * 0.2f * k;
            r.color = new Color(1f, 1f, 1f, 1f - k);
            yield return null;
        }
        if (go != null) Destroy(go);
    }
}
