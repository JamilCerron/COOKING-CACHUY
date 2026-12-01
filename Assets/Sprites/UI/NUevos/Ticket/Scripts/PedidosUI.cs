using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// Muestra los pedidos como UI (Canvas) en vez de sprites del mundo.
///
/// - Los tickets del equipo (Ticket.cs, PortaComandas.cs) siguen existiendo y funcionando igual:
///   este script solo los ESCONDE y dibuja una copia en la UI, en el mismo lugar del riel.
/// - Tocar un ticket chico  -> pasa a ser el ticket activo (el grande).
/// - Tocar el ticket grande -> intenta entregar el pedido (GestorDePlatillos.IntentarAprobarEmplatado).
///   Si no corresponde, el ticket tiembla.
///
/// Ponlo en cualquier objeto de la escena (por ejemplo en Portacomandas).
/// Luego: clic derecho en el título del componente > "Cargar sprites automáticamente".
public class PedidosUI : MonoBehaviour
{
    [Header("Piezas del ticket GRANDE (el activo)")]
    public Sprite inicio;
    public Sprite final;
    public Sprite[] ingredientes;
    public Sprite[] acompanamientos;
    public Sprite[] mesas;
    public Vector2Int posicionMesa = new Vector2Int(156, 16);
    public Sprite cremasTitulo;
    public Sprite[] cremas;
    [Tooltip("Iconito de olla / sartén en cada ingrediente (para saber si se hierve o se fríe).")]
    public Sprite metodoOlla;
    public Sprite metodoSarten;
    public Vector2Int posicionMetodo = new Vector2Int(186, 4);

    [Header("Piezas del ticket MINI (los del riel)")]
    public Sprite inicioMini;
    public Sprite finalMini;
    public Sprite[] ingredientesMini;
    public Sprite[] acompanamientosMini;
    public Sprite[] mesasMini;
    public Vector2Int posicionMesaMini = new Vector2Int(52, 6);
    public Sprite cremasTituloMini;
    public Sprite[] cremasMini;
    public Sprite metodoOllaMini;
    public Sprite metodoSartenMini;
    public Vector2Int posicionMetodoMini = new Vector2Int(74, 0);

    [Header("Posición (en píxeles de pantalla, se suman al lugar del riel)")]
    [Tooltip("Mueve todos los tickets chicos. Y positivo = más arriba.")]
    public Vector2 ajusteMini = new Vector2(0, 8);
    [Tooltip("Mueve el ticket grande. Y positivo = más arriba.")]
    public Vector2 ajusteGrande = new Vector2(0, 0);

    [Header("Tamaño")]
    [Tooltip("Las piezas están dibujadas para una pantalla de esta altura. En pantallas más grandes se agranda x2, x3... (siempre entero, así no se ve borroso).")]
    public float altoReferencia = 1080f;

    [Header("Orden de dibujo")]
    [Tooltip("Si está activado, se dibuja justo debajo del HUD principal (pausa, menús), y encima del juego.")]
    public bool ordenAutomatico = true;
    public int ordenManual = 150;

    [Header("Entregar")]
    [Tooltip("Tocar el ticket grande intenta entregar el pedido.")]
    public bool tocarGrandeParaEntregar = true;

    // ---------------------------------------------------------------------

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

    static readonly Dictionary<string, string> NombreCrema = new Dictionary<string, string>
    {
        { "mayonesa", "ticket_crema_mayonesa" }, { "mayo", "ticket_crema_mayonesa" },
        { "mostaza", "ticket_crema_mostaza" },
        { "aji", "ticket_crema_aji" },
        { "ketchup", "ticket_crema_ketchup" }, { "kechup", "ticket_crema_ketchup" },
    };

    class Tarjeta
    {
        public RectTransform rt;
        public bool mini;
        public string texto;
        public int mesa;
        public Vector2 tamano;
        public Vector2 sacudida;
    }

    Canvas canvas;
    CanvasScaler scaler;
    RectTransform raiz;
    readonly Dictionary<Ticket, Tarjeta> tarjetas = new Dictionary<Ticket, Tarjeta>();
    readonly List<Ticket> lista = new List<Ticket>();
    readonly List<Renderer> tmpRend = new List<Renderer>();
    readonly List<Canvas> tmpCanvas = new List<Canvas>();
    readonly List<Collider2D> tmpCol = new List<Collider2D>();

