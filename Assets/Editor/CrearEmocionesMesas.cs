#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// Pone una burbuja de emoción (EmocionMesa) encima de cada mesa de la escena.
/// IMPORTANTE: este archivo va dentro de la carpeta "Editor".
/// Menú: Tools → Cooking Cachuy → 4. Crear Emociones en Mesas
public class CrearEmocionesMesas : EditorWindow
{
    private Texture2D hoja;
    private float alturaExtra = 0.1f;
    private float escala = 1f;
    private int ordenExtra = 20;
    private bool usarSeleccion;
    private Vector2 scroll;

    private const string NombreBurbuja = "Emocion";

    [MenuItem("Tools/Cooking Cachuy/4. Crear Emociones en Mesas")]
    public static void Abrir()
    {
        var v = GetWindow<CrearEmocionesMesas>("Emociones en Mesas");
        v.minSize = new Vector2(340, 260);
    }

    private void OnSelectionChange() { Repaint(); }

    private void OnGUI()
    {
        scroll = EditorGUILayout.BeginScrollView(scroll);

        EditorGUILayout.LabelField("Hoja de expresiones", EditorStyles.boldLabel);
        hoja = (Texture2D)EditorGUILayout.ObjectField("Hoja (12 cuadros)", hoja, typeof(Texture2D), false);
        EditorGUILayout.HelpBox("Orden de la hoja: 4 rojos, 4 verdes, 4 naranjas. " +
                                "Si no está cortada, se corta sola en 12.", MessageType.None);

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Mesas", EditorStyles.boldLabel);
        usarSeleccion = EditorGUILayout.Toggle("Usar mesas seleccionadas", usarSeleccion);
        var mesas = ObtenerMesas();
        EditorGUILayout.HelpBox(mesas.Count > 0
            ? "Se pondrá una burbuja en " + mesas.Count + " mesa(s)."
            : (usarSeleccion ? "Selecciona las mesas en la jerarquía."
                             : "No encontré objetos con el script Mesa. Activa \"Usar mesas seleccionadas\" y selecciónalas."),
            mesas.Count > 0 ? MessageType.Info : MessageType.Warning);

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Ajustes", EditorStyles.boldLabel);
        alturaExtra = EditorGUILayout.FloatField("Separación sobre la mesa", alturaExtra);
        escala = EditorGUILayout.FloatField("Tamaño", escala);
        ordenExtra = EditorGUILayout.IntField("Order in Layer (+ mesa)", ordenExtra);

        EditorGUILayout.Space(10);
        GUI.enabled = hoja != null && mesas.Count > 0;
        if (GUILayout.Button("Crear emociones", GUILayout.Height(32)))
            Crear(mesas);
        GUI.enabled = true;

        EditorGUILayout.Space();
        if (GUILayout.Button("Quitar emociones de las mesas"))
            Quitar(mesas);

        EditorGUILayout.EndScrollView();
    }

    private List<Transform> ObtenerMesas()
    {
        if (usarSeleccion)
            return Selection.transforms.ToList();

#if UNITY_2023_1_OR_NEWER
        var encontradas = Object.FindObjectsByType<Mesa>(FindObjectsInactive.Include, FindObjectsSortMode.None);
#else
        var encontradas = Object.FindObjectsOfType<Mesa>(true);
#endif
        return encontradas.Where(m => m.gameObject.scene.IsValid())
                          .Select(m => m.transform).ToList();
    }

