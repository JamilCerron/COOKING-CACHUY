using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

/// Menú: Tools > Cooking Cachuy > 1. Configurar sprites   (una vez)
///       Tools > Cooking Cachuy > 2. Armar en la escena
public static class CachuyHUDBuilder
{
    const float K = 3f;               // 1 pixel de arte = 3 unidades de canvas (sprites x3)
    const int PPU = 100;

    [Serializable] class Info { public string name; public int x, y, w, h; }
    [Serializable] class Meta { public Info[] sprites; }

    static string Carpeta()
    {
        var guid = AssetDatabase.FindAssets("hud_atlas t:Texture2D").FirstOrDefault();
        if (guid == null) throw new Exception("No encuentro hud_atlas.png. ¿Copiaste la carpeta CookingCachuy_HUD dentro de Assets?");
        return Path.GetDirectoryName(AssetDatabase.GUIDToAssetPath(guid)).Replace('\\', '/');
    }

    // ------------------------------------------------------------------ 1
    [MenuItem("Tools/Cooking Cachuy/1. Configurar sprites")]
    public static void Configurar()
    {
        string dir = Carpeta();
        foreach (var path in Directory.GetFiles(dir, "*.png").Select(p => p.Replace('\\', '/')))
        {
            var ti = (TextureImporter)AssetImporter.GetAtPath(path);
            ti.textureType = TextureImporterType.Sprite;
            ti.filterMode = FilterMode.Point;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.mipmapEnabled = false;
            ti.alphaIsTransparency = true;
            ti.spritePixelsPerUnit = PPU;
            var st = new TextureImporterSettings(); ti.ReadTextureSettings(st);
            st.spriteMeshType = SpriteMeshType.FullRect; st.spriteGenerateFallbackPhysicsShape = false;
            ti.SetTextureSettings(st);

            bool esAtlas = Path.GetFileNameWithoutExtension(path) == "hud_atlas";
            ti.spriteImportMode = esAtlas ? SpriteImportMode.Multiple : SpriteImportMode.Single;
            ti.SaveAndReimport();
            if (esAtlas) Cortar(ti, dir);
        }
        AssetDatabase.Refresh();
        Debug.Log("Cooking Cachuy: sprites configurados (Point, sin compresión, atlas cortado).");
    }

    static void Cortar(TextureImporter ti, string dir)
    {
        var meta = JsonUtility.FromJson<Meta>(File.ReadAllText(dir + "/hud_atlas.json"));
        var f = new SpriteDataProviderFactories(); f.Init();
        var dp = f.GetSpriteEditorDataProviderFromObject(ti);
        dp.InitSpriteEditorDataProvider();
        var viejos = dp.GetSpriteRects().ToDictionary(r => r.name, r => r.spriteID);
        var rects = meta.sprites.Select(s => new SpriteRect
        {
            name = s.name,
            rect = new Rect(s.x, s.y, s.w, s.h),
            alignment = SpriteAlignment.Center,
            pivot = new Vector2(0.5f, 0.5f),
            spriteID = viejos.TryGetValue(s.name, out var id) ? id : GUID.Generate()
        }).ToArray();
        dp.SetSpriteRects(rects);
#if UNITY_2021_2_OR_NEWER
        var nf = dp.GetDataProvider<ISpriteNameFileIdDataProvider>();
        nf?.SetNameFileIdPairs(rects.Select(r => new SpriteNameFileIdPair(r.name, r.spriteID)).ToList());
#endif
        dp.Apply();
        ti.SaveAndReimport();
    }

    // ------------------------------------------------------------------ 2
    static Dictionary<string, Sprite> sp;
    static Sprite S(string n)
    {
        if (sp.TryGetValue(n, out var s)) return s;
        Debug.LogWarning("Falta sprite: " + n + " (¿corriste el paso 1?)"); return null;
    }

