#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// Tools > Cooking Cachuy > Preparar bandeja y cremas
///  - Fondo en piezas separadas (como Corte y Cocción): pared azul, mesa de ladrillos y bandeja, cada una su sprite
///  - Zona de la bandeja (collider) del tamaño de la bandeja
///  - En la bandeja, juntos: entrada a la izquierda, plato al centro, 3 cremas chiquitas a la derecha
///  - Las 3 botellas (kétchup, mostaza, mayonesa) van en el mostrador y se arrastran con el dedo
///  - Contornos punteados donde va cada cosa (se esconden al ocuparse); sin el plato vacío
///  - Agrega "Gestor Cremas" a la Estacion de Emplatado
/// Se puede deshacer con Ctrl + Z.
public static class PrepararBandejaYCremas
{
    const string Pared = "Assets/Sprites/Zona_emplatado/Nuevos/pared_azul.png";
    const string MesaImg = "Assets/Sprites/Zona_emplatado/Nuevos/Separado/emp_mesa.png";
    const string BandejaImg = "Assets/Sprites/Zona_emplatado/Nuevos/Separado/emp_bandeja.png";
    const string Cremas = "Assets/Sprites/Zona_emplatado/Nuevos/Cremas/";
    static readonly string[] Claves = { "ketchup", "mostaza", "mayonesa" };

    // medidas de la bandeja nueva (en unidades, desde el centro de la pantalla de emplatado)
    static readonly Vector2 BandejaCentro = new Vector2(-0.675f, -2.385f);
    static readonly Vector2 BandejaTamano = new Vector2(9.15f, 2.73f);
    static readonly Vector2 PuntoEntrada = new Vector2(-2.8f, -1.95f);
    static readonly Vector2 PuntoPlato = new Vector2(-0.85f, -2.5f);
    static readonly float[] CremaX = { 0.45f, 1.3f, 0.9f };
    static readonly float[] CremaY = { -1.55f, -1.55f, -2.4f };
    const float BotellaX = -7.6f;                                   // botellas: columna a la izquierda
    static readonly float[] BotellaY = { -0.5f, -1.85f, -3.2f };
    // entradas arriba en la barra, más chicas: ceviche, ensalada, tequeños, menestrón
    static readonly string[] OrdenEntradas = { "Posicion1", "Posicion2", "Posicion4", "Posicion3" };
    static readonly float[] EntradasX = { -7.85f, -5.8f, -3.75f, -1.7f };
    const float EntradasY = 1.75f;
    const float EscalaEntradas = 0.75f;
    const float EscalaMarcaEntrada = 0.8f;

