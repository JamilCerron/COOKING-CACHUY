using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using TMPro;
using UnityEngine;

public class BurbujasApuro : MonoBehaviour
{
    [Header("Textos (usa {mesa} para el número de mesa)")]
    [TextArea(1, 2)] public List<string> textosCasual = new List<string>(TextosCasual);
    [TextArea(1, 2)] public List<string> textosImpaciente = new List<string>(TextosImpaciente);
    [TextArea(1, 2)] public List<string> textosEnojado = new List<string>(TextosEnojado);

    static readonly string[] TextosCasual =
    {
        "Señito, no se olvide mi yapa",
        "¡Bien taipá, ah!",
        "Con harto arrocito, porfa",
        "¿Me pone su ajicito aparte?",
        "¡Huele riquísimo, seño!",
        "Bien servidito, caserita",
        "Seño, ¿hay chichita?",
        "¡Qué rico huele, mano!"
    };

    static readonly string[] TextosImpaciente =
    {
        "¡Ya pe, seño!",
        "¡Al toque, pe!",
        "¿Y mi lomito, casera?",
        "¡Rapidito, que tengo chamba!",
        "¡Se me acaba el break, seño!",
        "¿Falta mucho, caserita?",
        "¡Mesa {mesa} esperando, ah!"
    };

    static readonly string[] TextosEnojado =
    {
        "¡Oe, ya pe!",
        "¡Ya me voy, ah!",
        "¡¿Hasta cuándo, seño?!",
        "¡Me muero de hambre!",
        "¡Asu, qué lento!",
        "¡Mesa {mesa} se va, ah!",
        "¡Habla, seño, mi plato!"
    };

    [ContextMenu("Poner textos peruanos")]
    public void PonerTextosPeruanos()
    {
        textosCasual = new List<string>(TextosCasual);
        textosImpaciente = new List<string>(TextosImpaciente);
        textosEnojado = new List<string>(TextosEnojado);
    }

    [Header("Apariencia")]
    public TMP_FontAsset fuente;
    public float tamanoTexto = 3f;
    public Color colorTexto = new Color32(28, 29, 36, 255);
    public Color fondoCasual = new Color32(255, 255, 255, 255);
    public Color fondoImpaciente = new Color32(255, 251, 239, 255);
    public Color fondoEnojado = new Color32(246, 177, 177, 255);
    public Sprite spriteCuerpo;
    public Sprite spriteCola;
    public Vector2 relleno = new Vector2(0.35f, 0.2f);
    public int ordenDibujo = 70;

    [Header("Dónde salen")]
    public Transform ancla;
    public Vector2 desplazamiento = new Vector2(0f, 1.3f);
    public float separacionHorizontal = 1.6f;

    [Header("Cuándo salen")]
    public float intervaloCasualMinimo = 8f;
    public float intervaloCasualMaximo = 14f;
    [Range(0f, 1f)] public float probabilidadCasual = 0.6f;
    [Range(0f, 1f)] public float impacienteDesde = 0.4f;
    [Range(0f, 1f)] public float enojadoDesde = 0.75f;
    public float intervaloMinimo = 3.5f;
    public float intervaloMaximo = 6f;
    public float duracion = 2.5f;
    public int maximoALaVez = 2;
    public bool pausarEnTutorial = true;

    static readonly FieldInfo campoTranscurrido =
        typeof(Cliente).GetField("tiempoTranscurrido", BindingFlags.Instance | BindingFlags.NonPublic);
    static readonly FieldInfo campoEspera =
        typeof(Cliente).GetField("tiempoEsperaPlatillo", BindingFlags.Instance | BindingFlags.NonPublic);
    static readonly FieldInfo campoEmocion =
        typeof(Cliente).GetField("estadoEmocionalActual", BindingFlags.Instance | BindingFlags.NonPublic);

    readonly List<GameObject> activas = new List<GameObject>();
    float proxima;
    float proximaCasual;
    string ultimoTexto;
    int siguienteLado;

    void Start()
    {
        if (ancla == null) ancla = transform;
        proxima = Time.time + Random.Range(intervaloMinimo, intervaloMaximo);
        proximaCasual = Time.time + Random.Range(2f, 5f);
    }

    void Update()
    {
        activas.RemoveAll(b => b == null);
        if (pausarEnTutorial && TutorialManager.Instancia != null && TutorialManager.Instancia.enTutorial) return;
        if (Time.time < proxima) return;
        proxima = Time.time + Random.Range(intervaloMinimo, intervaloMaximo);

        if (activas.Count >= maximoALaVez) return;

        Cliente enojado = null, impaciente = null;
        List<Cliente> tranquilos = new List<Cliente>();
        foreach (Cliente c in FindObjectsByType<Cliente>(FindObjectsSortMode.None))
        {
            if (c == null || c.ObtenerEstadoEspera() != Cliente.EstadoEspera.EsperandoPlatillo) continue;
            Cliente.EstadoEmocional e = Nivel(c);
            if (e == Cliente.EstadoEmocional.Enojado) { if (enojado == null) enojado = c; }
            else if (e == Cliente.EstadoEmocional.Impaciente) { if (impaciente == null) impaciente = c; }
            else tranquilos.Add(c);
        }

        Cliente elegido;
        List<string> lista;
        Color fondo;
        if (enojado != null) { elegido = enojado; lista = textosEnojado; fondo = fondoEnojado; }
        else if (impaciente != null) { elegido = impaciente; lista = textosImpaciente; fondo = fondoImpaciente; }
        else
        {
            if (tranquilos.Count == 0 || Time.time < proximaCasual) return;
            proximaCasual = Time.time + Random.Range(intervaloCasualMinimo, intervaloCasualMaximo);
            if (Random.value > probabilidadCasual) return;
            elegido = tranquilos[Random.Range(0, tranquilos.Count)];
            lista = textosCasual;
            fondo = fondoCasual;
        }

        string texto = Elegir(lista);
        if (string.IsNullOrEmpty(texto)) return;
        texto = texto.Replace("{mesa}", elegido.NumeroMesa.ToString());

        activas.Add(Crear(texto, fondo));
    }