    [MenuItem("Tools/Cooking Cachuy/2. Armar en la escena")]
    public static void Armar()
    {
        string dir = Carpeta();
        sp = new Dictionary<string, Sprite>();
        foreach (var p in Directory.GetFiles(dir, "*.png"))
            foreach (var s in AssetDatabase.LoadAllAssetsAtPath(p.Replace('\\', '/')).OfType<Sprite>())
                sp[s.name] = s;

        // Canvas
        var root = new GameObject("HUD_TransicionDia", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Undo.RegisterCreatedObjectUndo(root, "Armar HUD Cachuy");
        var cv = root.GetComponent<Canvas>(); cv.renderMode = RenderMode.ScreenSpaceOverlay; cv.sortingOrder = 100; cv.pixelPerfect = true;
        var cs = root.GetComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(344 * K, 168 * K);
        cs.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight; cs.matchWidthOrHeight = 1f;
        cs.referencePixelsPerUnit = PPU;

        var contenido = Stretch("Contenido", root.transform);

        // ---------- Cortina ----------
        var cortina = Stretch("Cortina", contenido);
        var area = Stretch("AreaCortina", cortina, 9, 0, 9, 20);       // izq, abajo, der, arriba (px de arte)
        area.gameObject.AddComponent<RectMask2D>();
        var movil = Stretch("Movil", area);
        TopBand("Laminas", movil, S("cortina_laminas"), 0, 137);
        TopBand("Barra", movil, S("cortina_barra"), 137, 11);
        movil.Find("Laminas").GetComponent<Image>().raycastTarget = true;   // bloquea clics mientras está cerrada
        var candado = Img("Candado", movil, S("candado"), 0, 0, 13, 17);
        Anchor(candado, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1)); candado.anchoredPosition = new Vector2(0, -(137 - 6) * K);
        var ri = Img("RielIzq", cortina, S("cortina_riel_izq"), 0, 0, 9, 168);
        Anchor(ri, new Vector2(0, 0), new Vector2(0, 1), new Vector2(0, 0.5f)); ri.anchoredPosition = Vector2.zero; ri.sizeDelta = new Vector2(9 * K, 0);
        var rd = Img("RielDer", cortina, S("cortina_riel_der"), 0, 0, 9, 168);
        Anchor(rd, new Vector2(1, 0), new Vector2(1, 1), new Vector2(1, 0.5f)); rd.anchoredPosition = Vector2.zero; rd.sizeDelta = new Vector2(9 * K, 0);
        TopBand("Tambor", cortina, S("cortina_tambor"), 0, 23);

        // ---------- Cartel inicio ----------
        var ci = Cartel("CartelInicio", contenido, S("marco_inicio_del_dia"), 192, 134, 22);
        var dia = Img("Dia", ci, S("dia_1"), (192 - 76) / 2f, 28, 76, 24);
        var pc = Img("PanelCuota", ci, S("panel_cuota"), 17, 52, 158, 34);
        var txtCuotaIni = Texto("TxtCuota", pc, 102, 6, 48, 17);
        var btn = Img("BotonCocinar", ci, S("boton_cocinar_normal"), 37, 93, 118, 25);
        var b = btn.gameObject.AddComponent<Button>();
        b.transition = Selectable.Transition.SpriteSwap;
        b.targetGraphic = btn.GetComponent<Image>(); btn.GetComponent<Image>().raycastTarget = true;
        b.spriteState = new SpriteState { highlightedSprite = S("boton_cocinar_hover"), selectedSprite = S("boton_cocinar_hover"), pressedSprite = S("boton_cocinar_presionado"), disabledSprite = S("boton_cocinar_normal") };

        // ---------- Cartel fin ----------
        var cf = Cartel("CartelFin", contenido, S("marco_fin_del_dia"), 192, 161, 4);
        var e1 = Img("Estrella1", cf, S("estrella_oro"), 96 - 40 - 17, 47 - 16, 34, 32);
        var e2 = Img("Estrella2", cf, S("estrella_oro"), 96 - 17, 41 - 16, 34, 32);
        var e3 = Img("Estrella3", cf, S("estrella_gris"), 96 + 40 - 17, 47 - 16, 34, 32);
        foreach (var e in new[] { e1, e2, e3 }) { var c = e.anchoredPosition; e.pivot = new Vector2(0.5f, 0.5f); e.anchoredPosition = c + new Vector2(17 * K, -16 * K); }
        var pd = Img("PanelCuotaRecaudado", cf, S("panel_cuota_recaudado"), 17, 66, 158, 62);
        var txtCuotaFin = Texto("TxtCuota", pd, 102, 6, 48, 17);
        var txtRec = Texto("TxtRecaudado", pd, 102, 33, 48, 17);
        var slot = new GameObject("BotonContinuar_Slot (pon aquí tu botón)", typeof(RectTransform)).GetComponent<RectTransform>();
        slot.SetParent(cf, false); Place(slot, 37, 133, 118, 25);
        cf.gameObject.SetActive(false);

        // ---------- componente ----------
        var dt = root.AddComponent<DiaTransicion>();
        dt.contenido = contenido; dt.movil = movil; dt.candado = candado.gameObject;
        dt.cartelInicio = ci; dt.cartelFin = cf;
        dt.diaImagen = dia.GetComponent<Image>();
        dt.diaSprites = new[] { S("dia_1"), S("dia_2"), S("dia_3") };
        dt.txtCuotaInicio = txtCuotaIni; dt.txtCuotaFin = txtCuotaFin; dt.txtRecaudado = txtRec;
        dt.botonCocinar = b;
        dt.estrellas = new[] { e1, e2, e3 }.Select(e => e.GetComponent<Image>()).ToArray();
        dt.estrellaOro = S("estrella_oro"); dt.estrellaGris = S("estrella_gris");
        dt.recorridoCortina = 137 * K;

        // EventSystem (necesario para los botones)
#if UNITY_2023_1_OR_NEWER
        bool hayES = UnityEngine.Object.FindFirstObjectByType<EventSystem>() != null;
#else
        bool hayES = UnityEngine.Object.FindObjectOfType<EventSystem>() != null;
#endif
        if (!hayES)
        {
            var es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            Undo.RegisterCreatedObjectUndo(es, "EventSystem");
            Debug.Log("Cree un EventSystem. Si usas el Input System nuevo, cámbiale el módulo (botón 'Replace with InputSystemUIInputModule').");
        }

        Selection.activeGameObject = root;
        EditorSceneManager.MarkSceneDirty(root.scene);
        Debug.Log("Cooking Cachuy: HUD armado. Pon tu botón CONTINUAR en CartelFin/BotonContinuar_Slot y arrástralo al campo 'Boton Continuar'.");
    }

