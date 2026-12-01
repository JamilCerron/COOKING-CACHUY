#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// Importa como pixel art (sin suavizado ni compresión) las imágenes nuevas del proyecto:
/// paredes/piezas/cremas de emplatado, sprites "FALTA" e ingredientes nuevos.
public class ImportPixelArtNuevos : AssetPostprocessor
{
    static readonly string[] Carpetas =
    {
        "Assets/Sprites/Zona_emplatado/Nuevos/",
        "Assets/CookingCachuy_Extras/Faltantes/",
        "Assets/CookingCachuy_Extras/Resources/CookingCachuy/",
    };

    void OnPreprocessTexture()
    {
        string ruta = assetPath.Replace('\\', '/');
        bool nuestra = false;
        foreach (var c in Carpetas) if (ruta.StartsWith(c)) nuestra = true;
        if (!nuestra) return;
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
