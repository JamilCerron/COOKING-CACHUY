#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// Tools > Cooking Cachuy > Preparar rejilla de cocidos y plato
///  1. Esconde el mezclador (dibujo y clic). Sigue existiendo: Cocinador le manda lo cocido y la rejilla lo recoge.
///  2. Crea la "Rejilla de cocidos" (6 lugares) que viaja entre Cocción y Emplatado.
///  3. Crea el plato donde se arma el platillo, en el lugar de tu contorno "Marca_Plato", y muestra el plato vacío.
///  4. Pone la zona de la bandeja, el punto de la entrada y los de las cremas donde están tus contornos.
///  5. Pone los sprites de pollo, hígado y carne cortados.
/// Se puede deshacer con Ctrl + Z (menos el paso 5, que cambia los prefabs; se revierte desde Git).
public static class PrepararRejillaCocidos
{
    const string HojaRejilla = "Assets/Sprites/Assets Corregidos/Assets Corregidos y coloreados/Zona coccion.png";
    const string SpriteRejilla = "Zona coccion_11";
    const string CarpetaCarnes = "Assets/Sprites/Ingredientes_Nuevos/";

    static readonly Vector2[] Lugares =
    {
        new Vector2(-1.05f, 0.45f), new Vector2(0f, 0.45f), new Vector2(1.05f, 0.45f),
        new Vector2(-1.05f, -0.55f), new Vector2(0f, -0.55f), new Vector2(1.05f, -0.55f),
    };

    [MenuItem("Tools/Cooking Cachuy/Preparar rejilla de cocidos y plato")]
    static void Preparar()
    {
        var estacion = Buscar("Estacion de Emplatado", null);
        var mez = Object.FindFirstObjectByType<Mezclador>(FindObjectsInactive.Include);
        if (estacion == null || mez == null) { Debug.LogError("No encontré 'Estacion de Emplatado' o el Mezclador."); return; }

        Undo.SetCurrentGroupName("Rejilla de cocidos");
        int grupo = Undo.GetCurrentGroup();

        // 1. mezclador escondido (dibujo + clic)
        var aEsconder = new List<GameObject> { mez.gameObject };
        var ms = Buscar("Mezclador_Sprite", null); if (ms != null) aEsconder.Add(ms.gameObject);
        foreach (var go in aEsconder)
        {
            foreach (var r in go.GetComponentsInChildren<SpriteRenderer>(true)) { Undo.RecordObject(r, "mezclador"); r.enabled = false; }
            foreach (var c in go.GetComponentsInChildren<Collider2D>(true)) { Undo.RecordObject(c, "mezclador"); c.enabled = false; }
        }

        // 2. rejilla de cocidos
        Sprite rejillaSp = null;
        foreach (var o in AssetDatabase.LoadAllAssetsAtPath(HojaRejilla)) if (o is Sprite s && s.name == SpriteRejilla) rejillaSp = s;
        var rej = Buscar("RejillaCocidos", null);
        if (rej == null)
        {
            var go = new GameObject("RejillaCocidos");
            Undo.RegisterCreatedObjectUndo(go, "rejilla");
            rej = go.transform;
            var dib = new GameObject("Dibujo"); dib.transform.SetParent(rej, false);
            dib.AddComponent<SpriteRenderer>();
            for (int i = 0; i < Lugares.Length; i++)
            {
                var p = new GameObject("Lugar_" + (i + 1)); p.transform.SetParent(rej, false);
                p.transform.localPosition = Lugares[i];
            }
        }
        var dibujo = rej.Find("Dibujo");
        var dsr = dibujo.GetComponent<SpriteRenderer>();
        Undo.RecordObject(dsr, "rejilla"); dsr.sprite = rejillaSp; dsr.sortingOrder = 2;
        Undo.RecordObject(dibujo, "rejilla"); dibujo.localScale = Vector3.one * 0.8f;
        var rc = rej.GetComponent<RejillaCocidos>();
        if (rc == null) rc = Undo.AddComponent<RejillaCocidos>(rej.gameObject);
        Undo.RecordObject(rc, "rejilla");
        rc.mezclador = mez;
        var lugares = new List<Transform>();
        for (int i = 0; i < Lugares.Length; i++) { var l = rej.Find("Lugar_" + (i + 1)); if (l != null) lugares.Add(l); }
        rc.puntos = lugares.ToArray();
        Undo.RecordObject(rej, "rejilla");
        rej.position = mez.transform.position;   // empieza en Cocción, donde estaba el mezclador

        // 3. plato donde se arma el platillo (en tu contorno Marca_Plato)
        var marcaPlato = Buscar("Marca_Plato", estacion);
        var plato = Buscar("Plato", estacion);
        Vector3 posPlato = marcaPlato != null ? marcaPlato.position : (plato != null ? plato.position : estacion.position);
        if (plato != null)
        {
            Undo.RecordObject(plato, "plato"); plato.position = new Vector3(posPlato.x, posPlato.y, plato.position.z);
            var psr = plato.GetComponent<SpriteRenderer>();
            if (psr != null) { Undo.RecordObject(psr, "plato"); psr.enabled = true; }   // ahora sí: plato vacío
        }
        if (marcaPlato != null) { Undo.RecordObject(marcaPlato.gameObject, "marca"); marcaPlato.gameObject.SetActive(false); }

        var armado = Buscar("ArmadoDePlato", estacion);
        if (armado == null)
        {
            var go = new GameObject("ArmadoDePlato");
            Undo.RegisterCreatedObjectUndo(go, "armado");
            go.transform.SetParent(estacion, false);
            armado = go.transform;
        }
        Undo.RecordObject(armado, "armado"); armado.position = new Vector3(posPlato.x, posPlato.y, 0f);
        var bc = armado.GetComponent<BoxCollider2D>();
        if (bc == null) bc = Undo.AddComponent<BoxCollider2D>(armado.gameObject);
        Undo.RecordObject(bc, "armado"); bc.size = new Vector2(2.8f, 1.8f); bc.isTrigger = true;
        var pa = armado.GetComponent<PlatoArmado>();
        if (pa == null) pa = Undo.AddComponent<PlatoArmado>(armado.gameObject);
        Undo.RecordObject(pa, "armado"); pa.mezclador = mez;

        // 4. zona de bandeja y puntos, donde están tus contornos
        var bandeja = Buscar("Bandeja", estacion);
        var dibBandeja = Buscar("Bandeja_Dibujo", estacion);
        if (bandeja != null && dibBandeja != null)
        {
            var col = bandeja.GetComponent<BoxCollider2D>();
            var r = dibBandeja.GetComponent<SpriteRenderer>();
            if (col != null && r != null && r.sprite != null)
            {
                Bounds b = new Bounds(dibBandeja.position, Vector3.Scale(r.sprite.bounds.size, dibBandeja.lossyScale));
                Undo.RecordObject(col, "zona");
                Vector3 local = bandeja.InverseTransformPoint(b.center);
                col.offset = new Vector2(local.x, local.y);
                col.size = new Vector2(b.size.x / Mathf.Abs(bandeja.lossyScale.x), b.size.y / Mathf.Abs(bandeja.lossyScale.y));
            }
            Igualar(bandeja.Find("PuntoColocacion"), Buscar("Marca_Entrada", estacion));
            foreach (var n in new[] { "Ketchup", "Mostaza", "Mayonesa" })
                Igualar(bandeja.Find("PuntoCrema_" + n), Buscar("Marca_Crema_" + n.ToLower(), estacion));
        }

        Undo.CollapseUndoOperations(grupo);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(estacion.gameObject.scene);

        // 5. carnes cortadas
        PonerCarnes();

        Debug.Log("[Rejilla] Listo: mezclador escondido, rejilla de cocidos, plato para armar y carnes cortadas. Guarda la escena (Ctrl + S).");
    }