    [MenuItem("Tools/Cooking Cachuy/Preparar bandeja y cremas")]
    static void Preparar()
    {
        var estacion = Buscar("Estacion de Emplatado", null);
        if (estacion == null) { Debug.LogError("No encontré 'Estacion de Emplatado'."); return; }
        Vector3 c = estacion.position;
        var trans = Object.FindFirstObjectByType<TransicionDeEstaciones>();
        if (trans != null)
        {
            var p = new SerializedObject(trans).FindProperty("anclaEnsamblado");
            if (p != null && p.objectReferenceValue is Transform t) c = t.position;
        }

        Sprite fondo = Cargar(Pared);
        Sprite mesaSp = Cargar(MesaImg);
        Sprite bandejaSp = Cargar(BandejaImg);
        var botellas = new Sprite[3];
        var potes = new Sprite[3];
        for (int i = 0; i < 3; i++)
        {
            botellas[i] = Cargar(Cremas + "botella_" + Claves[i] + ".png");
            potes[i] = Cargar(Cremas + "pote_" + Claves[i] + ".png");
        }
        Sprite mPlato = Cargar(Cremas + "marcador_plato.png");
        Sprite mEntrada = Cargar(Cremas + "marcador_entrada.png");
        Sprite mCrema = Cargar(Cremas + "marcador_crema_redondo.png");
        if (fondo == null || mesaSp == null || bandejaSp == null || botellas[0] == null || potes[0] == null || mPlato == null)
        { Debug.LogError("Faltan imágenes (pared_azul, emp_mesa, emp_bandeja o las de Cremas)."); return; }

        Undo.SetCurrentGroupName("Bandeja grande y cremas");
        int grupo = Undo.GetCurrentGroup();

        // 1. fondo
        var f = Buscar("Fondo_Emplatado_Nuevo", estacion);
        if (f == null) { Debug.LogError("Primero usa 'Aplicar arte nuevo de Emplatado'."); return; }
        var fsr = f.GetComponent<SpriteRenderer>();
        Undo.RecordObject(fsr, "fondo"); fsr.sprite = fondo;
        Undo.RecordObject(f, "fondo"); f.position = new Vector3(c.x, c.y, f.position.z);
        Pieza(estacion, "Mesa_Emplatado", mesaSp, c, Vector2.zero, -3);
        Pieza(estacion, "Bandeja_Dibujo", bandejaSp, c, BandejaCentro, -2);

        // 2. zona de la bandeja
        var bandeja = Buscar("Bandeja", estacion);
        BoxCollider2D col = null;
        if (bandeja != null)
        {
            col = bandeja.GetComponent<BoxCollider2D>();
            if (col != null)
            {
                Undo.RecordObject(col, "zona bandeja");
                Vector3 centro = new Vector3(c.x + BandejaCentro.x, c.y + BandejaCentro.y, bandeja.position.z);
                Vector3 local = bandeja.InverseTransformPoint(centro);
                Vector3 esc = bandeja.lossyScale;
                col.offset = new Vector2(local.x, local.y);
                col.size = new Vector2(BandejaTamano.x / Mathf.Abs(esc.x), BandejaTamano.y / Mathf.Abs(esc.y));
            }
            Poner(bandeja.Find("PuntoColocacion"), c, PuntoEntrada);
        }
        Poner(Buscar("Plato", estacion), c, PuntoPlato);

        // 3. espacios para cremas en la bandeja
        var puntos = new Transform[3];
        string[] nombres = { "Ketchup", "Mostaza", "Mayonesa" };
        for (int i = 0; i < 3; i++)
        {
            string n = "PuntoCrema_" + nombres[i];
            var t = bandeja != null ? bandeja.Find(n) : null;
            if (t == null && bandeja != null && nombres[i] == "Mayonesa") t = bandeja.Find("PuntoCrema_Aji");   // versión anterior
            if (t != null && t.name != n) { Undo.RecordObject(t.gameObject, n); t.gameObject.name = n; }
            if (t == null)
            {
                var go = new GameObject(n);
                Undo.RegisterCreatedObjectUndo(go, n);
                go.transform.SetParent(bandeja != null ? bandeja : estacion, false);
                t = go.transform;
            }
            Poner(t, c, new Vector2(CremaX[i], CremaY[i]));
            puntos[i] = t;
        }

        // 4. botellas para arrastrar (Salsa_1..3) sobre el mostrador
        for (int i = 0; i < 3; i++)
        {
            var b = Buscar("Botella_" + Claves[i], estacion) ?? Buscar("Botella_aji", i == 2 ? estacion : null, true) ?? Buscar("Salsa_" + (i + 1), estacion);
            if (b == null)
            {
                var go = new GameObject("Salsa_" + (i + 1));
                Undo.RegisterCreatedObjectUndo(go, "salsa");
                go.transform.SetParent(estacion, false);
                go.AddComponent<SpriteRenderer>();
                b = go.transform;
            }
            Undo.RecordObject(b.gameObject, "salsa"); b.gameObject.name = "Botella_" + Claves[i];
            Poner(b, c, new Vector2(BotellaX, BotellaY[i]));
            var sr = b.GetComponent<SpriteRenderer>();
            Undo.RecordObject(sr, "salsa"); sr.sprite = botellas[i]; sr.sortingOrder = 3;
            var bc = b.GetComponent<BoxCollider2D>();
            if (bc != null) Undo.DestroyObjectImmediate(bc);          // se vuelve a crear con el tamaño de la botella
            Undo.AddComponent<BoxCollider2D>(b.gameObject);
            var fc = b.GetComponent<FuenteCrema>();
            if (fc == null) fc = Undo.AddComponent<FuenteCrema>(b.gameObject);
            Undo.RecordObject(fc, "salsa"); fc.tipo = (TipoCrema)i;
        }

        // 4a. entradas arriba, más chicas
        var inv = Buscar("InventarioEstacionEmplatado", estacion);
        if (inv != null)
            for (int i = 0; i < OrdenEntradas.Length; i++)
            {
                var pe = inv.Find(OrdenEntradas[i]);
                if (pe == null) continue;
                Poner(pe, c, new Vector2(EntradasX[i], EntradasY));
                pe.localScale = Vector3.one * EscalaEntradas;
            }

        // 4a2. el posa-tickets ya no se usa
        var bt = Buscar("Bandeja Ticket", estacion);
        if (bt != null)
            foreach (var r in bt.GetComponentsInChildren<SpriteRenderer>(true)) { Undo.RecordObject(r, "posatickets"); r.enabled = false; }

        // 4b. sin plato vacío: se esconde su dibujo (el plato servido se sigue creando ahí)
        var plato = Buscar("Plato", estacion);
        if (plato != null)
        {
            var psr = plato.GetComponent<SpriteRenderer>();
            if (psr != null) { Undo.RecordObject(psr, "plato"); psr.enabled = false; }
        }

        // 4c. contornos punteados
        Transform puntoPlato = plato != null ? (plato.Find("PuntoColocacion") ?? plato) : null;
        Marcador(estacion, "Marca_Plato", mPlato, c, PuntoPlato, MarcadorPunto.QueVigila.HijosDe, puntoPlato, 0);
        Marcador(estacion, "Marca_Entrada", mEntrada, c, PuntoEntrada, MarcadorPunto.QueVigila.EntradaServida, null, 0);
        var me = estacion.Find("Marca_Entrada");
        if (me != null) { Undo.RecordObject(me, "marca"); me.localScale = Vector3.one * EscalaMarcaEntrada; }
        for (int i = 0; i < 3; i++)
            Marcador(estacion, "Marca_Crema_" + Claves[i], mCrema, c, new Vector2(CremaX[i], CremaY[i]), MarcadorPunto.QueVigila.Crema, null, i);

        // 5. gestor
        var gc = estacion.GetComponent<GestorCremas>();
        if (gc == null) gc = Undo.AddComponent<GestorCremas>(estacion.gameObject);
        Undo.RecordObject(gc, "gestor");
        gc.zonaBandeja = col;
        gc.puntosBandeja = puntos;
        gc.spritesPote = potes;
        gc.escalaPoteEnBandeja = 0.55f;

        // 6. avisos del mezclador (Cocción)
        var mez = Object.FindFirstObjectByType<Mezclador>();
        if (mez != null && mez.GetComponent<AvisosMezclador>() == null) Undo.AddComponent<AvisosMezclador>(mez.gameObject);

        Undo.CollapseUndoOperations(grupo);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(estacion.gameObject.scene);
        Debug.Log("[Cremas] Listo: bandeja grande, espacios de cremas, potes arrastrables y Gestor Cremas. Guarda la escena (Ctrl + S).");
    }

