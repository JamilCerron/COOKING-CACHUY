using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(SpriteRenderer))]
public class TachoAnimado : MonoBehaviour
{
    public Sprite[] cuadros;
    public float segundosPorCuadro = 0.05f;
    public float esperaAntesDeCerrar = 0.35f;
    public Vector2 bocaRelativa = new Vector2(0.5f, 0.49f);
    public float duracionCaida = 0.25f;
    public float distanciaMinimaArrastre = 0.15f;

    SpriteRenderer sr;
    Collider2D zona;
    Camera cam;
    float cuadro;
    float abiertoHasta;
    int mostrado = -1;

    SpriteRenderer agarrado;
    Sprite spriteAgarrado;
    Vector3 escalaAgarrado;
    Color colorAgarrado;
    Vector3 inicioArrastre;
    Vector3 posicionInicialAgarrado;
    bool habiaAgarrado;
    bool seMovio;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        zona = GetComponent<Collider2D>();
        Mostrar(0);
    }

    void Update()
    {
        if (cam == null) cam = Camera.main;
        Pointer p = Pointer.current;
        if (p != null && cam != null && zona != null)
        {
            Vector3 mundo = cam.ScreenToWorldPoint(p.position.ReadValue());
            mundo.z = 0f;

            if (p.press.wasPressedThisFrame) Agarrar(mundo);

            if (p.press.isPressed && agarrado != null)
            {
                if (agarrado.gameObject.activeInHierarchy) Recordar(agarrado);
                if (Vector2.Distance(mundo, inicioArrastre) > distanciaMinimaArrastre
                    && Vector2.Distance(agarrado.transform.position, posicionInicialAgarrado) > distanciaMinimaArrastre)
                    seMovio = true;
                if (seMovio && zona.OverlapPoint(mundo)) abiertoHasta = Time.time + esperaAntesDeCerrar;
            }

            if (p.press.wasReleasedThisFrame)
            {
                if (habiaAgarrado && seMovio && zona.OverlapPoint(mundo))
                {
                    abiertoHasta = Time.time + esperaAntesDeCerrar + duracionCaida;
                    StartCoroutine(RevisarSiSeBoto(agarrado, mundo));
                }
                agarrado = null;
                habiaAgarrado = false;
                seMovio = false;
            }
        }

        bool abrir = Time.time < abiertoHasta;
        float objetivo = abrir && cuadros != null ? cuadros.Length - 1 : 0;
        cuadro = Mathf.MoveTowards(cuadro, objetivo, Time.deltaTime / Mathf.Max(0.01f, segundosPorCuadro));
        Mostrar(Mathf.RoundToInt(cuadro));
    }

    void Agarrar(Vector3 mundo)
    {
        agarrado = null;
        habiaAgarrado = false;
        seMovio = false;
        inicioArrastre = mundo;
        SpriteRenderer mejor = null;
        foreach (Collider2D c in Physics2D.OverlapPointAll(mundo))
        {
            if (c == zona || c.transform.IsChildOf(transform)) continue;
            SpriteRenderer r = c.GetComponentInChildren<SpriteRenderer>();
            if (r == null || r.sprite == null) continue;
            if (mejor == null || r.sortingOrder > mejor.sortingOrder) mejor = r;
        }
        if (mejor != null)
        {
            if (mejor.GetComponentInParent<Cocinador>() != null) return;
            if (!Tacho.PuedeBotar(mejor.transform)) return;
            agarrado = mejor;
            habiaAgarrado = true;
            posicionInicialAgarrado = mejor.transform.position;
            Recordar(mejor);
        }
    }

    void Recordar(SpriteRenderer r)
    {
        spriteAgarrado = r.sprite;
        escalaAgarrado = r.transform.lossyScale;
        colorAgarrado = r.color;
    }

    IEnumerator RevisarSiSeBoto(SpriteRenderer objeto, Vector3 donde)
    {
        Sprite s = spriteAgarrado;
        Vector3 escala = escalaAgarrado;
        Color color = colorAgarrado;
        yield return null;
        yield return null;
        if (objeto != null && objeto.gameObject.activeInHierarchy) yield break;
        if (s != null) StartCoroutine(Caer(s, escala, color, donde));
    }

    IEnumerator Caer(Sprite s, Vector3 escala, Color color, Vector3 desde)
    {
        GameObject go = new GameObject("Botado");
        go.transform.position = desde;
        go.transform.localScale = escala;
        SpriteRenderer r = go.AddComponent<SpriteRenderer>();
        r.sprite = s;
        r.color = color;
        r.sortingLayerID = sr.sortingLayerID;
        r.sortingOrder = sr.sortingOrder + 1;

        Bounds b = sr.bounds;
        Vector3 boca = new Vector3(b.min.x + b.size.x * bocaRelativa.x, b.min.y + b.size.y * bocaRelativa.y, desde.z);

        for (float t = 0f; t < duracionCaida; t += Time.deltaTime)
        {
            float k = t / duracionCaida;
            Vector3 pos = Vector3.Lerp(desde, boca, k * k);
            pos.y += Mathf.Sin(k * Mathf.PI) * 0.3f;
            go.transform.position = pos;
            go.transform.localScale = escala * Mathf.Lerp(1f, 0.25f, k);
            go.transform.Rotate(0f, 0f, 540f * Time.deltaTime);
            Color c = color;
            c.a = color.a * (1f - k * k);
            r.color = c;
            yield return null;
        }
        Destroy(go);
    }

    public void MantenerAbierto()
    {
        abiertoHasta = Mathf.Max(abiertoHasta, Time.time + esperaAntesDeCerrar);
    }

    public void Botar(Sprite s, Vector3 escala, Color color, Vector3 desde)
    {
        abiertoHasta = Time.time + esperaAntesDeCerrar + duracionCaida;
        if (s != null) StartCoroutine(Caer(s, escala, color, desde));
    }

    void Mostrar(int i)
    {
        if (cuadros == null || cuadros.Length == 0) return;
        i = Mathf.Clamp(i, 0, cuadros.Length - 1);
        if (i == mostrado) return;
        mostrado = i;
        sr.sprite = cuadros[i];
    }
}