    Cliente.EstadoEmocional Nivel(Cliente c)
    {
        Cliente.EstadoEmocional e = Emocion(c);
        if (campoTranscurrido == null || campoEspera == null) return e;
        float total = System.Convert.ToSingle(campoEspera.GetValue(c));
        float pasado = System.Convert.ToSingle(campoTranscurrido.GetValue(c));
        if (total <= 0f) return e;
        float f = pasado / total;
        if (f >= enojadoDesde || e == Cliente.EstadoEmocional.Enojado) return Cliente.EstadoEmocional.Enojado;
        if (f >= impacienteDesde || e == Cliente.EstadoEmocional.Impaciente) return Cliente.EstadoEmocional.Impaciente;
        return Cliente.EstadoEmocional.Feliz;
    }

    static Cliente.EstadoEmocional Emocion(Cliente c)
    {
        if (campoEmocion == null) return Cliente.EstadoEmocional.Feliz;
        return (Cliente.EstadoEmocional)campoEmocion.GetValue(c);
    }

    string Elegir(List<string> lista)
    {
        if (lista == null || lista.Count == 0) return null;
        string t = lista[Random.Range(0, lista.Count)];
        if (lista.Count > 1 && t == ultimoTexto) t = lista[(lista.IndexOf(t) + 1) % lista.Count];
        ultimoTexto = t;
        return t;
    }

    GameObject Crear(string texto, Color fondo)
    {
        float lado = activas.Count == 0 ? 0f : (siguienteLado++ % 2 == 0 ? -1f : 1f) * separacionHorizontal;
        Vector3 pos = ancla.position + new Vector3(desplazamiento.x + lado, desplazamiento.y, -0.2f);

        GameObject raiz = new GameObject("BurbujaApuro");
        raiz.transform.position = pos;

        GameObject goTexto = new GameObject("Texto");
        goTexto.transform.SetParent(raiz.transform, false);
        TextMeshPro tmp = goTexto.AddComponent<TextMeshPro>();
        if (fuente != null) tmp.font = fuente;
        tmp.text = texto;
        tmp.fontSize = tamanoTexto;
        tmp.color = colorTexto;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        tmp.sortingOrder = ordenDibujo + 2;
        tmp.rectTransform.sizeDelta = new Vector2(20f, 3f);
        tmp.ForceMeshUpdate();
        Vector2 medida = tmp.GetRenderedValues(false);
        if (medida.x <= 0f || medida.y <= 0f) medida = new Vector2(texto.Length * tamanoTexto * 0.06f, tamanoTexto * 0.12f);

        Vector2 tam = medida + relleno * 2f;

        if (spriteCuerpo != null)
        {
            GameObject goCuerpo = new GameObject("Cuerpo");
            goCuerpo.transform.SetParent(raiz.transform, false);
            SpriteRenderer sr = goCuerpo.AddComponent<SpriteRenderer>();
            sr.sprite = spriteCuerpo;
            sr.drawMode = SpriteDrawMode.Sliced;
            sr.size = tam;
            sr.color = fondo;
            sr.sortingOrder = ordenDibujo;
        }

        if (spriteCola != null)
        {
            GameObject goCola = new GameObject("Cola");
            goCola.transform.SetParent(raiz.transform, false);
            goCola.transform.localPosition = new Vector3(-tam.x * 0.15f, -tam.y * 0.5f + 0.04f, 0f);
            SpriteRenderer sc = goCola.AddComponent<SpriteRenderer>();
            sc.sprite = spriteCola;
            sc.color = fondo;
            sc.sortingOrder = ordenDibujo + 1;
        }

        StartCoroutine(Vida(raiz, tmp));
        return raiz;
    }

    IEnumerator Vida(GameObject raiz, TextMeshPro tmp)
    {
        Transform t = raiz.transform;
        SpriteRenderer[] srs = raiz.GetComponentsInChildren<SpriteRenderer>();
        Color[] bases = new Color[srs.Length];
        for (int i = 0; i < srs.Length; i++) bases[i] = srs[i].color;
        Color baseTexto = tmp.color;

        for (float e = 0f; e < 0.18f; e += Time.deltaTime)
        {
            if (t == null) yield break;
            float k = e / 0.18f;
            t.localScale = Vector3.one * (k < 0.7f ? Mathf.Lerp(0.3f, 1.12f, k / 0.7f) : Mathf.Lerp(1.12f, 1f, (k - 0.7f) / 0.3f));
            yield return null;
        }
        if (t == null) yield break;
        t.localScale = Vector3.one;

        Vector3 inicio = t.position;
        for (float e = 0f; e < duracion; e += Time.deltaTime)
        {
            if (t == null) yield break;
            t.position = inicio + Vector3.up * Mathf.Sin(e * 6f) * 0.03f;
            yield return null;
        }

        for (float e = 0f; e < 0.3f; e += Time.deltaTime)
        {
            if (t == null) yield break;
            float a = 1f - e / 0.3f;
            for (int i = 0; i < srs.Length; i++) { Color c = bases[i]; c.a *= a; srs[i].color = c; }
            Color ct = baseTexto; ct.a *= a; tmp.color = ct;
            yield return null;
        }

        if (raiz != null) Destroy(raiz);
    }
}
