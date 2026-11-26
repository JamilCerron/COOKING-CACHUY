#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// Arma el HUD de la zona de clientes (cuota, ganancia y tiempo) con TextMeshPro.
/// IMPORTANTE: este archivo va dentro de la carpeta "Editor".
/// Menú: Tools → Cooking Cachuy → 5. Crear HUD del Comedor
public class CrearHUDComedor : EditorWindow
{
    private Canvas canvasDestino;

    private Sprite panelCuota, panelTiempo, moneda, billete;
    private TMP_FontAsset fuente;

    private int escala = 2;        // cuántos píxeles de pantalla mide cada píxel del sprite
    private float margen = 8f;
    private Color colorTexto = new Color32(90, 46, 26, 255);
    private bool ajustarPixelArt = true;

    private Vector2 scroll;
    private const string NombreHUD = "HUD_Comedor";

    // Posiciones dentro de los paneles (en píxeles del sprite, desde la esquina superior izquierda)
    private static readonly Rect CajaCuota    = new Rect(103,  9, 46, 12);
    private static readonly Rect CajaGanancia = new Rect(103, 36, 46, 12);
    private static readonly Rect IconoMoneda  = new Rect(  7, 31, 24, 22);
    private static readonly Rect CajaTiempo   = new Rect( 39, 11, 54, 13);

    [MenuItem("Tools/Cooking Cachuy/5. Crear HUD del Comedor")]
    public static void Abrir()
    {
        var v = GetWindow<CrearHUDComedor>("HUD del Comedor");
        v.minSize = new Vector2(340, 300);
        v.BuscarSpritesPorNombre();
    }

    private void OnSelectionChange()
    {
        if (Selection.activeGameObject == null) return;
        var c = Selection.activeGameObject.GetComponentInParent<Canvas>();
        if (c != null) { canvasDestino = c.rootCanvas; Repaint(); }
    }

    private void BuscarSpritesPorNombre()
    {
        panelCuota  = panelCuota  ?? BuscarSprite("HUD_PanelCuota");
        panelTiempo = panelTiempo ?? BuscarSprite("HUD_PanelTiempo");
        moneda      = moneda      ?? BuscarSprite("HUD_Moneda");
        billete     = billete     ?? BuscarSprite("HUD_Billete");
    }

    private static Sprite BuscarSprite(string nombre)
    {
        // Si el PNG se importó como textura normal, lo pasa a Sprite (2D and UI)
        foreach (var guid in AssetDatabase.FindAssets(nombre + " t:Texture2D"))
        {
            string ruta = AssetDatabase.GUIDToAssetPath(guid);
            if (System.IO.Path.GetFileNameWithoutExtension(ruta) != nombre) continue;
            var imp = AssetImporter.GetAtPath(ruta) as TextureImporter;
            if (imp != null && imp.textureType != TextureImporterType.Sprite)
            {
                imp.textureType = TextureImporterType.Sprite;
                imp.spriteImportMode = SpriteImportMode.Single;
                imp.SaveAndReimport();
            }
        }

        foreach (var guid in AssetDatabase.FindAssets(nombre + " t:Sprite"))
        {
            var s = AssetDatabase.LoadAssetAtPath<Sprite>(AssetDatabase.GUIDToAssetPath(guid));
            if (s != null && s.name == nombre) return s;
        }
        return null;
    }

