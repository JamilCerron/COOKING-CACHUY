#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// Tools > Cooking Cachuy > Aplicar arte nuevo en Corte y Cocción
///  - Pared azul (igual a la de emplatado, sin cartel) en Corte y Cocción
///  - El estante de madera ahora es de metal: solo cambió el color en las imágenes
///    ("MesaZona Corte.png" y "Zona coccionMESA.png"), misma forma y posición.
///    Si antes usaste la versión que lo cambiaba por la barra grande, esto lo devuelve a su lugar.
///  - Los azulejos azules de Corte ya vienen naranjas en "MesaZona Corte.png"
/// Se puede deshacer con Ctrl + Z.
public static class AplicarArteCorteCoccion
{
    const string Pared = "Assets/Sprites/Zona_emplatado/Nuevos/pared_azul.png";
    const string Partes = "Assets/Sprites/Zona_emplatado/ze_partes.png";

    [MenuItem("Tools/Cooking Cachuy/Aplicar arte nuevo en Corte y Cocción")]
    static void Aplicar()
    {
        var trans = Object.FindFirstObjectByType<TransicionDeEstaciones>();
        if (trans == null) { Debug.LogError("No encontré TransicionDeEstaciones en la escena abierta."); return; }
        var so = new SerializedObject(trans);
        var corte = so.FindProperty("anclaECorte").objectReferenceValue as Transform;
        var coccion = so.FindProperty("anclaECoccion").objectReferenceValue as Transform;

        Sprite pared = null, metal = null;
        foreach (var o in AssetDatabase.LoadAllAssetsAtPath(Pared)) if (o is Sprite s) pared = s;
        foreach (var o in AssetDatabase.LoadAllAssetsAtPath(Partes)) if (o is Sprite s && s.name == "ze_partes_2") metal = s;
        if (pared == null || metal == null) { Debug.LogError("Falta pared_azul.png o ze_partes.png."); return; }

        Undo.SetCurrentGroupName("Arte nuevo Corte y Cocción");
        int grupo = Undo.GetCurrentGroup();

        if (corte != null)
        {
            PonerPared("Pared_Azul_Corte", pared, corte.position);
            RestaurarEstante("Assets/Sprites/Assets Corregidos/Assets Corregidos y coloreados/MesaZona Corte.png", "MesaZona Corte_0", corte.position, new Vector2(0.18f, 0.64f));
        }
        if (coccion != null)
        {
            PonerPared("Pared_Azul_Coccion", pared, coccion.position);
            RestaurarEstante("Assets/Sprites/Assets Corregidos/Assets Corregidos y coloreados/Zona coccionMESA.png", "Zona coccionMESA_0", coccion.position, new Vector2(0.20f, 1.31f));
        }

        Undo.CollapseUndoOperations(grupo);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(trans.gameObject.scene);
        Debug.Log("[Arte] Corte y Cocción actualizados. Revisa y guarda (Ctrl + S). Ctrl + Z para deshacer.");
    }

    static void PonerPared(string nombre, Sprite sp, Vector3 centro)
    {
        var go = GameObject.Find(nombre);
        if (go == null)
        {
            go = new GameObject(nombre);
            Undo.RegisterCreatedObjectUndo(go, nombre);
            go.AddComponent<SpriteRenderer>();
        }
        var sr = go.GetComponent<SpriteRenderer>();
        Undo.RecordObject(sr, nombre); Undo.RecordObject(go.transform, nombre);
        sr.sprite = sp;
        sr.sortingOrder = -4;                       // encima de la pared a cuadros (BackGround = -5), debajo de todo lo demás
        go.transform.position = new Vector3(centro.x, centro.y, 0f);
        go.transform.localScale = Vector3.one;
    }

    // si el estante quedó con la barra grande (versión anterior), vuelve a su sprite y lugar originales
    static void RestaurarEstante(string hoja, string spriteOriginal, Vector3 centro, Vector2 posOriginal)
    {
        SpriteRenderer sr = null;
        foreach (var r in Object.FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (r.sprite != null && r.sprite.name == "ze_partes_2" && r.name == "Estante" && Mathf.Abs(r.transform.position.y - centro.y) < 6f) { sr = r; break; }
        if (sr == null) return;   // nunca se cambió: no hay nada que hacer

        Sprite orig = null;
        foreach (var o in AssetDatabase.LoadAllAssetsAtPath(hoja)) if (o is Sprite s && s.name == spriteOriginal) orig = s;
        if (orig == null) { Debug.LogWarning("[Arte] No encontré " + spriteOriginal); return; }

        Undo.RecordObject(sr, "estante"); Undo.RecordObject(sr.transform, "estante");
        sr.sprite = orig;
        sr.transform.position = new Vector3(centro.x + posOriginal.x, centro.y + posOriginal.y, sr.transform.position.z);
    }
}

/// La pared nueva se importa sin suavizado ni compresión (si no, el degradado se ve en bandas).
public class ParedNuevaImport : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        if (!assetPath.Replace('\\', '/').StartsWith("Assets/Sprites/Zona_emplatado/Nuevos/")) return;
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
