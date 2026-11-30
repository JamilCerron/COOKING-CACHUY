#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// Hace que los tickets se vean suaves y legibles cuando Unity los achica en el riel.
/// Los PNG miden 660 px de ancho pero en pantalla se ven a ~80 px: con "Point" y sin
/// Mip Maps Unity se salta filas y columnas y se ven rotos. Con Mip Maps + Trilinear
/// Unity usa versiones ya achicadas del dibujo y se ve limpio.
///
/// No toca el dibujo de ninguna imagen, solo su configuración de importación.
/// Funciona solo con cualquier PNG nuevo que pongas en la carpeta Tickets, y además
/// tiene el menú  Tools > Cooking Cachuy > Arreglar tickets pixeleados  para los que ya están.
public class ArreglarTicketsPixeleados : AssetPostprocessor
{
    const string Carpeta = "Assets/Sprites/UI/NUevos/Ticket/Tickets";
    // Más negativo = más nítido (pero puede empezar a "titilar" o verse roto). Prueba entre -0.3 y -1.
    const float Nitidez = -0.7f;

    const string CarpetaMini = "Assets/Sprites/UI/NUevos/Ticket/TicketsMini";

    static bool EsMini(string ruta) =>
        ruta.Replace('\\', '/').StartsWith(CarpetaMini + "/") && ruta.ToLower().EndsWith(".png");

    static bool EsTicket(string ruta) =>
        ruta.Replace('\\', '/').StartsWith(Carpeta + "/") && ruta.ToLower().EndsWith(".png");

    void OnPreprocessTexture()
    {
        if (EsMini(assetPath)) { ConfigurarMini((TextureImporter)assetImporter); return; }
        if (!EsTicket(assetPath)) return;
        Configurar((TextureImporter)assetImporter);
    }

    static void Configurar(TextureImporter ti)
    {
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;   // así "MESA 1" no se corta en letras
        ti.spritePixelsPerUnit = 100;
        ti.alphaIsTransparency = true;
        ti.wrapMode = TextureWrapMode.Clamp;

        ti.mipmapEnabled = true;                          // versiones achicadas del dibujo
        ti.mipmapFilter = TextureImporterMipFilter.KaiserFilter; // conserva mejor las letras
        ti.borderMipmap = true;
        ti.filterMode = FilterMode.Bilinear;              // usa una sola versión: más nítido que Trilinear
        ti.mipMapBias = Nitidez;                          // negativo = toma una versión más grande y nítida
        ti.anisoLevel = 1;

        ti.textureCompression = TextureImporterCompression.Uncompressed; // sin manchas de color
        ti.maxTextureSize = 2048;
    }

    // la versión mini es pixel art a su tamaño real: Point, sin Mip Maps
    static void ConfigurarMini(TextureImporter ti)
    {
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.spritePixelsPerUnit = 100;
        ti.alphaIsTransparency = true;
        ti.wrapMode = TextureWrapMode.Clamp;
        ti.mipmapEnabled = false;
        ti.filterMode = FilterMode.Point;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
    }

    [MenuItem("Tools/Cooking Cachuy/Arreglar tickets pixeleados")]
    static void ArreglarTodos()
    {
        var guids = AssetDatabase.FindAssets("t:Texture2D", new[] { Carpeta });
        int n = 0;
        foreach (var g in guids)
        {
            string ruta = AssetDatabase.GUIDToAssetPath(g);
            if (!EsTicket(ruta)) continue;
            var ti = AssetImporter.GetAtPath(ruta) as TextureImporter;
            if (ti == null) continue;
            Configurar(ti);
            ti.SaveAndReimport();
            n++;
        }
        Debug.Log($"[Tickets] Listo: {n} imágenes configuradas con Mip Maps + Trilinear.");
    }
}
#endif
