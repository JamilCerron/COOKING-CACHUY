using System.Collections.Generic;
using System.Globalization;
using System.Text;
using TMPro;
using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(Ticket))]
public class TicketVisual : MonoBehaviour
{
    [Header("Piezas (usa clic derecho > Cargar sprites automáticamente)")]
    public Sprite inicio;
    public Sprite final;
    public Sprite[] ingredientes;
    public Sprite[] acompanamientos;
    public Sprite[] mesas;

    [Header("Versión MINI para el riel (nítida a tamaño chico)")]
    public bool usarMiniEnRiel = true;
    public Sprite inicioMini;
    public Sprite finalMini;
    public Sprite[] ingredientesMini;
    public Sprite[] acompanamientosMini;
    public Sprite[] mesasMini;
    public Vector2Int posicionMesaMini = new Vector2Int(52, 6);
    public Vector2 desplazamientoMini = new Vector2(0f, 0.1f);
    public bool previsualizarMini = false;
    public bool corregirEstirado = true;
    public bool pixelPerfect = true;

    [Header("Ajustes")]
    public bool igualarTicketOriginal = true;
    public float escala = 1f;
    public Vector2 desplazamiento = Vector2.zero;
    public bool ocultarOriginal = true;
    public bool ajustarCollider = true;
    public Vector2Int posicionMesa = new Vector2Int(166, 16);

[Header("Vista previa en el editor (sin Play)")]
    [TextArea(3, 8)] public string pedidoDePrueba = "Carne\nPapa\nCebolla\nTomate\nArroz\nTequeños";
    [Range(1, 6)] public int mesaDePrueba = 3;

#if UNITY_EDITOR
    public string carpetaSprites = "Assets/Sprites/UI/NUevos/Ticket/Tickets";
    public string carpetaSpritesMini = "Assets/Sprites/UI/NUevos/Ticket/TicketsMini";
#endif

    static readonly Dictionary<string, string> NombreIngrediente = new Dictionary<string, string>
    {
        { "carne", "ticket_ing_carne" }, { "pollo", "ticket_ing_pollo" }, { "higado", "ticket_ing_higado" },
        { "papa", "ticket_ing_papas" }, { "papas", "ticket_ing_papas" }, { "camote", "ticket_ing_camote" },
        { "cebolla", "ticket_ing_cebollas" }, { "cebollas", "ticket_ing_cebollas" },
        { "tomate", "ticket_ing_tomates" }, { "tomates", "ticket_ing_tomates" },
        { "arvejita", "ticket_ing_alverjas" }, { "arvejitas", "ticket_ing_alverjas" }, { "arveja", "ticket_ing_alverjas" },
        { "arvejas", "ticket_ing_alverjas" }, { "alverja", "ticket_ing_alverjas" }, { "alverjas", "ticket_ing_alverjas" },
        { "arroz", "ticket_ing_arroz" },
    };
    static readonly Dictionary<string, string> NombreAcomp = new Dictionary<string, string>
    {
        { "ceviche", "ticket_acomp_ceviche" }, { "ensalada", "ticket_acomp_ensalada" },
        { "menestron", "ticket_acomp_menestron" }, { "tequenos", "ticket_acomp_tequenos" },
    };

    Ticket ticket;
    SpriteRenderer srPropio;
    TextMeshProUGUI texto;
    Transform dibujo;
    string ultimoTexto;
    int ultimaMesa = -1;
    bool ultimoMini;
    int ultimoAltoPantalla;
    float ultimaEscalaX;
    bool EsMini => usarMiniEnRiel && inicioMini != null &&
                   (Application.isPlaying
                       ? !(PortaComandas.Instancia != null && PortaComandas.Instancia.EsTicketActivo(ticket))
                       : previsualizarMini);
    readonly List<KeyValuePair<SpriteRenderer, int>> partes = new List<KeyValuePair<SpriteRenderer, int>>();

    void Awake()
    {
        ticket = GetComponent<Ticket>();
        srPropio = GetComponent<SpriteRenderer>();
        texto = GetComponentInChildren<TextMeshProUGUI>(true);
    }

    bool EnEditor => !Application.isPlaying;
    string TextoActual => EnEditor ? pedidoDePrueba : (texto != null ? texto.text : "");
    int MesaActual => EnEditor ? mesaDePrueba : ticket.mesaAsignada;

#if UNITY_EDITOR
    void OnValidate()
    {
        if (Application.isPlaying) return;
        UnityEditor.EditorApplication.delayCall += () => { if (this != null) Armar(); };
    }
#endif

    void OnEnable() { ultimoTexto = null; }