    // ---------------- helpers ----------------
    static void Anchor(RectTransform rt, Vector2 min, Vector2 max, Vector2 pivot) { rt.anchorMin = min; rt.anchorMax = max; rt.pivot = pivot; }

    static RectTransform Stretch(string n, Transform parent, float l = 0, float bo = 0, float r = 0, float t = 0)
    {
        var rt = new GameObject(n, typeof(RectTransform)).GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        Anchor(rt, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f));
        rt.offsetMin = new Vector2(l * K, bo * K); rt.offsetMax = new Vector2(-r * K, -t * K);
        return rt;
    }

    /// x,y = esquina superior izquierda en px de arte, relativo al padre (también arriba-izquierda)
    static void Place(RectTransform rt, float x, float y, float w, float h)
    {
        Anchor(rt, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1));
        rt.anchoredPosition = new Vector2(x * K, -y * K); rt.sizeDelta = new Vector2(w * K, h * K);
    }

    static RectTransform Img(string n, Transform parent, Sprite s, float x, float y, float w, float h)
    {
        var go = new GameObject(n, typeof(RectTransform), typeof(Image));
        var rt = go.GetComponent<RectTransform>(); rt.SetParent(parent, false);
        var im = go.GetComponent<Image>(); im.sprite = s; im.raycastTarget = false;
        Place(rt, x, y, w, h);
        return rt;
    }

    static void TopBand(string n, Transform parent, Sprite s, float top, float h)
    {
        var rt = Img(n, parent, s, 0, 0, 0, h);
        Anchor(rt, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1));
        rt.anchoredPosition = new Vector2(0, -top * K); rt.sizeDelta = new Vector2(0, h * K);
    }

    static RectTransform Cartel(string n, Transform parent, Sprite marco, float w, float h, float top)
    {
        var rt = new GameObject(n, typeof(RectTransform)).GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        Anchor(rt, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1));
        rt.anchoredPosition = new Vector2(0, -top * K); rt.sizeDelta = new Vector2(w * K, h * K);
        // sogas (detrás del marco), suben fuera de la pantalla
        foreach (var x in new[] { 40f, w - 43f })
        {
            var soga = Img("Soga", rt, S("soga"), x - 1.5f, -300, 3, 312);
            var im = soga.GetComponent<Image>(); im.type = Image.Type.Tiled;
            Img("Argolla", rt, S("soga_argolla"), x - 2.5f, 10, 5, 5);
        }
        var m = Img("Marco", rt, marco, 0, 0, w, h);
        // argollas encima del marco
        foreach (Transform c in rt) if (c.name == "Argolla") c.SetAsLastSibling();
        return rt;
    }

    static TMP_Text Texto(string n, Transform parent, float x, float y, float w, float h)
    {
        var go = new GameObject(n, typeof(RectTransform), typeof(TextMeshProUGUI));
        var rt = go.GetComponent<RectTransform>(); rt.SetParent(parent, false); Place(rt, x, y, w, h);
        var t = go.GetComponent<TextMeshProUGUI>();
        t.text = "000"; t.fontSize = 36; t.alignment = TextAlignmentOptions.MidlineRight;
        t.color = new Color32(240, 222, 189, 255); t.raycastTarget = false;
        t.margin = new Vector4(0, 0, 9, 0);
#if UNITY_2023_1_OR_NEWER
        t.textWrappingMode = TextWrappingModes.NoWrap;
#else
        t.enableWordWrapping = false;
#endif
        t.outlineWidth = 0.2f; t.outlineColor = new Color32(76, 27, 2, 255);
        return t;
    }
}