    private void OnGUI()
    {
        scroll = EditorGUILayout.BeginScrollView(scroll);

        EditorGUILayout.LabelField("Canvas", EditorStyles.boldLabel);
        canvasDestino = (Canvas)EditorGUILayout.ObjectField("Canvas destino", canvasDestino, typeof(Canvas), true);
        if (canvasDestino == null)
            EditorGUILayout.HelpBox("Arrastra el Canvas del HUD o selecciónalo en la jerarquía.", MessageType.Warning);

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Sprites", EditorStyles.boldLabel);
        panelCuota  = (Sprite)EditorGUILayout.ObjectField("Panel cuota/ganancia", panelCuota, typeof(Sprite), false);
        panelTiempo = (Sprite)EditorGUILayout.ObjectField("Panel tiempo", panelTiempo, typeof(Sprite), false);
        moneda      = (Sprite)EditorGUILayout.ObjectField("Moneda", moneda, typeof(Sprite), false);
        billete     = (Sprite)EditorGUILayout.ObjectField("Billete (opcional)", billete, typeof(Sprite), false);
        if (GUILayout.Button("Buscar sprites HUD_ automáticamente")) BuscarSpritesPorNombre();

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Texto", EditorStyles.boldLabel);
        fuente = (TMP_FontAsset)EditorGUILayout.ObjectField("Fuente TMP (opcional)", fuente, typeof(TMP_FontAsset), false);
        colorTexto = EditorGUILayout.ColorField("Color de los números", colorTexto);

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Tamaño", EditorStyles.boldLabel);
        escala = EditorGUILayout.IntSlider("Escala del pixel art", escala, 1, 6);
        margen = EditorGUILayout.FloatField("Margen al borde", margen);
        ajustarPixelArt = EditorGUILayout.Toggle("Ajustar sprites a pixel art", ajustarPixelArt);

        EditorGUILayout.Space(10);
        GUI.enabled = canvasDestino != null && panelCuota != null && panelTiempo != null && moneda != null;
        if (GUILayout.Button("Crear HUD", GUILayout.Height(32))) Crear();
        GUI.enabled = true;

        if (panelCuota == null || panelTiempo == null || moneda == null)
            EditorGUILayout.HelpBox("Faltan sprites: arrastra los paneles y la moneda.", MessageType.Info);

        EditorGUILayout.EndScrollView();
    }

