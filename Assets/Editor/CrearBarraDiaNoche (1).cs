#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// Ventana del editor que arma la barra de día/noche automáticamente.
/// IMPORTANTE: este archivo va dentro de una carpeta llamada "Editor"
/// (por ejemplo: Assets/Editor/CrearBarraDiaNoche.cs).
/// Abrir desde el menú: Tools → Cooking Cachuy → 3. Crear Barra Día-Noche
public class CrearBarraDiaNoche : EditorWindow
{
    // Dónde crearla
    private Canvas canvasDestino;

    // Sprites
    private Sprite spriteBarra;
    private Sprite spriteSol;
    private Sprite spriteLuna;
    private Sprite spriteMarcador;      // si está vacío usa el sol
    private Sprite spriteMarcadorNoche; // si está vacío usa la luna

    // Tamaños (en píxeles del Canvas)
    private Vector2 tamBarra = new Vector2(480f, 40f);
    private float tamSol = 110f;
    private float tamLuna = 110f;
    private float tamMarcador = 30f;
    private float distanciaDesdeArriba = 70f;

    // Opciones
    private bool ponerPixelArt = true;
    private bool cambiarALuna = false;
    private bool moverSolGrande = true;
    private float margenDerechoSol = 0.12f;

    [MenuItem("Tools/Cooking Cachuy/3. Crear Barra Día-Noche")]
    public static void Abrir()
    {
        var ventana = GetWindow<CrearBarraDiaNoche>("Barra Día-Noche");
        ventana.minSize = new Vector2(340, 300);
    }

    // Si seleccionas un Canvas (o algo dentro de uno) en la jerarquía, se pone solo.
    private void OnSelectionChange()
    {
        if (Selection.activeGameObject == null) return;
        Canvas c = Selection.activeGameObject.GetComponentInParent<Canvas>();
        if (c != null)
        {
            canvasDestino = c.rootCanvas;
            Repaint();
        }
    }

    private Vector2 scroll;

    private void OnGUI()
    {
        scroll = EditorGUILayout.BeginScrollView(scroll);
        EditorGUILayout.LabelField("Canvas", EditorStyles.boldLabel);
        canvasDestino = (Canvas)EditorGUILayout.ObjectField("Canvas destino", canvasDestino, typeof(Canvas), true);

        int cantidadCanvas = ContarCanvasRaiz();
        if (canvasDestino == null)
        {
            if (cantidadCanvas > 1)
                EditorGUILayout.HelpBox("Hay " + cantidadCanvas + " Canvas en la escena. Arrastra aquí el que quieres " +
                                        "o selecciónalo en la jerarquía.", MessageType.Warning);
            else if (cantidadCanvas == 1)
                EditorGUILayout.HelpBox("Se usará el único Canvas de la escena.", MessageType.None);
            else
                EditorGUILayout.HelpBox("No hay Canvas: se creará uno nuevo.", MessageType.None);
        }

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Sprites", EditorStyles.boldLabel);
        spriteBarra = (Sprite)EditorGUILayout.ObjectField("Barra (degradado)", spriteBarra, typeof(Sprite), false);
        spriteSol = (Sprite)EditorGUILayout.ObjectField("Sol", spriteSol, typeof(Sprite), false);
        spriteLuna = (Sprite)EditorGUILayout.ObjectField("Luna", spriteLuna, typeof(Sprite), false);
        spriteMarcador = (Sprite)EditorGUILayout.ObjectField("Marcador (opcional)", spriteMarcador, typeof(Sprite), false);
        spriteMarcadorNoche = (Sprite)EditorGUILayout.ObjectField("Marcador noche (opc.)", spriteMarcadorNoche, typeof(Sprite), false);

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Tamaños", EditorStyles.boldLabel);
        tamBarra = EditorGUILayout.Vector2Field("Barra (ancho, alto)", tamBarra);
        tamSol = EditorGUILayout.FloatField("Sol", tamSol);
        tamLuna = EditorGUILayout.FloatField("Luna", tamLuna);
        tamMarcador = EditorGUILayout.FloatField("Marcador", tamMarcador);
        distanciaDesdeArriba = EditorGUILayout.FloatField("Distancia desde arriba", distanciaDesdeArriba);

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Opciones", EditorStyles.boldLabel);
        ponerPixelArt = EditorGUILayout.Toggle("Ajustar sprites a pixel art", ponerPixelArt);
        moverSolGrande = EditorGUILayout.Toggle("Mover el sol grande", moverSolGrande);
        if (moverSolGrande)
            margenDerechoSol = EditorGUILayout.Slider("Dónde se detiene (der.)", margenDerechoSol, 0f, 0.5f);
        else
            cambiarALuna = EditorGUILayout.Toggle("Marcador cambia a luna", cambiarALuna);

        EditorGUILayout.Space(10);

        if (BuscarTipo("BarraDiaNoche") == null)
            EditorGUILayout.HelpBox("No encuentro BarraDiaNoche.cs en el proyecto. Puedes crear la barra igual, " +
                                    "pero el sol no se moverá hasta que agregues ese script.", MessageType.Warning);

        bool faltaCanvas = canvasDestino == null && cantidadCanvas > 1;
        GUI.enabled = spriteBarra != null && spriteSol != null && spriteLuna != null && !faltaCanvas;
        if (GUILayout.Button("Crear barra", GUILayout.Height(32)))
            Crear();
        GUI.enabled = true;

        if (spriteBarra == null || spriteSol == null || spriteLuna == null)
            EditorGUILayout.HelpBox("Arrastra al menos la barra, el sol y la luna.", MessageType.Info);

        EditorGUILayout.EndScrollView();
    }