    void Awake()
    {
        var go = new GameObject("Canvas_Pedidos", typeof(RectTransform));
        go.transform.SetParent(null, false);
        canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = Camera.main;
        canvas.planeDistance = 1f;
        canvas.pixelPerfect = true;
        scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
        scaler.referencePixelsPerUnit = 100;
        go.AddComponent<GraphicRaycaster>();
        raiz = (RectTransform)go.transform;
        AjustarOrden();
    }

    void OnDestroy()
    {
        if (filtroSuave) CambiarFiltro(false);   // deja las texturas como estaban (Point)
        if (canvas != null) Destroy(canvas.gameObject);
    }

    void AjustarOrden()
    {
        if (!ordenAutomatico) { canvas.sortingOrder = ordenManual; return; }
        // busca el HUD principal (el canvas de cámara con mayor orden) y se pone justo debajo
        Canvas hud = null;
        foreach (var c in FindObjectsByType<Canvas>(FindObjectsSortMode.None))
        {
            if (c == canvas || !c.isRootCanvas || c.renderMode != RenderMode.ScreenSpaceCamera) continue;
            if (hud == null || c.sortingOrder > hud.sortingOrder) hud = c;
        }
        if (hud != null) { canvas.sortingLayerID = hud.sortingLayerID; canvas.sortingOrder = hud.sortingOrder - 1; canvas.planeDistance = Mathf.Max(0.5f, hud.planeDistance - 0.1f); }
        else canvas.sortingOrder = ordenManual;
    }

    void LateUpdate()
    {
        var pc = PortaComandas.Instancia;
        var cam = Camera.main;
        if (pc == null || cam == null) return;
        if (canvas.worldCamera != cam) canvas.worldCamera = cam;

        // pantalla grande: x1, x2, x3 enteros (nítido, nunca más grande que el riel)
        // pantalla chica (celulares baratos, ventana Game pequeña): se achica igual que el juego
        float f = Screen.height / Mathf.Max(1f, altoReferencia);
        float k = f >= 1f ? Mathf.Floor(f) : f;
        scaler.scaleFactor = k;
        bool suave = k < 1f;
        if (suave != filtroSuave) { filtroSuave = suave; CambiarFiltro(suave); }

        // tickets que existen ahora (los del riel + el activo)
        lista.Clear();
        foreach (var t in pc.ObtenerTickets()) if (t != null && !lista.Contains(t)) lista.Add(t);
        var activo = pc.TicketActivo;
        if (activo != null && !lista.Contains(activo)) lista.Add(activo);

        // borrar tarjetas de tickets que ya no están
        var muertos = new List<Ticket>();
        foreach (var par in tarjetas) if (par.Key == null || !lista.Contains(par.Key)) muertos.Add(par.Key);
        foreach (var m in muertos) { if (tarjetas[m].rt != null) Destroy(tarjetas[m].rt.gameObject); tarjetas.Remove(m); }

        foreach (var t in lista)
        {
            EsconderEnMundo(t);
            bool mini = !pc.EsTicketActivo(t);
            string texto = TextoDe(t);
            if (!tarjetas.TryGetValue(t, out var tj) || tj.rt == null || tj.mini != mini || tj.texto != texto || tj.mesa != t.mesaAsignada)
            {
                if (tj != null && tj.rt != null) Destroy(tj.rt.gameObject);
                tj = Construir(t, mini, texto);
                tarjetas[t] = tj;
            }
            Posicionar(t, tj, cam, k);
        }
    }

    // ---------- esconder el ticket del mundo (sigue existiendo, solo no se ve ni se arrastra) ----------
    void EsconderEnMundo(Ticket t)
    {
        var tv = t.GetComponent("TicketVisual") as Behaviour;
        if (tv != null && tv.enabled) tv.enabled = false;
        t.GetComponentsInChildren(true, tmpRend);
        foreach (var r in tmpRend) if (r.enabled) r.enabled = false;
        t.GetComponentsInChildren(true, tmpCanvas);
        foreach (var c in tmpCanvas) if (c.enabled) c.enabled = false;
        t.GetComponentsInChildren(true, tmpCol);
        foreach (var c in tmpCol) if (c.enabled) c.enabled = false;
    }

