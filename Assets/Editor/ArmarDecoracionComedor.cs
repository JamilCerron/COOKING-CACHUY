using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ArmarDecoracionComedor
{
    private const string RutaDeco = "Assets/Sprites/Comedor/decoracion_comedor.png";
    private const string RutaPuerta = "Assets/Sprites/Comedor/puerta_reja-Sheet.png";

    private static readonly Vector3 PosSegundos = new Vector3(-3.3f, 1.0f, 0f);
    private static readonly Vector3 PosVentanilla = new Vector3(0.1f, 0.56f, 0f);
    private static readonly Vector3 PosEntradas = new Vector3(3.3f, 1.1f, 0f);
    private static readonly Vector3 PosPuerta = new Vector3(-9.6f, 4.12f, 0f);
    private static readonly Vector3 PosEntradaClientes = new Vector3(-9.9f, -1.0f, 0f);

    [MenuItem("Tools/Cooking Cachuy/Armar decoración y puerta del comedor")]
    public static void Armar()
    {
        Sprite[] deco = AssetDatabase.LoadAllAssetsAtPath(RutaDeco).OfType<Sprite>().ToArray();
        Sprite[] puerta = AssetDatabase.LoadAllAssetsAtPath(RutaPuerta).OfType<Sprite>().OrderBy(s => s.name).ToArray();

        if (deco.Length < 3 || puerta.Length < 4)
        {
            EditorUtility.DisplayDialog("Comedor", "No encontré los sprites en Assets/Sprites/Comedor. Revisa que el zip se haya descomprimido bien.", "Ok");
            return;
        }

        GameObject comedor = GameObject.Find("Comedor");
        if (comedor == null)
        {
            EditorUtility.DisplayDialog("Comedor", "No encontré el objeto 'Comedor' en la escena.", "Ok");
            return;
        }

        Crear(comedor.transform, "Cartel_Segundos", Buscar(deco, "Cartel_Segundos"), PosSegundos);
        Crear(comedor.transform, "Ventanilla_Pase", Buscar(deco, "Ventanilla_Pase"), PosVentanilla);
        Crear(comedor.transform, "Cartel_Entradas", Buscar(deco, "Cartel_Entradas"), PosEntradas);

        GameObject goPuerta = Crear(comedor.transform, "PuertaReja", puerta[0], PosPuerta);
        PuertaReja pr = goPuerta.GetComponent<PuertaReja>();
        if (pr == null) pr = Undo.AddComponent<PuertaReja>(goPuerta);
        SerializedObject sp = new SerializedObject(pr);
        SerializedProperty cuadros = sp.FindProperty("cuadros");
        cuadros.arraySize = puerta.Length;
        for (int i = 0; i < puerta.Length; i++)
            cuadros.GetArrayElementAtIndex(i).objectReferenceValue = puerta[i];
        sp.FindProperty("umbral").vector2Value = new Vector2(-9.3f, -0.9f);
        sp.ApplyModifiedProperties();

        int movidos = MoverSpawns();

        EditorSceneManager.MarkSceneDirty(comedor.scene);
        EditorUtility.DisplayDialog("Comedor",
            "Listo: carteles, ventanilla y puerta de reja colocados." +
            (movidos > 0 ? $"\nMoví {movidos} punto(s) de aparición de clientes a la puerta." : "\nNo encontré los puntos de aparición de clientes.") +
            "\n\nGuarda la escena con Ctrl + S.", "Ok");
    }

    [MenuItem("Tools/Cooking Cachuy/Colocar ventanilla de emplatado")]
    public static void ColocarVentanillaEmplatado()
    {
        Sprite sprite = AssetDatabase.LoadAllAssetsAtPath(RutaDeco).OfType<Sprite>().FirstOrDefault(s => s.name == "Ventanilla_Emplatado");
        TransicionDeEstaciones transicion = Object.FindFirstObjectByType<TransicionDeEstaciones>();
        if (sprite == null || transicion == null || transicion.AnclaEnsamblado == null)
        {
            EditorUtility.DisplayDialog("Emplatado", "No encontré el sprite Ventanilla_Emplatado o la estación de Emplatado.", "Ok");
            return;
        }

        Transform ancla = transicion.AnclaEnsamblado;
        GameObject go = GameObject.Find("Ventanilla_Emplatado");
        if (go == null)
        {
            go = new GameObject("Ventanilla_Emplatado");
            Undo.RegisterCreatedObjectUndo(go, "Crear Ventanilla_Emplatado");
            go.transform.SetParent(ancla.parent != null ? ancla.parent : ancla, true);
            go.transform.position = new Vector3(ancla.position.x - 6f, ancla.position.y + 3.1f, 0f);
        }

        SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
        if (sr == null) sr = Undo.AddComponent<SpriteRenderer>(go);
        Undo.RecordObject(sr, "Sprite Ventanilla_Emplatado");
        sr.sprite = sprite;
        sr.sortingOrder = 40;

        BoxCollider2D col = go.GetComponent<BoxCollider2D>();
        if (col == null) col = Undo.AddComponent<BoxCollider2D>(go);
        col.size = sprite.bounds.size;
        col.offset = Vector2.zero;

        Selection.activeGameObject = go;
        EditorSceneManager.MarkSceneDirty(go.scene);
        EditorUtility.DisplayDialog("Emplatado", "Listo: Ventanilla_Emplatado colocada. Muévela si quieres y guarda con Ctrl + S.", "Ok");
    }

    [MenuItem("Tools/Cooking Cachuy/Agregar burbujas de apuro")]
    public static void AgregarBurbujas()
    {
        GameObject go = GameObject.Find("Ventanilla_Emplatado");
        if (go == null)
        {
            EditorUtility.DisplayDialog("Burbujas", "Primero coloca la ventanilla con 'Colocar ventanilla de emplatado'.", "Ok");
            return;
        }

        BurbujasApuro b = go.GetComponent<BurbujasApuro>();
        if (b == null) b = Undo.AddComponent<BurbujasApuro>(go);
        Undo.RecordObject(b, "Configurar burbujas");

        Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath("Assets/Sprites/Comedor/burbujas_apuro.png").OfType<Sprite>().ToArray();
        b.spriteCuerpo = sprites.FirstOrDefault(x => x.name == "Burbuja_Cuerpo");
        b.spriteCola = sprites.FirstOrDefault(x => x.name == "Burbuja_Cola");
        if (b.fuente == null) b.fuente = AssetDatabase.LoadAssetAtPath<TMPro.TMP_FontAsset>("Assets/Fuentes/pixel.asset");
        b.ancla = go.transform;

        Selection.activeGameObject = go;
        EditorSceneManager.MarkSceneDirty(go.scene);
        EditorUtility.DisplayDialog("Burbujas", "Listo: burbujas agregadas a Ventanilla_Emplatado. Los textos se editan en su Inspector. Guarda con Ctrl + S.", "Ok");
    }

    [MenuItem("Tools/Cooking Cachuy/Colocar tacho en emplatado")]
    public static void ColocarTachoEmplatado()
    {
        GameObject estacion = GameObject.Find("Estacion de Emplatado");
        GameObject original = GameObject.Find("TachoDeBasuraCoccion");
        GameObject coccion = GameObject.Find("Estacion de Coccion");
        if (estacion == null || original == null)
        {
            EditorUtility.DisplayDialog("Tacho", "No encontré 'Estacion de Emplatado' o 'TachoDeBasuraCoccion' en la escena.", "Ok");
            return;
        }

        Transform existente = estacion.transform.Find("TachoDeBasuraEmplatado");
        GameObject tacho;
        if (existente != null) tacho = existente.gameObject;
        else
        {
            tacho = Object.Instantiate(original, estacion.transform);
            tacho.name = "TachoDeBasuraEmplatado";
            Undo.RegisterCreatedObjectUndo(tacho, "Crear tacho de emplatado");
            Vector3 relativo = coccion != null ? original.transform.position - coccion.transform.position : new Vector3(-7.55f, -4.13f, 0f);
            tacho.transform.position = estacion.transform.position + relativo;
        }

        Selection.activeGameObject = tacho;
        EditorSceneManager.MarkSceneDirty(tacho.scene);
        EditorUtility.DisplayDialog("Tacho", "Listo: TachoDeBasuraEmplatado colocado. Muévelo a donde quieras y guarda con Ctrl + S.", "Ok");
    }

    private static Sprite Buscar(Sprite[] sprites, string nombre)
    {
        return sprites.FirstOrDefault(s => s.name == nombre);
    }

    private static GameObject Crear(Transform padre, string nombre, Sprite sprite, Vector3 posicion)
    {
        Transform existente = padre.Find(nombre);
        GameObject go;
        if (existente != null)
        {
            go = existente.gameObject;
            Undo.RecordObject(go.transform, "Mover " + nombre);
        }
        else
        {
            go = new GameObject(nombre);
            Undo.RegisterCreatedObjectUndo(go, "Crear " + nombre);
            go.transform.SetParent(padre, false);
        }

        go.transform.position = posicion;
        go.transform.localScale = Vector3.one;

        SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
        if (sr == null) sr = Undo.AddComponent<SpriteRenderer>(go);
        Undo.RecordObject(sr, "Sprite " + nombre);
        sr.sprite = sprite;
        sr.sortingOrder = 0;
        return go;
    }

    private static int MoverSpawns()
    {
        ClienteSpwan spawner = Object.FindFirstObjectByType<ClienteSpwan>();
        if (spawner == null) return 0;

        SerializedObject so = new SerializedObject(spawner);
        SerializedProperty lista = so.FindProperty("spawnsTrf");
        if (lista == null) return 0;

        int n = 0;
        for (int i = 0; i < lista.arraySize; i++)
        {
            Transform t = lista.GetArrayElementAtIndex(i).objectReferenceValue as Transform;
            if (t == null) continue;
            Undo.RecordObject(t, "Mover spawn");
            t.position = PosEntradaClientes;
            n++;
        }
        return n;
    }
}