    void LateUpdate()
    {
        if (ticket == null) Awake();
        string actual = TextoActual;
        if (actual != ultimoTexto || MesaActual != ultimaMesa || EsMini != ultimoMini || Screen.height != ultimoAltoPantalla
            || !Mathf.Approximately(transform.lossyScale.x, ultimaEscalaX))
        {
            ultimoTexto = actual;
            ultimaMesa = MesaActual;
            Armar();
        }

        if (srPropio != null)
        {
            foreach (var p in partes)
            {
                if (p.Key == null) continue;
                p.Key.sortingLayerID = srPropio.sortingLayerID;
                p.Key.sortingOrder = srPropio.sortingOrder + p.Value;
            }
        }
    }

    [ContextMenu("Rearmar ahora")]
    public void Armar()
    {
#if UNITY_EDITOR
        if (UnityEditor.EditorUtility.IsPersistent(this)) return;
#endif
        if (ticket == null) Awake();

        bool mini = EsMini;
        ultimoMini = mini; ultimoAltoPantalla = Screen.height; ultimaEscalaX = transform.lossyScale.x;
        Sprite pInicio = mini ? inicioMini : inicio;
        Sprite pFinal = mini ? finalMini : final;
        Sprite[] pIng = mini ? ingredientesMini : ingredientes;
        Sprite[] pAcomp = mini ? acompanamientosMini : acompanamientos;
        Sprite[] pMesas = mini ? mesasMini : mesas;
        Vector2Int pPosMesa = mini ? posicionMesaMini : posicionMesa;

        var piezas = new List<Sprite>();
        if (pInicio != null) piezas.Add(pInicio);
        Sprite acomp = null;
        foreach (var linea in TextoActual.Split('\n'))
        {
            string clave = Normalizar(linea);
            if (clave.Length == 0) continue;
            if (NombreIngrediente.TryGetValue(clave, out var nIng)) Agregar(piezas, Buscar(pIng, nIng), linea);
            else if (NombreAcomp.TryGetValue(clave, out var nAc)) acomp = Buscar(pAcomp, nAc);
            else Debug.LogWarning($"TicketVisual: no reconozco \"{linea.Trim()}\". Agrégalo al diccionario.", this);
        }
        if (acomp != null) piezas.Add(acomp);
        if (pFinal != null) piezas.Add(pFinal);

        partes.Clear();
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            var hijo = transform.GetChild(i);
            if (hijo.name != "TicketDibujo") continue;
            if (Application.isPlaying) Destroy(hijo.gameObject); else DestroyImmediate(hijo.gameObject);
        }
        var go0 = new GameObject("TicketDibujo");
        go0.hideFlags = HideFlags.DontSave;
        dibujo = go0.transform;
        dibujo.SetParent(transform, false);
        if (piezas.Count == 0) return;

        float ppu = piezas[0].pixelsPerUnit;
        float ancho = piezas[0].rect.width;
        float alto = 0; foreach (var p in piezas) alto += p.rect.height;

        float y = 0;
        foreach (var p in piezas)
        {
            Poner(p, 0, y, ancho, alto, ppu, 1);
            y += p.rect.height;
        }
        int mesa = MesaActual;
        if (pMesas != null && mesa >= 1 && mesa <= pMesas.Length)
            Poner(pMesas[mesa - 1], pPosMesa.x, pPosMesa.y, ancho, alto, ppu, 2);

        float lx = Mathf.Abs(transform.lossyScale.x), ly = Mathf.Abs(transform.lossyScale.y);
        float corr = (corregirEstirado && ly > 0f) ? lx / ly : 1f;

        float s = escala;
        Vector2 centro = Vector2.zero;
        if (igualarTicketOriginal && srPropio != null && srPropio.sprite != null)
        {
            Bounds b = srPropio.sprite.bounds;
            s = b.size.x / (ancho / ppu) * escala;
            centro = new Vector2(b.center.x, b.max.y - (alto / ppu) * s * corr / 2f);
        }
        var cam = Camera.main;
        float padre = Mathf.Abs(transform.lossyScale.x);
        if (mini && pixelPerfect && cam != null && cam.orthographic && padre > 0f)
        {
            float mundoPorPixel = 2f * cam.orthographicSize / Screen.height;
            float k = Mathf.Max(1f, Mathf.Round((s * padre / ppu) / mundoPorPixel));
            float sNuevo = k * mundoPorPixel * ppu / padre;
            centro.y += (alto / ppu) * (s - sNuevo) * corr / 2f;
            s = sNuevo;
        }
        centro += mini ? desplazamientoMini : desplazamiento;
        dibujo.localScale = new Vector3(s, s * corr, 1f);
        dibujo.localPosition = new Vector3(centro.x, centro.y, 0f);