    static string TextoDe(Ticket t)
    {
        var tmp = t.GetComponentInChildren<TextMeshProUGUI>(true);
        return tmp != null ? tmp.text : "";
    }

    // ---------- armar la tarjeta con las piezas ----------
    Tarjeta Construir(Ticket t, bool mini, string texto)
    {
        Sprite pInicio = mini ? inicioMini : inicio;
        Sprite pFinal = mini ? finalMini : final;
        Sprite[] pIng = mini ? ingredientesMini : ingredientes;
        Sprite[] pAcomp = mini ? acompanamientosMini : acompanamientos;
        Sprite[] pMesas = mini ? mesasMini : mesas;
        Vector2Int pPosMesa = mini ? posicionMesaMini : posicionMesa;
        Sprite pCremasTitulo = mini ? cremasTituloMini : cremasTitulo;
        Sprite[] pCremas = mini ? cremasMini : cremas;
        var listaCremas = new List<Sprite>();
        Sprite pOlla = mini ? metodoOllaMini : metodoOlla;
        Sprite pSarten = mini ? metodoSartenMini : metodoSarten;
        Vector2Int pPosMetodo = mini ? posicionMetodoMini : posicionMetodo;
        var metodos = new Dictionary<int, Sprite>();   // índice de pieza -> icono

        var piezas = new List<Sprite>();
        if (pInicio != null) piezas.Add(pInicio);
        Sprite acomp = null;
        foreach (var linea in texto.Split('\n'))
        {
            string clave = Normalizar(linea);
            if (clave.Length == 0) continue;
            if (NombreIngrediente.TryGetValue(clave, out var nIng))
            {
                var s = Buscar(pIng, nIng);
                if (s != null)
                {
                    piezas.Add(s);
                    if (linea.Contains("\U0001F373")) metodos[piezas.Count - 1] = pSarten;      // 🍳 freír
                    else if (linea.Contains("\U0001F372")) metodos[piezas.Count - 1] = pOlla;   // 🍲 hervir
                }
            }
            else if (NombreAcomp.TryGetValue(clave, out var nAc)) acomp = Buscar(pAcomp, nAc);
            else if (NombreCrema.TryGetValue(clave, out var nCr)) { var s = Buscar(pCremas, nCr); if (s != null) listaCremas.Add(s); }
            else Debug.LogWarning($"PedidosUI: no reconozco \"{linea.Trim()}\".", this);
        }
        if (acomp != null) piezas.Add(acomp);
        if (listaCremas.Count > 0)
        {
            if (pCremasTitulo != null) piezas.Add(pCremasTitulo);
            piezas.AddRange(listaCremas);
        }
        if (pFinal != null) piezas.Add(pFinal);

        float ancho = 0, alto = 0;
        foreach (var p in piezas) { ancho = Mathf.Max(ancho, p.rect.width); alto += p.rect.height; }

        var go = new GameObject(mini ? "Pedido_Mini" : "Pedido_Grande", typeof(RectTransform));
        var rt = (RectTransform)go.transform;
        rt.SetParent(raiz, false);
        rt.anchorMin = rt.anchorMax = Vector2.zero;
        rt.pivot = new Vector2(0f, 1f);
        rt.sizeDelta = new Vector2(ancho, alto);
        if (!mini) rt.SetAsLastSibling(); else rt.SetAsFirstSibling();

        // zona para tocar (invisible)
        var toque = go.AddComponent<Image>();
        toque.color = new Color(1, 1, 1, 0);
        var clic = go.AddComponent<PedidosUITarjeta>();
        clic.ui = this; clic.ticket = t;

        float y = 0;
        for (int i = 0; i < piezas.Count; i++)
        {
            var p = piezas[i];
            Poner(rt, p, 0, y);
            if (metodos.TryGetValue(i, out var ic) && ic != null) Poner(rt, ic, pPosMetodo.x, y + pPosMetodo.y);
            y += p.rect.height;
        }
        int mesa = t.mesaAsignada;
        if (pMesas != null && mesa >= 1 && mesa <= pMesas.Length && pMesas[mesa - 1] != null)
            Poner(rt, pMesas[mesa - 1], pPosMesa.x, pPosMesa.y);

        return new Tarjeta { rt = rt, mini = mini, texto = texto, mesa = mesa, tamano = new Vector2(ancho, alto) };
    }