    private void Crear()
    {
        if (ponerPixelArt)
        {
            AjustarPixelArt(spriteBarra);
            AjustarPixelArt(spriteSol);
            AjustarPixelArt(spriteLuna);
            AjustarPixelArt(spriteMarcador);
            AjustarPixelArt(spriteMarcadorNoche);
        }

        Canvas canvas = canvasDestino != null ? canvasDestino.rootCanvas : BuscarOCrearCanvas();

        // Contenedor general (arriba al centro de la pantalla)
        var contenedor = CrearUI("BarraDiaNoche", canvas.transform);
        contenedor.anchorMin = contenedor.anchorMax = new Vector2(0.5f, 1f);
        contenedor.pivot = new Vector2(0.5f, 1f);
        contenedor.anchoredPosition = new Vector2(0f, -distanciaDesdeArriba);
        contenedor.sizeDelta = new Vector2(tamBarra.x + tamSol + tamLuna, Mathf.Max(tamSol, tamLuna, tamBarra.y));

        // Barra (en el centro del contenedor)
        var barra = CrearImagen("Barra", contenedor, spriteBarra, tamBarra);
        barra.anchorMin = barra.anchorMax = new Vector2(0.5f, 0.5f);
        barra.anchoredPosition = Vector2.zero;

        Sprite spriteDia = spriteMarcador != null ? spriteMarcador : spriteSol;
        Sprite spriteNoche = spriteMarcadorNoche != null ? spriteMarcadorNoche : spriteLuna;
        RectTransform marcador;

        if (moverSolGrande)
        {
            // El sol grande es el que avanza (hijo de la barra; pasa por detrás de la luna)
            marcador = CrearImagen("Sol", barra, spriteSol, new Vector2(tamSol, tamSol));
        }
        else
        {
            // Solcito pequeño que avanza + sol grande fijo a la izquierda
            marcador = CrearImagen("Marcador", barra, spriteDia, new Vector2(tamMarcador, tamMarcador));
            var sol = CrearImagen("Sol", contenedor, spriteSol, new Vector2(tamSol, tamSol));
            sol.anchorMin = sol.anchorMax = new Vector2(0.5f, 0.5f);
            sol.anchoredPosition = new Vector2(-tamBarra.x * 0.5f, 0f);
        }
        marcador.anchorMin = marcador.anchorMax = new Vector2(0f, 0.5f);
        marcador.anchoredPosition = Vector2.zero;

        var luna = CrearImagen("Luna", contenedor, spriteLuna, new Vector2(tamLuna, tamLuna));
        luna.anchorMin = luna.anchorMax = new Vector2(0.5f, 0.5f);
        luna.anchoredPosition = new Vector2(tamBarra.x * 0.5f, 0f);

        // Script que mueve el marcador, ya conectado
        // (se busca por nombre para que este archivo compile aunque falte BarraDiaNoche.cs)
        System.Type tipoBarra = BuscarTipo("BarraDiaNoche");
        if (tipoBarra != null)
        {
            Component script = Undo.AddComponent(barra.gameObject, tipoBarra);
            var so = new SerializedObject(script);
            AsignarRef(so, "barra", barra);
            AsignarRef(so, "marcador", marcador);
            AsignarRef(so, "imagenMarcador", marcador.GetComponent<Image>());
            AsignarRef(so, "lunaFinal", luna);
            if (moverSolGrande)
            {
                SetFloat(so, "margenIzquierdo", 0f);
                SetFloat(so, "margenDerecho", margenDerechoSol);
                SetFloat(so, "alturaFlotar", 0f);
            }
            else if (cambiarALuna)
            {
                AsignarRef(so, "spriteDia", spriteDia);
                AsignarRef(so, "spriteNoche", spriteNoche);
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }
        else
        {
            Debug.LogWarning("La barra se creó, pero no encontré el script BarraDiaNoche.cs en el proyecto. " +
                             "Agrégalo (fuera de la carpeta Editor) y ponlo en el objeto \"Barra\" para que el sol se mueva.");
        }

        Undo.RegisterCreatedObjectUndo(contenedor.gameObject, "Crear Barra Día-Noche");
        Selection.activeGameObject = contenedor.gameObject;
        EditorGUIUtility.PingObject(contenedor.gameObject);
        Debug.Log("Barra Día-Noche creada en el Canvas \"" + canvas.name + "\".");
    }

    // ---------- Ayudantes ----------

    private static System.Type BuscarTipo(string nombre)
    {
        foreach (var asm in System.AppDomain.CurrentDomain.GetAssemblies())
        {
            var t = asm.GetType(nombre);
            if (t != null && typeof(Component).IsAssignableFrom(t)) return t;
        }
        return null;
    }

    private static void SetFloat(SerializedObject so, string campo, float valor)
    {
        var prop = so.FindProperty(campo);
        if (prop != null) prop.floatValue = valor;
    }

    private static void AsignarRef(SerializedObject so, string campo, Object valor)
    {
        var prop = so.FindProperty(campo);
        if (prop != null) prop.objectReferenceValue = valor;
    }

    // Cuenta solo los Canvas principales (no los que están dentro de otro Canvas).
    private static int ContarCanvasRaiz()
    {
#if UNITY_2023_1_OR_NEWER
        Canvas[] todos = Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None);
#else
        Canvas[] todos = Object.FindObjectsOfType<Canvas>();
#endif
        int n = 0;
        foreach (var c in todos)
            if (c.isRootCanvas) n++;
        return n;
    }