    static void Pieza(Transform estacion, string nombre, Sprite sp, Vector3 c, Vector2 rel, int orden)
    {
        var t = estacion.Find(nombre);
        if (t == null)
        {
            var go = new GameObject(nombre);
            Undo.RegisterCreatedObjectUndo(go, nombre);
            go.transform.SetParent(estacion, false);
            go.AddComponent<SpriteRenderer>();
            t = go.transform;
        }
        var sr = t.GetComponent<SpriteRenderer>();
        Undo.RecordObject(sr, nombre); sr.sprite = sp; sr.sortingOrder = orden;
        Poner(t, c, rel);
        t.localScale = Vector3.one;
    }

    static Sprite Cargar(string ruta)
    {
        AsegurarSprite(ruta);
        foreach (var o in AssetDatabase.LoadAllAssetsAtPath(ruta)) if (o is Sprite s) return s;
        return null;
    }

    static void Marcador(Transform estacion, string nombre, Sprite sp, Vector3 c, Vector2 rel,
                         MarcadorPunto.QueVigila modo, Transform objetivo, int crema)
    {
        var t = estacion.Find(nombre);
        if (t == null && nombre.EndsWith("mayonesa")) t = estacion.Find(nombre.Replace("mayonesa", "aji"));   // versión anterior
        if (t != null && t.name != nombre) { Undo.RecordObject(t.gameObject, nombre); t.gameObject.name = nombre; }
        if (t == null)
        {
            var go = new GameObject(nombre);
            Undo.RegisterCreatedObjectUndo(go, nombre);
            go.transform.SetParent(estacion, false);
            go.AddComponent<SpriteRenderer>();
            go.AddComponent<MarcadorPunto>();
            t = go.transform;
        }
        Poner(t, c, rel);
        var sr = t.GetComponent<SpriteRenderer>();
        Undo.RecordObject(sr, nombre); sr.sprite = sp; sr.sortingOrder = 1;
        var m = t.GetComponent<MarcadorPunto>();
        Undo.RecordObject(m, nombre); m.vigila = modo; m.objetivo = objetivo; m.crema = (TipoCrema)crema;
    }

    static void Poner(Transform t, Vector3 c, Vector2 rel)
    {
        if (t == null) return;
        Undo.RecordObject(t, "mover");
        t.position = new Vector3(c.x + rel.x, c.y + rel.y, t.position.z);
    }

    // versión que no busca en toda la escena si "dentro" es null
    static Transform Buscar(string nombre, Transform dentro, bool soloDentro)
    {
        if (dentro == null && soloDentro) return null;
        return Buscar(nombre, dentro);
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

    static void AsegurarSprite(string ruta)
    {
        var ti = AssetImporter.GetAtPath(ruta) as TextureImporter;
        if (ti == null) return;
        if (ti.textureType == TextureImporterType.Sprite && ti.filterMode == FilterMode.Point) return;
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.spritePixelsPerUnit = 100;
        ti.filterMode = FilterMode.Point;
        ti.mipmapEnabled = false;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.SaveAndReimport();
    }
}
#endif
