using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class CambiarSpriteTachos
{
    private const string Carpeta = "Assets/Sprites/Comedor/";
    private static readonly string[] Cuadros = { "tacho_basura_0.png", "tacho_basura_1.png", "tacho_basura_2.png" };
    private static readonly Vector2 Pivote = new Vector2(0.5f, 0.40566f);
    private static readonly Vector2 TamanoCuerpo = new Vector2(2.56f, 1.72f);

    [MenuItem("Tools/Cooking Cachuy/Cambiar sprite de los tachos")]
    public static void Cambiar()
    {
        List<Sprite> sprites = new List<Sprite>();
        foreach (string nombre in Cuadros)
        {
            string ruta = Carpeta + nombre;
            TextureImporter imp = AssetImporter.GetAtPath(ruta) as TextureImporter;
            if (imp == null)
            {
                EditorUtility.DisplayDialog("Tachos", "No encontré " + ruta, "Ok");
                return;
            }

            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.spritePixelsPerUnit = 100;
            imp.filterMode = FilterMode.Point;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.mipmapEnabled = false;
            TextureImporterSettings ajustes = new TextureImporterSettings();
            imp.ReadTextureSettings(ajustes);
            ajustes.spriteAlignment = (int)SpriteAlignment.Custom;
            ajustes.spritePivot = Pivote;
            imp.SetTextureSettings(ajustes);
            imp.SaveAndReimport();

            Sprite s = AssetDatabase.LoadAssetAtPath<Sprite>(ruta);
            if (s == null)
            {
                EditorUtility.DisplayDialog("Tachos", "No pude cargar " + ruta, "Ok");
                return;
            }
            sprites.Add(s);
        }

        int n = 0;
        foreach (Tacho t in Object.FindObjectsByType<Tacho>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            SpriteRenderer sr = t.GetComponent<SpriteRenderer>();
            if (sr == null)
            {
                SpriteRenderer hijo = t.GetComponentInChildren<SpriteRenderer>(true);
                if (hijo == null) continue;
                sr = hijo;
            }

            Undo.RecordObject(sr, "Sprite tacho");
            sr.sprite = sprites[0];

            BoxCollider2D col = t.GetComponent<BoxCollider2D>();
            if (col != null)
            {
                Undo.RecordObject(col, "Collider tacho");
                col.size = TamanoCuerpo;
                col.offset = Vector2.zero;
            }

            TachoAnimado anim = sr.GetComponent<TachoAnimado>();
            if (anim == null) anim = Undo.AddComponent<TachoAnimado>(sr.gameObject);
            Undo.RecordObject(anim, "Animacion tacho");
            anim.cuadros = sprites.ToArray();

            n++;
            EditorSceneManager.MarkSceneDirty(t.gameObject.scene);
        }

        EditorUtility.DisplayDialog("Tachos", $"Listo: {n} tacho(s) con tapa animada. Guarda con Ctrl + S.", "Ok");
    }
}
