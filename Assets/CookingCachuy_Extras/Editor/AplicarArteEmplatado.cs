#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// Tools > Cooking Cachuy > Aplicar arte nuevo de Emplatado
/// Usa las imágenes de Assets/Sprites/Zona_emplatado:
///   - ze_fondo-export : pared azul + mesa de ladrillos + bandeja (todo en uno)
///   - ze_partes       : barra metálica para las entradas y las 3 salsas
/// Se puede deshacer con Ctrl + Z.
public static class AplicarArteEmplatado
{
    const string Fondo = "Assets/Sprites/Zona_emplatado/ze_fondo-export.png";
    const string Partes = "Assets/Sprites/Zona_emplatado/ze_partes.png";

    // posiciones medidas en el dibujo (en unidades, desde el centro de la pantalla de emplatado)
    static readonly Vector2 Bandeja = new Vector2(-0.68f, -2.38f);   // centro de la bandeja dibujada en el fondo
    static readonly Vector2 Plato = new Vector2(-0.30f, -2.05f);     // el plato encima de la bandeja
    const float BarraY = 1.49f;                                       // barra metálica de las entradas
    const float EntradasY = 1.75f;                                    // donde se apoyan las entradas
    static readonly float[] SalsasX = { -1.40f, -0.19f, 1.00f };
    const float SalsasY = 0.02f;

    [MenuItem("Tools/Cooking Cachuy/Aplicar arte nuevo de Emplatado")]
    static void Aplicar()
    {
        var estacion = Buscar("Estacion de Emplatado");
        if (estacion == null) { Debug.LogError("No encontré 'Estacion de Emplatado' en la escena abierta."); return; }

        // centro de la pantalla de emplatado = ancla de la cámara (TransicionDeEstaciones.anclaEnsamblado)
        Vector3 centro = estacion.position;
        var trans = Object.FindFirstObjectByType<TransicionDeEstaciones>();
        if (trans != null)
        {
            var p = new SerializedObject(trans).FindProperty("anclaEnsamblado");
            if (p != null && p.objectReferenceValue is Transform t) centro = t.position;
        }

        var spFondo = Sprite0(Fondo);
        var partes = Sprites(Partes);
        if (spFondo == null || partes.Count < 6) { Debug.LogError("No encontré ze_fondo-export o ze_partes en Assets/Sprites/Zona_emplatado."); return; }
        Sprite P(int i) => partes.Find(s => s.name == "ze_partes_" + i);

        Undo.SetCurrentGroupName("Arte nuevo de Emplatado");
        int grupo = Undo.GetCurrentGroup();

        // 1. Fondo (pared azul + ladrillos + bandeja)
        var fondo = Hijo(estacion, "Fondo_Emplatado_Nuevo", spFondo, -4);
        fondo.position = new Vector3(centro.x, centro.y, estacion.position.z);

        // 2. Lo viejo que ahora ya viene en el fondo: se esconde (no se borra)
        EsconderPorSprite("mesa madera 1", centro);              // mesa de madera vieja
        EsconderPorSprite("Assets zona de emplatado1_6", centro); // bandeja vieja

        // 3. Barra metálica de las entradas
        var barraSr = BuscarPorSprite("Mesa Zona de emplatado_1", centro);
        var barra = barraSr != null ? barraSr.transform : null;
        if (barra != null)
        {
            var sr = barra.GetComponent<SpriteRenderer>();
            Undo.RecordObject(sr, "barra"); sr.sprite = P(2);
            Undo.RecordObject(barra, "barra"); barra.position = new Vector3(centro.x, centro.y + BarraY, barra.position.z);
            barra.localScale = Vector3.one;
        }

        // 4. Bandeja y plato encima de la bandeja dibujada
        Mover(estacion, "Bandeja", centro, Bandeja);
        Mover(estacion, "Plato", centro, Plato);

        // 5. Entradas en fila sobre la barra (a la izquierda del ticket grande)
        AcomodarEntradas(estacion, centro);

        // 5b. El posa-tickets ya no se usa (los tickets ahora están en la UI): se esconde
        var bt = Buscar("Bandeja Ticket", estacion);
        if (bt != null)
            foreach (var sr in bt.GetComponentsInChildren<SpriteRenderer>(true)) { Undo.RecordObject(sr, "posatickets"); sr.enabled = false; }

        // 6. Salsas (decoración)
        for (int i = 0; i < 3; i++)
        {
            var s = Hijo(estacion, "Salsa_" + (i + 1), P(3 + i), 2);
            s.position = new Vector3(centro.x + SalsasX[i], centro.y + SalsasY, estacion.position.z);
        }

        Undo.CollapseUndoOperations(grupo);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(estacion.gameObject.scene);
        Debug.Log("[Emplatado] Arte nuevo aplicado. Revisa y guarda la escena (Ctrl + S). Ctrl + Z para deshacer.");
    }