    static void PonerCarnes()
    {
        var mapa = new Dictionary<Ingrediente.TipoIngrediente, string>
        {
            { Ingrediente.TipoIngrediente.Pollo, "pollo_cortado.png" },
            { Ingrediente.TipoIngrediente.Higado, "higado_cortado.png" },
            { Ingrediente.TipoIngrediente.Carne, "carne_cortado.png" },
        };
        foreach (var g in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefabs/Ingredientes" }))
        {
            string ruta = AssetDatabase.GUIDToAssetPath(g);
            var raiz = PrefabUtility.LoadPrefabContents(ruta);
            try
            {
                var ing = raiz.GetComponent<Ingrediente>();
                if (ing == null || raiz.name == "Ingrediente_Base" || !mapa.TryGetValue(ing.tipoIngrediente, out var archivo)) continue;
                var sp = CargarSprite(CarpetaCarnes + archivo);
                if (sp == null) continue;
                var spe = raiz.GetComponent<SpritesPorEstado>();
                if (spe == null) spe = raiz.AddComponent<SpritesPorEstado>();
                spe.cortado = sp;
                PrefabUtility.SaveAsPrefabAsset(raiz, ruta);
            }
            finally { PrefabUtility.UnloadPrefabContents(raiz); }
        }
    }

    static Sprite CargarSprite(string ruta)
    {
        var ti = AssetImporter.GetAtPath(ruta) as TextureImporter;
        if (ti != null && (ti.textureType != TextureImporterType.Sprite || ti.filterMode != FilterMode.Point))
        {
            ti.textureType = TextureImporterType.Sprite; ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = 100; ti.filterMode = FilterMode.Point; ti.mipmapEnabled = false;
            ti.textureCompression = TextureImporterCompression.Uncompressed; ti.SaveAndReimport();
        }
        foreach (var o in AssetDatabase.LoadAllAssetsAtPath(ruta)) if (o is Sprite s) return s;
        return null;
    }

    static void Igualar(Transform punto, Transform marca)
    {
        if (punto == null || marca == null) return;
        Undo.RecordObject(punto, "punto");
        punto.position = new Vector3(marca.position.x, marca.position.y, punto.position.z);
    }

    static Transform Buscar(string nombre, Transform dentro)
    {
        if (dentro != null)
        {
            foreach (var t in dentro.GetComponentsInChildren<Transform>(true)) if (t.name == nombre) return t;
            return null;
        }
        foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == nombre) return t;
        return null;
    }
}
#endif
