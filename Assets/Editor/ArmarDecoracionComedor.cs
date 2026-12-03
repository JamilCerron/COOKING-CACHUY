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