    // Orden de izquierda a derecha: ensalada, ceviche, tequeños, menestrón
    static readonly string[] OrdenEntradas = { "Posicion2", "Posicion1", "Posicion4", "Posicion3" };
    static readonly float[] EntradasX = { -7.0f, -4.6f, -2.2f, 0.2f };

    [MenuItem("Tools/Cooking Cachuy/Acomodar entradas en la barra")]
    static void SoloEntradas()
    {
        var estacion = Buscar("Estacion de Emplatado");
        if (estacion == null) { Debug.LogError("No encontré 'Estacion de Emplatado'."); return; }
        Vector3 centro = estacion.position;
        var trans = Object.FindFirstObjectByType<TransicionDeEstaciones>();
        if (trans != null)
        {
            var p = new SerializedObject(trans).FindProperty("anclaEnsamblado");
            if (p != null && p.objectReferenceValue is Transform t) centro = t.position;
        }
        AcomodarEntradas(estacion, centro);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(estacion.gameObject.scene);
        Debug.Log("[Emplatado] Entradas acomodadas en fila. Guarda la escena (Ctrl + S).");
    }

    static void AcomodarEntradas(Transform estacion, Vector3 centro)
    {
        var inv = Buscar("InventarioEstacionEmplatado", estacion);
        if (inv == null) return;
        for (int i = 0; i < OrdenEntradas.Length; i++)
        {
            var pos = inv.Find(OrdenEntradas[i]);
            if (pos == null) continue;
            Undo.RecordObject(pos, "entradas");
            pos.position = new Vector3(centro.x + EntradasX[i], centro.y + EntradasY, pos.position.z);
        }
    }

    // ---------- ayudas ----------
    static Transform Buscar(string nombre, Transform dentro = null)
    {
        if (dentro != null)
        {
            foreach (var t in dentro.GetComponentsInChildren<Transform>(true)) if (t.name == nombre) return t;
            return null;
        }
        foreach (var go in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (go.name == nombre) return go;
        return null;
    }

    static Transform Hijo(Transform padre, string nombre, Sprite sp, int orden)
    {
        var t = padre.Find(nombre);
        if (t == null)
        {
            var go = new GameObject(nombre);
            Undo.RegisterCreatedObjectUndo(go, nombre);
            go.transform.SetParent(padre, false);
            go.AddComponent<SpriteRenderer>();
            t = go.transform;
        }
        var sr = t.GetComponent<SpriteRenderer>();
        Undo.RecordObject(sr, nombre);
        sr.sprite = sp; sr.sortingOrder = orden;
        Undo.RecordObject(t, nombre);
        t.localScale = Vector3.one;
        return t;
    }

    // busca el SpriteRenderer con ese sprite que esté en la pantalla de emplatado
    static SpriteRenderer BuscarPorSprite(string nombreSprite, Vector3 centro)
    {
        foreach (var sr in Object.FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (sr.sprite != null && sr.sprite.name == nombreSprite && Mathf.Abs(sr.transform.position.y - centro.y) < 6f)
                return sr;
        return null;
    }

    static void EsconderPorSprite(string nombreSprite, Vector3 centro)
    {
        var sr = BuscarPorSprite(nombreSprite, centro);
        if (sr == null) { Debug.LogWarning("[Emplatado] No encontré el sprite " + nombreSprite + " (quizá ya estaba escondido)."); return; }
        Undo.RecordObject(sr, "esconder"); sr.enabled = false;
    }

    static void Mover(Transform estacion, string nombre, Vector3 centro, Vector2 rel)
    {
        var t = Buscar(nombre, estacion);
        if (t == null) return;
        Undo.RecordObject(t, "mover");
        t.position = new Vector3(centro.x + rel.x, centro.y + rel.y, t.position.z);
    }

    static Sprite Sprite0(string ruta)
    {
        foreach (var o in AssetDatabase.LoadAllAssetsAtPath(ruta)) if (o is Sprite s) return s;
        return null;
    }

    static List<Sprite> Sprites(string ruta)
    {
        var l = new List<Sprite>();
        foreach (var o in AssetDatabase.LoadAllAssetsAtPath(ruta)) if (o is Sprite s) l.Add(s);
        return l;
    }
}
#endif
