#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public class PedidosUIImport : AssetPostprocessor
{
    const string Carpeta = "Assets/Sprites/UI/NUevos/Ticket/TicketsUI/";

    void OnPreprocessTexture()
    {
        if (!assetPath.Replace('\\', '/').StartsWith(Carpeta)) return;
        var ti = (TextureImporter)assetImporter;
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.spritePixelsPerUnit = 100;
        ti.alphaIsTransparency = true;
        ti.mipmapEnabled = false;
        ti.filterMode = FilterMode.Point;
        ti.wrapMode = TextureWrapMode.Clamp;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
    }
}
#endif