    private void Crear()
    {
        if (ajustarPixelArt)
            foreach (var s in new[] { panelCuota, panelTiempo, moneda, billete }) AjustarPixelArt(s);

        Canvas canvas = canvasDestino.rootCanvas;

        // Si ya existía, lo reemplaza
        var viejo = canvas.transform.Find(NombreHUD);
        if (viejo != null) Undo.DestroyObjectImmediate(viejo.gameObject);

        // Raíz: ocupa toda la pantalla
        var raiz = CrearUI(NombreHUD, canvas.transform);
        raiz.anchorMin = Vector2.zero; raiz.anchorMax = Vector2.one;
        raiz.offsetMin = raiz.offsetMax = Vector2.zero;
        raiz.gameObject.AddComponent<CanvasGroup>();

        // Panel cuota / ganancia (arriba izquierda)
        var pCuota = CrearImagen("Panel_Cuota", raiz, panelCuota);
        pCuota.anchorMin = pCuota.anchorMax = new Vector2(0f, 1f);
        pCuota.pivot = new Vector2(0f, 1f);
        pCuota.anchoredPosition = new Vector2(margen, -margen);

        var tCuota    = CrearTexto("Texto_Cuota", pCuota, CajaCuota, "S/100");
        var tGanancia = CrearTexto("Texto_Ganancia", pCuota, CajaGanancia, "S/0");
        var destino   = CrearUI("Destino_Moneda", pCuota);
        Colocar(destino, IconoMoneda);

        // Panel tiempo (arriba derecha)
        var pTiempo = CrearImagen("Panel_Tiempo", raiz, panelTiempo);
        pTiempo.anchorMin = pTiempo.anchorMax = new Vector2(1f, 1f);
        pTiempo.pivot = new Vector2(1f, 1f);
        pTiempo.anchoredPosition = new Vector2(-margen, -margen);

        var tTiempo = CrearTexto("Texto_Tiempo", pTiempo, CajaTiempo, "3:00");

        // Script del HUD (se busca por nombre para que este archivo compile aunque falte HUDComedor.cs)
        System.Type tipo = BuscarTipo("HUDComedor");
        if (tipo != null)
        {
            var comp = Undo.AddComponent(raiz.gameObject, tipo);
            var so = new SerializedObject(comp);
            Ref(so, "textoCuota", tCuota);
            Ref(so, "textoGanancia", tGanancia);
            Ref(so, "textoTiempo", tTiempo);
            Ref(so, "destinoMoneda", destino);
            Ref(so, "spriteMoneda", moneda);
            Ref(so, "spriteBillete", billete);
            var tam = so.FindProperty("tamanoMoneda");
            if (tam != null) tam.floatValue = IconoMoneda.height * escala * 1.25f;
            var col = so.FindProperty("colorTexto");
            if (col != null) col.colorValue = colorTexto;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
        else
        {
            Debug.LogWarning("El HUD se creó, pero falta HUDComedor.cs en el proyecto (fuera de la carpeta Editor). " +
                             "Agrégalo y ponlo en el objeto \"" + NombreHUD + "\".");
        }

        Undo.RegisterCreatedObjectUndo(raiz.gameObject, "Crear HUD del Comedor");
        Selection.activeGameObject = raiz.gameObject;
        EditorGUIUtility.PingObject(raiz.gameObject);
        Debug.Log("HUD del Comedor creado en el Canvas \"" + canvas.name + "\".");
    }

    // ---------- Ayudantes ----------

    private static RectTransform CrearUI(string nombre, Transform padre)
    {
        var go = new GameObject(nombre, typeof(RectTransform));
        go.layer = LayerMask.NameToLayer("UI");
        go.transform.SetParent(padre, false);
        return go.GetComponent<RectTransform>();
    }

    private RectTransform CrearImagen(string nombre, Transform padre, Sprite sprite)
    {
        var rt = CrearUI(nombre, padre);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.raycastTarget = false;
        rt.sizeDelta = new Vector2(sprite.rect.width, sprite.rect.height) * escala;
        return rt;
    }

    // Pone un hijo en una zona del panel (coordenadas del sprite desde arriba a la izquierda)
    private void Colocar(RectTransform rt, Rect zona)
    {
        rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(zona.center.x, -zona.center.y) * escala;
        rt.sizeDelta = zona.size * escala;
    }

    private TMP_Text CrearTexto(string nombre, Transform padre, Rect zona, string ejemplo)
    {
        var rt = CrearUI(nombre, padre);
        Colocar(rt, zona);
        var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        if (fuente != null) t.font = fuente;
        t.text = ejemplo;
        t.color = colorTexto;
        t.alignment = TextAlignmentOptions.Center;
        t.enableAutoSizing = true;
        t.fontSizeMin = 6;
        t.fontSizeMax = zona.height * escala;
        t.overflowMode = TextOverflowModes.Overflow;
#pragma warning disable 618
        t.enableWordWrapping = false;
#pragma warning restore 618
        t.raycastTarget = false;
        t.margin = Vector4.zero;
        return t;
    }

    private static System.Type BuscarTipo(string nombre)
    {
        foreach (var asm in System.AppDomain.CurrentDomain.GetAssemblies())
        {
            var t = asm.GetType(nombre);
            if (t != null && typeof(Component).IsAssignableFrom(t)) return t;
        }
        return null;
    }

    private static void Ref(SerializedObject so, string campo, Object valor)
    {
        var p = so.FindProperty(campo);
        if (p != null) p.objectReferenceValue = valor;
    }

    private static void AjustarPixelArt(Sprite sprite)
    {
        if (sprite == null) return;
        var importer = AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(sprite)) as TextureImporter;
        if (importer == null) return;

        bool cambio = false;
        if (importer.filterMode != FilterMode.Point) { importer.filterMode = FilterMode.Point; cambio = true; }
        if (importer.textureCompression != TextureImporterCompression.Uncompressed)
        { importer.textureCompression = TextureImporterCompression.Uncompressed; cambio = true; }
        if (importer.mipmapEnabled) { importer.mipmapEnabled = false; cambio = true; }
        if (cambio) importer.SaveAndReimport();
    }
}
#endif