    static void Poner(RectTransform padre, Sprite sp, float x, float y)
    {
        var go = new GameObject(sp.name, typeof(RectTransform));
        var rt = (RectTransform)go.transform;
        rt.SetParent(padre, false);
        rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0f, 1f);
        rt.anchoredPosition = new Vector2(x, -y);
        var img = go.AddComponent<Image>();
        img.sprite = sp;
        img.raycastTarget = false;
        rt.sizeDelta = new Vector2(sp.rect.width, sp.rect.height);
    }

    // ---------- ubicar la tarjeta donde está el ticket en el riel ----------
    void Posicionar(Ticket t, Tarjeta tj, Camera cam, float k)
    {
        // borde de arriba del ticket del mundo (aunque esté escondido)
        Vector3 arribaMundo = t.transform.position;
        var sr = t.GetComponent<SpriteRenderer>();
        if (sr != null && sr.sprite != null)
        {
            Bounds b = sr.sprite.bounds;
            arribaMundo = t.transform.TransformPoint(new Vector3(b.center.x, b.max.y, 0f));
        }
        Vector3 pantalla = cam.WorldToScreenPoint(arribaMundo);
        Vector2 aj = tj.mini ? ajusteMini : ajusteGrande;
        float x = Mathf.Round(pantalla.x / k - tj.tamano.x / 2f + aj.x + tj.sacudida.x);
        float y = Mathf.Round(pantalla.y / k + aj.y);
        tj.rt.anchoredPosition = new Vector2(x, y);
    }

    // al achicar (k < 1) se usa filtro suave para que no se rompan las letras
    bool filtroSuave;
    void CambiarFiltro(bool suave)
    {
        var modo = suave ? FilterMode.Bilinear : FilterMode.Point;
        void Aplicar(Sprite sp) { if (sp != null && sp.texture != null) sp.texture.filterMode = modo; }
        void AplicarLista(Sprite[] l) { if (l != null) foreach (var sp in l) Aplicar(sp); }
        Aplicar(inicio); Aplicar(final); AplicarLista(ingredientes); AplicarLista(acompanamientos); AplicarLista(mesas);
        Aplicar(metodoOlla); Aplicar(metodoSarten); Aplicar(metodoOllaMini); Aplicar(metodoSartenMini);
        Aplicar(cremasTitulo); AplicarLista(cremas); Aplicar(cremasTituloMini); AplicarLista(cremasMini);
        Aplicar(inicioMini); Aplicar(finalMini); AplicarLista(ingredientesMini); AplicarLista(acompanamientosMini); AplicarLista(mesasMini);
    }

    // ---------- toques ----------
    internal void Tocado(Ticket t)
    {
        var pc = PortaComandas.Instancia;
        if (pc == null || t == null) return;

        if (!pc.EsTicketActivo(t)) { HacerActivo(t); return; }
        if (!tocarGrandeParaEntregar) return;

        if (GestorDePlatillos.Instancia != null)
            GestorDePlatillos.Instancia.IntentarAprobarEmplatado(t);
        // si se aprobó, el ticket ya salió del portacomandas (queda sin padre)
        if (t != null && t.transform.parent == null)
        {
            var gc = FindFirstObjectByType<GestorCremas>();
            if (gc != null) gc.TicketEntregado(t);
        }
        StartCoroutine(RevisarEntrega(t));
    }

    // igual que PortaComandas.IntercambiarPorCasillaEspecial, pero con un toque
    void HacerActivo(Ticket t)
    {
        var pc = PortaComandas.Instancia;
        Transform slot = t.transform.parent;
        Ticket activo = pc.TicketActivo;
        Transform casilla = activo != null ? activo.transform.parent : null;
        if (casilla == null)
        {
            var go = GameObject.FindGameObjectWithTag("CasillaEspecial");
            if (go == null) return;
            casilla = go.transform;
        }
        if (activo != null)
        {
            activo.transform.SetParent(slot, false);
            activo.transform.localPosition = Vector3.zero;
        }
        t.transform.SetParent(casilla, false);
        t.transform.localPosition = Vector3.zero;

        if (TutorialManager.Instancia != null)
            TutorialManager.Instancia.VerificarContinuar(TutorialManager.AccionEsperada.CambiarEntreTikets);
    }

    // si después de intentar entregar el ticket sigue ahí, no correspondía: tiembla
    IEnumerator RevisarEntrega(Ticket t)
    {
        yield return null;
        if (t == null || !tarjetas.TryGetValue(t, out var tj)) yield break;
        float[] pasos = { 4, -4, 3, -3, 2, -2, 0 };
        foreach (var p in pasos)
        {
            tj.sacudida = new Vector2(p, 0);
            yield return new WaitForSeconds(0.04f);
            if (t == null) yield break;
        }
        tj.sacudida = Vector2.zero;
    }

    // ---------- utilidades ----------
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
        var g = Cargar("Assets/Sprites/UI/NUevos/Ticket/TicketsUI/Grande");
        inicio = g.Find(s => s.name == "ticket_inicio");
        final = g.Find(s => s.name == "ticket_final");
        ingredientes = g.FindAll(s => s.name.StartsWith("ticket_ing_")).ToArray();
        acompanamientos = g.FindAll(s => s.name.StartsWith("ticket_acomp_")).ToArray();
        mesas = Mesas(g);
        cremasTitulo = g.Find(s => s.name == "ticket_cremas_titulo");
        cremas = g.FindAll(s => s.name.StartsWith("ticket_crema_")).ToArray();
        metodoOlla = g.Find(s => s.name == "ticket_metodo_olla");
        metodoSarten = g.Find(s => s.name == "ticket_metodo_sarten");

        var m = Cargar("Assets/Sprites/UI/NUevos/Ticket/TicketsUI/Mini");
        inicioMini = m.Find(s => s.name == "ticket_inicio");
        finalMini = m.Find(s => s.name == "ticket_final");
        ingredientesMini = m.FindAll(s => s.name.StartsWith("ticket_ing_")).ToArray();
        acompanamientosMini = m.FindAll(s => s.name.StartsWith("ticket_acomp_")).ToArray();
        mesasMini = Mesas(m);
        cremasTituloMini = m.Find(s => s.name == "ticket_cremas_titulo");
        cremasMini = m.FindAll(s => s.name.StartsWith("ticket_crema_")).ToArray();
        metodoOllaMini = m.Find(s => s.name == "ticket_metodo_olla");
        metodoSartenMini = m.Find(s => s.name == "ticket_metodo_sarten");

        UnityEditor.EditorUtility.SetDirty(this);
        Debug.Log($"PedidosUI: GRANDE {ingredientes.Length} ingredientes, {acompanamientos.Length} acomp., {mesas.Length} mesas | " +
                  $"MINI {ingredientesMini.Length} ingredientes, {acompanamientosMini.Length} acomp., {mesasMini.Length} mesas | cremas {cremas.Length}/{cremasMini.Length} | olla/sartén {(metodoOlla && metodoSarten && metodoOllaMini && metodoSartenMini ? "ok" : "FALTA")}.", this);
    }

    static List<Sprite> Cargar(string carpeta)
    {
        var lista = new List<Sprite>();
        foreach (var guid in UnityEditor.AssetDatabase.FindAssets("t:Sprite", new[] { carpeta }))
        {
            string ruta = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
            foreach (var o in UnityEditor.AssetDatabase.LoadAllAssetsAtPath(ruta))
                if (o is Sprite sp) lista.Add(sp);
        }
        return lista;
    }

    static Sprite[] Mesas(List<Sprite> l)
    {
        var r = new List<Sprite>();
        for (int i = 1; i <= 6; i++) { var s = l.Find(x => x.name == "mesa_" + i); if (s != null) r.Add(s); }
        return r.ToArray();
    }
#endif
}

/// Recibe el toque de cada tarjeta y avisa a PedidosUI.
public class PedidosUITarjeta : MonoBehaviour, IPointerClickHandler
{
    internal PedidosUI ui;
    internal Ticket ticket;
    public void OnPointerClick(PointerEventData eventData) { if (ui != null) ui.Tocado(ticket); }
}
