using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class AsignarCarnesCortadas
{
    private const string Hoja = "Assets/Sprites/Ingredientes_Nuevos/carnes_cortadas.png";

    [MenuItem("Tools/Cooking Cachuy/Asignar carnes cortadas")]
    public static void Asignar()
    {
        TextureImporter imp = AssetImporter.GetAtPath(Hoja) as TextureImporter;
        if (imp != null)
        {
            imp.filterMode = FilterMode.Point;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.mipmapEnabled = false;
            imp.SaveAndReimport();
        }

        Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath(Hoja).OfType<Sprite>().ToArray();
        Sprite carne = sprites.FirstOrDefault(s => s.name == "Carne_Cortado");
        Sprite pollo = sprites.FirstOrDefault(s => s.name == "Pollo_Cortado");
        Sprite higado = sprites.FirstOrDefault(s => s.name == "Higado_Cortado");
        if (carne == null || pollo == null || higado == null)
        {
            EditorUtility.DisplayDialog("Carnes", "No encontré los sprites en " + Hoja, "Ok");
            return;
        }

        int n = 0;
        foreach (string guid in AssetDatabase.FindAssets("t:Prefab"))
        {
            string ruta = AssetDatabase.GUIDToAssetPath(guid);
            if (!ruta.StartsWith("Assets/Prefabs")) continue;
            GameObject raiz = PrefabUtility.LoadPrefabContents(ruta);
            bool cambio = false;
            foreach (SpritesPorEstado sp in raiz.GetComponentsInChildren<SpritesPorEstado>(true))
            {
                Sprite nuevo = Elegir(sp.GetComponent<Ingrediente>(), carne, pollo, higado);
                if (nuevo == null || sp.cortado == nuevo) continue;
                sp.cortado = nuevo;
                cambio = true;
            }
            if (cambio)
            {
                PrefabUtility.SaveAsPrefabAsset(raiz, ruta);
                n++;
            }
            PrefabUtility.UnloadPrefabContents(raiz);
        }

        int enEscena = 0;
        foreach (SpritesPorEstado sp in Object.FindObjectsByType<SpritesPorEstado>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            Sprite nuevo = Elegir(sp.GetComponent<Ingrediente>(), carne, pollo, higado);
            if (nuevo == null || sp.cortado == nuevo) continue;
            Undo.RecordObject(sp, "Carne cortada");
            sp.cortado = nuevo;
            EditorSceneManager.MarkSceneDirty(sp.gameObject.scene);
            enEscena++;
        }

        EditorUtility.DisplayDialog("Carnes", $"Listo: {n} prefab(s) y {enEscena} objeto(s) de la escena con las carnes nuevas. Guarda con Ctrl + S.", "Ok");
    }

    private static Sprite Elegir(Ingrediente ing, Sprite carne, Sprite pollo, Sprite higado)
    {
        if (ing == null) return null;
        switch (ing.tipoIngrediente)
        {
            case Ingrediente.TipoIngrediente.Carne: return carne;
            case Ingrediente.TipoIngrediente.Pollo: return pollo;
            case Ingrediente.TipoIngrediente.Higado: return higado;
        }
        return null;
    }
}
