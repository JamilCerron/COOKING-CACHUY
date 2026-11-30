#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// Tools > Cooking Cachuy > Poner sprites faltantes en ingredientes
/// A cada prefab de ingrediente le agrega "Sprites Por Estado" y le pone los sprites rojos "FALTA"
/// donde todavía no hay dibujo. No borra nada que ya tenga sprite.
public static class PonerSpritesFaltantes
{
    const string CarpetaFaltantes = "Assets/CookingCachuy_Extras/Faltantes";
    const string CarpetaIngredientes = "Assets/Prefabs/Ingredientes";

    static readonly Dictionary<Ingrediente.TipoIngrediente, string> Clave = new Dictionary<Ingrediente.TipoIngrediente, string>
    {
        { Ingrediente.TipoIngrediente.Carne, "carne" }, { Ingrediente.TipoIngrediente.Pollo, "pollo" },
        { Ingrediente.TipoIngrediente.Higado, "higado" }, { Ingrediente.TipoIngrediente.Papa, "papa" },
        { Ingrediente.TipoIngrediente.Camote, "camote" }, { Ingrediente.TipoIngrediente.Cebolla, "cebolla" },
        { Ingrediente.TipoIngrediente.Tomate, "tomate" }, { Ingrediente.TipoIngrediente.Arverja, "alverja" },
        { Ingrediente.TipoIngrediente.Arroz, "arroz" },
    };

    [MenuItem("Tools/Cooking Cachuy/Poner sprites faltantes en ingredientes")]
    static void Poner()
    {
        var faltantes = new List<Sprite>();
        foreach (var g in AssetDatabase.FindAssets("t:Sprite", new[] { CarpetaFaltantes }))
            foreach (var o in AssetDatabase.LoadAllAssetsAtPath(AssetDatabase.GUIDToAssetPath(g)))
                if (o is Sprite sp) faltantes.Add(sp);
        if (faltantes.Count == 0) { Debug.LogError("No encontré los sprites en " + CarpetaFaltantes); return; }

        Sprite F(string inicio) => faltantes.Find(s => s.name.StartsWith(inicio));

        int cambiados = 0;
        var log = new System.Text.StringBuilder();
        foreach (var g in AssetDatabase.FindAssets("t:Prefab", new[] { CarpetaIngredientes }))
        {
            string ruta = AssetDatabase.GUIDToAssetPath(g);
            var raiz = PrefabUtility.LoadPrefabContents(ruta);
            try
            {
                var ing = raiz.GetComponent<Ingrediente>();
                if (ing == null || !Clave.TryGetValue(ing.tipoIngrediente, out var k)) continue;
                if (raiz.name == "Ingrediente_Base") continue;

                var spe = raiz.GetComponent<SpritesPorEstado>();
                if (spe == null) spe = raiz.AddComponent<SpritesPorEstado>();

                // ¿Ingrediente ya tiene su sprite cortado?
                var so = new SerializedObject(ing);
                var propCortado = so.FindProperty("spriteCortado");
                bool tieneCortado = propCortado != null && propCortado.objectReferenceValue != null;

                var t = ing.tipoIngrediente;
                bool vaAOlla = t == Ingrediente.TipoIngrediente.Carne || t == Ingrediente.TipoIngrediente.Pollo ||
                               t == Ingrediente.TipoIngrediente.Papa || t == Ingrediente.TipoIngrediente.Camote ||
                               t == Ingrediente.TipoIngrediente.Arroz || t == Ingrediente.TipoIngrediente.Arverja;
                bool vaASarten = t == Ingrediente.TipoIngrediente.Carne || t == Ingrediente.TipoIngrediente.Pollo ||
                                 t == Ingrediente.TipoIngrediente.Higado || t == Ingrediente.TipoIngrediente.Papa ||
                                 t == Ingrediente.TipoIngrediente.Cebolla || t == Ingrediente.TipoIngrediente.Tomate;
                bool sinCortar = t == Ingrediente.TipoIngrediente.Arroz || t == Ingrediente.TipoIngrediente.Arverja;

                if (!sinCortar && !tieneCortado && spe.cortado == null) spe.cortado = F($"falta_{k}_cortad");
                if (vaAOlla && spe.cocido == null) spe.cocido = F($"falta_{k}_cocid");
                if (vaASarten && spe.frito == null) spe.frito = F($"falta_{k}_frit");
                if (spe.quemado == null) spe.quemado = F("falta_quemado");
                if (sinCortar && spe.alArrastrar == null) spe.alArrastrar = F($"falta_{k}_bowl");

                PrefabUtility.SaveAsPrefabAsset(raiz, ruta);
                cambiados++;
                log.AppendLine($"  {raiz.name}: cortado={N(spe.cortado)} cocido={N(spe.cocido)} frito={N(spe.frito)} arrastrar={N(spe.alArrastrar)}");
            }
            finally { PrefabUtility.UnloadPrefabContents(raiz); }
        }
        Debug.Log($"[Sprites faltantes] {cambiados} ingredientes listos:\n{log}");
    }

    static string N(Object o) => o != null ? o.name : "-";
}

/// Los sprites "FALTA" se importan como pixel art.
public class FaltantesImport : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        if (!assetPath.Replace('\\', '/').StartsWith("Assets/CookingCachuy_Extras/Faltantes/")) return;
        var ti = (TextureImporter)assetImporter;
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.spritePixelsPerUnit = 100;
        ti.filterMode = FilterMode.Point;
        ti.mipmapEnabled = false;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
    }
}
#endif
