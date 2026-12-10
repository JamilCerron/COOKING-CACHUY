using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class CambiarEnvasesYBowls
{
    private const string RutaNueva = "Assets/Sprites/Zona_corte/envases_bowls.png";
    private const string RutaVieja = "Assets/Sprites/Assets Corregidos/Assets Corregidos y coloreados/Zona Corte.png";

    private struct Corte
    {
        public string nombre;
        public Rect rect;
        public Vector2 pivote;
        public string viejo;

        public Corte(string nombre, int x, int y, int w, int h, float px, float py, string viejo)
        {
            this.nombre = nombre;
            rect = new Rect(x, y, w, h);
            pivote = new Vector2(px, py);
            this.viejo = viejo;
        }
    }

    private static readonly Corte[] Cortes =
    {
        new Corte("envase_carne", 16, 28, 248, 160, 0.5000f, 0.5000f, "Zona Corte_3"),
        new Corte("envase_pollo", 280, 28, 248, 160, 0.5000f, 0.5000f, "Zona Corte_4"),
        new Corte("envase_higado", 544, 28, 248, 160, 0.5000f, 0.5000f, "Zona Corte_5"),
        new Corte("bowl_cebolla", 808, 16, 232, 172, 0.5000f, 0.5000f, "Zona Corte_7"),
        new Corte("bowl_camote", 1056, 16, 232, 172, 0.5000f, 0.5000f, "Zona Corte_8"),
        new Corte("bowl_papa", 1304, 16, 232, 172, 0.5000f, 0.5000f, "Zona Corte_12"),
        new Corte("bowl_tomate", 1552, 16, 232, 172, 0.5000f, 0.5000f, "Zona Corte_13"),
        new Corte("carne_cruda", 1800, 60, 204, 128, 0.5000f, 0.5000f, "Zona Corte_0"),
        new Corte("pollo_crudo", 2020, 28, 240, 160, 0.5000f, 0.5000f, "Zona Corte_1"),
        new Corte("higado_crudo", 2276, 76, 192, 112, 0.5000f, 0.5000f, "Zona Corte_2"),
    };

    private const string CarpetaCrudos = "Assets/Prefabs/Ingredientes/Estación de Corte/";

    [MenuItem("Tools/Cooking Cachuy/Cambiar envases y bowls")]
    public static void Cambiar()
    {
        TextureImporter imp = AssetImporter.GetAtPath(RutaNueva) as TextureImporter;
        if (imp == null)
        {
            EditorUtility.DisplayDialog("Envases y bowls", "No encontré " + RutaNueva, "Ok");
            return;
        }

        imp.textureType = TextureImporterType.Sprite;
        imp.spriteImportMode = SpriteImportMode.Multiple;
        imp.spritePixelsPerUnit = 100;
        imp.filterMode = FilterMode.Point;
        imp.textureCompression = TextureImporterCompression.Uncompressed;
        imp.mipmapEnabled = false;
        imp.alphaIsTransparency = true;
        TextureImporterSettings ajustes = new TextureImporterSettings();
        imp.ReadTextureSettings(ajustes);
        ajustes.spriteMeshType = SpriteMeshType.FullRect;
        imp.SetTextureSettings(ajustes);
        imp.SaveAndReimport();

        SpriteDataProviderFactories fabrica = new SpriteDataProviderFactories();
        fabrica.Init();
        ISpriteEditorDataProvider datos = fabrica.GetSpriteEditorDataProviderFromObject(imp);
        datos.InitSpriteEditorDataProvider();

        Dictionary<string, GUID> ids = new Dictionary<string, GUID>();
        foreach (SpriteRect r in datos.GetSpriteRects()) ids[r.name] = r.spriteID;

        List<SpriteRect> rects = new List<SpriteRect>();
        foreach (Corte c in Cortes)
        {
            rects.Add(new SpriteRect
            {
                name = c.nombre,
                rect = c.rect,
                alignment = SpriteAlignment.Custom,
                pivot = c.pivote,
                spriteID = ids.TryGetValue(c.nombre, out GUID id) ? id : GUID.Generate()
            });
        }
        datos.SetSpriteRects(rects.ToArray());

        ISpriteNameFileIdDataProvider nombres = datos.GetDataProvider<ISpriteNameFileIdDataProvider>();
        if (nombres != null)
            nombres.SetNameFileIdPairs(rects.Select(r => new SpriteNameFileIdPair(r.name, r.spriteID)));

        datos.Apply();
        imp.SaveAndReimport();

        Dictionary<string, Sprite> nuevos = AssetDatabase.LoadAllAssetsAtPath(RutaNueva).OfType<Sprite>().ToDictionary(s => s.name);
        Dictionary<string, Sprite> viejos = AssetDatabase.LoadAllAssetsAtPath(RutaVieja).OfType<Sprite>().ToDictionary(s => s.name);

        Dictionary<Sprite, Sprite> cambio = new Dictionary<Sprite, Sprite>();
        foreach (Corte c in Cortes)
            if (c.viejo != null && viejos.TryGetValue(c.viejo, out Sprite v) && nuevos.TryGetValue(c.nombre, out Sprite n))
                cambio[v] = n;

        CambiarCrudo("IBV_Carne.prefab", nuevos, "carne_cruda", cambio);
        CambiarCrudo("IBV_Pollo.prefab", nuevos, "pollo_crudo", cambio);
        CambiarCrudo("IBV_Higado.prefab", nuevos, "higado_crudo", cambio);

        if (cambio.Count == 0)
        {
            EditorUtility.DisplayDialog("Envases y bowls", "No encontré los sprites para cambiar.", "Ok");
            return;
        }

        int total = 0;
        foreach (SpriteRenderer sr in Object.FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (sr.sprite == null || !cambio.TryGetValue(sr.sprite, out Sprite nuevo)) continue;
            Undo.RecordObject(sr, "Cambiar sprite");
            sr.sprite = nuevo;
            EditorSceneManager.MarkSceneDirty(sr.gameObject.scene);
            total++;
        }
        foreach (Image img in Object.FindObjectsByType<Image>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (img.sprite == null || !cambio.TryGetValue(img.sprite, out Sprite nuevo)) continue;
            Undo.RecordObject(img, "Cambiar sprite");
            img.sprite = nuevo;
            EditorSceneManager.MarkSceneDirty(img.gameObject.scene);
            total++;
        }

        EditorUtility.DisplayDialog("Envases y bowls", $"Listo: {total} objeto(s) cambiados en la escena abierta. Guarda con Ctrl + S.", "Ok");
    }

    private static void CambiarCrudo(string archivo, Dictionary<string, Sprite> nuevos, string nombre, Dictionary<Sprite, Sprite> cambio)
    {
        if (!nuevos.TryGetValue(nombre, out Sprite nuevo)) return;
        string ruta = CarpetaCrudos + archivo;
        GameObject raiz = PrefabUtility.LoadPrefabContents(ruta);
        if (raiz == null) return;

        SpriteRenderer sr = raiz.GetComponent<SpriteRenderer>();
        if (sr == null) sr = raiz.GetComponentInChildren<SpriteRenderer>(true);
        if (sr != null && sr.sprite != nuevo)
        {
            if (sr.sprite != null) cambio[sr.sprite] = nuevo;
            sr.sprite = nuevo;
            SpritesPorEstado estados = sr.GetComponent<SpritesPorEstado>();
            if (estados != null)
            {
                SerializedObject so = new SerializedObject(estados);
                SerializedProperty baseProp = so.FindProperty("spriteBase");
                if (baseProp != null)
                {
                    baseProp.objectReferenceValue = nuevo;
                    so.ApplyModifiedPropertiesWithoutUndo();
                }
            }
            PrefabUtility.SaveAsPrefabAsset(raiz, ruta);
        }
        PrefabUtility.UnloadPrefabContents(raiz);
    }
}