    private void Crear(List<Transform> mesas)
    {
        Sprite[] cuadros = ObtenerCuadros();
        if (cuadros == null) return;

        Undo.SetCurrentGroupName("Crear emociones en mesas");
        int grupo = Undo.GetCurrentGroup();

        foreach (var mesa in mesas)
        {
            // Si ya tenía una burbuja, la reemplaza
            var vieja = mesa.Find(NombreBurbuja);
            if (vieja != null) Undo.DestroyObjectImmediate(vieja.gameObject);

            var go = new GameObject(NombreBurbuja);
            Undo.RegisterCreatedObjectUndo(go, "Crear emoción");
            go.transform.SetParent(mesa, false);

            // Posición: centro de la mesa, justo encima de su borde superior
            var rendMesa = mesa.GetComponentsInChildren<SpriteRenderer>()
                               .Where(r => r.gameObject != go).ToArray();
            Vector3 pos = mesa.position + Vector3.up * 1f;
            int orden = ordenExtra;
            if (rendMesa.Length > 0)
            {
                Bounds b = rendMesa[0].bounds;
                foreach (var r in rendMesa) b.Encapsulate(r.bounds);
                float altoBurbuja = cuadros[4].bounds.size.y * escala;
                pos = new Vector3(b.center.x, b.max.y + alturaExtra + altoBurbuja * 0.5f, mesa.position.z);
                orden = rendMesa.Max(r => r.sortingOrder) + ordenExtra;
            }
            go.transform.position = pos;
            go.transform.localScale = Vector3.one * escala;

            // Compensar si la mesa está escalada
            var lossy = mesa.lossyScale;
            if (lossy.x != 0 && lossy.y != 0)
                go.transform.localScale = new Vector3(escala / lossy.x, escala / lossy.y, 1f);

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = cuadros[4];
            sr.sortingOrder = orden;
            if (rendMesa.Length > 0) sr.sortingLayerID = rendMesa[0].sortingLayerID;

            var em = go.AddComponent<EmocionMesa>();
            em.numeroMesa = -1; // automático
            em.hojaCompleta = cuadros;
            em.enojado    = new[] { cuadros[0], cuadros[1], cuadros[2],  cuadros[3]  };
            em.feliz      = new[] { cuadros[4], cuadros[5], cuadros[6],  cuadros[7]  };
            em.impaciente = new[] { cuadros[8], cuadros[9], cuadros[10], cuadros[11] };
        }

        Undo.CollapseUndoOperations(grupo);
        Debug.Log("Emociones creadas en " + mesas.Count + " mesa(s).");
    }

    private void Quitar(List<Transform> mesas)
    {
        int n = 0;
        foreach (var mesa in mesas)
        {
            var b = mesa.Find(NombreBurbuja);
            if (b != null) { Undo.DestroyObjectImmediate(b.gameObject); n++; }
        }
        Debug.Log("Se quitaron " + n + " burbuja(s).");
    }

    // Corta la hoja en 12 si hace falta y devuelve los cuadros de izquierda a derecha
    private Sprite[] ObtenerCuadros()
    {
        string ruta = AssetDatabase.GetAssetPath(hoja);
        var importer = AssetImporter.GetAtPath(ruta) as TextureImporter;
        if (importer == null) return null;

        var sprites = CargarSprites(ruta);
        if (sprites.Length != 12)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;

            int ancho, alto;
            importer.GetSourceTextureWidthAndHeight(out ancho, out alto);
            float celda = ancho / 12f;

            var metas = new SpriteMetaData[12];
            for (int i = 0; i < 12; i++)
            {
                metas[i] = new SpriteMetaData
                {
                    name = hoja.name + "_" + i,
                    rect = new Rect(Mathf.Round(i * celda), 0, Mathf.Round(celda), alto),
                    alignment = (int)SpriteAlignment.Center,
                    pivot = new Vector2(0.5f, 0.5f)
                };
            }
#pragma warning disable 618
            importer.spritesheet = metas;
#pragma warning restore 618
            importer.SaveAndReimport();
            sprites = CargarSprites(ruta);
        }

        if (sprites.Length < 12)
        {
            EditorUtility.DisplayDialog("Emociones", "No pude sacar 12 cuadros de la hoja. " +
                "Córtala en el Sprite Editor (Grid By Cell Count, 12 x 1) e inténtalo de nuevo.", "Ok");
            return null;
        }
        return sprites;
    }

    private static Sprite[] CargarSprites(string ruta)
    {
        return AssetDatabase.LoadAllAssetsAtPath(ruta).OfType<Sprite>()
                            .OrderBy(s => s.rect.x).ToArray();
    }
}
#endif