    private static Canvas BuscarOCrearCanvas()
    {
#if UNITY_2023_1_OR_NEWER
        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
#else
        Canvas canvas = Object.FindObjectOfType<Canvas>();
#endif
        if (canvas != null) return canvas;

        var go = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        var scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        Undo.RegisterCreatedObjectUndo(go, "Crear Canvas");
        return canvas;
    }

    private static RectTransform CrearUI(string nombre, Transform padre)
    {
        var go = new GameObject(nombre, typeof(RectTransform));
        go.layer = LayerMask.NameToLayer("UI");
        go.transform.SetParent(padre, false);
        return go.GetComponent<RectTransform>();
    }

    private static RectTransform CrearImagen(string nombre, Transform padre, Sprite sprite, Vector2 tam)
    {
        var rt = CrearUI(nombre, padre);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.preserveAspect = true;
        img.raycastTarget = false;
        rt.sizeDelta = tam;
        return rt;
    }

    private static void AjustarPixelArt(Sprite sprite)
    {
        if (sprite == null) return;
        string ruta = AssetDatabase.GetAssetPath(sprite);
        var importer = AssetImporter.GetAtPath(ruta) as TextureImporter;
        if (importer == null) return;

        bool cambio = false;
        if (importer.filterMode != FilterMode.Point) { importer.filterMode = FilterMode.Point; cambio = true; }
        if (importer.textureCompression != TextureImporterCompression.Uncompressed)
        { importer.textureCompression = TextureImporterCompression.Uncompressed; cambio = true; }
        if (importer.mipmapEnabled) { importer.mipmapEnabled = false; cambio = true; }

        if (cambio) importer.SaveAndReimport();
    }
}
#endif