        if (ocultarOriginal)
        {
            if (texto != null) texto.enabled = false;
            if (srPropio != null) srPropio.enabled = false;
        }
        if (ajustarCollider)
        {
            var col = GetComponent<BoxCollider2D>();
            if (col != null) { col.size = new Vector2(ancho / ppu * s, alto / ppu * s * corr); col.offset = centro; }
        }
        LateUpdate();
    }

    void Agregar(List<Sprite> lista, Sprite sp, string linea)
    {
        if (sp != null) lista.Add(sp);
        else Debug.LogWarning($"TicketVisual: falta el sprite para \"{linea.Trim()}\". ¿Cargaste los sprites?", this);
    }

    void Poner(Sprite sp, float x, float y, float ancho, float alto, float ppu, int capa)
    {
        if (sp == null) return;
        var go = new GameObject(sp.name);
        go.hideFlags = HideFlags.DontSave;
        go.transform.SetParent(dibujo, false);
        float cx = x + sp.rect.width / 2f, cy = y + sp.rect.height / 2f;
        Vector2 piv = sp.pivot - sp.rect.size / 2f;
        go.transform.localPosition = new Vector3((cx - ancho / 2f + piv.x) / ppu, (alto / 2f - cy + piv.y) / ppu, -0.01f * capa);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sp;
        partes.Add(new KeyValuePair<SpriteRenderer, int>(sr, capa));
    }

    static Sprite Buscar(Sprite[] lista, string nombre)
    {
        if (lista == null) return null;
        foreach (var s in lista) if (s != null && s.name == nombre) return s;
        return null;
    }

    static string Normalizar(string s)
    {
        var d = s.ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        foreach (char c in d)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
            if (c >= 'a' && c <= 'z') sb.Append(c);
        }
        return sb.ToString();
    }

#if UNITY_EDITOR
    [ContextMenu("Cargar sprites automáticamente")]
    void CargarSprites()
    {
        var todos = new List<Sprite>();
        foreach (var guid in UnityEditor.AssetDatabase.FindAssets("t:Sprite", new[] { carpetaSprites }))
        {
            string ruta = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
            foreach (var o in UnityEditor.AssetDatabase.LoadAllAssetsAtPath(ruta))
                if (o is Sprite sp) todos.Add(sp);
        }
        inicio = todos.Find(s => s.name == "ticket_inicio");
        final = todos.Find(s => s.name == "ticket_final");
        ingredientes = todos.FindAll(s => s.name.StartsWith("ticket_ing_")).ToArray();
        acompanamientos = todos.FindAll(s => s.name.StartsWith("ticket_acomp_")).ToArray();
        var m = new List<Sprite>();
        for (int i = 1; i <= 6; i++) { var s = todos.Find(x => x.name == "mesa_" + i); if (s != null) m.Add(s); }
        mesas = m.ToArray();

        var mini = new List<Sprite>();
        foreach (var guid in UnityEditor.AssetDatabase.FindAssets("t:Sprite", new[] { carpetaSpritesMini }))
        {
            string ruta = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
            foreach (var o in UnityEditor.AssetDatabase.LoadAllAssetsAtPath(ruta))
                if (o is Sprite sp) mini.Add(sp);
        }
        inicioMini = mini.Find(s => s.name == "ticket_inicio");
        finalMini = mini.Find(s => s.name == "ticket_final");
        ingredientesMini = mini.FindAll(s => s.name.StartsWith("ticket_ing_")).ToArray();
        acompanamientosMini = mini.FindAll(s => s.name.StartsWith("ticket_acomp_")).ToArray();
        var mm = new List<Sprite>();
        for (int i = 1; i <= 6; i++) { var s = mini.Find(x => x.name == "mesa_" + i); if (s != null) mm.Add(s); }
        mesasMini = mm.ToArray();
        Debug.Log($"TicketVisual MINI: inicio {(inicioMini ? "ok" : "FALTA")}, final {(finalMini ? "ok" : "FALTA")}, " +
                  $"{ingredientesMini.Length} ingredientes, {acompanamientosMini.Length} acompañamientos, {mesasMini.Length} mesas.", this);
        UnityEditor.EditorUtility.SetDirty(this);
        Debug.Log($"TicketVisual: inicio {(inicio ? "ok" : "FALTA")}, final {(final ? "ok" : "FALTA")}, " +
                  $"{ingredientes.Length} ingredientes, {acompanamientos.Length} acompañamientos, {mesas.Length} mesas.", this);
    }
#endif
}
