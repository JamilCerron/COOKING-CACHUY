using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[InitializeOnLoad]
public static class ConstructorCreditosPlaceholder
{
    private const string EscenaObjetivo = "GameplayScene";
    private const string NombrePanel = "Panel_Créditos";
    private const string NombreBotonPlantilla = "Button_MenuPrincipal";
    private const string NombrePaginaRestaurante = "Pagina_Restaurante";
    private const string NombrePaginaContacto = "Pagina_Contacto";
    private const string NombreNavegacion = "Navegacion_Creditos";
    private const string SpriteVentanaCreditos = "ventana_creditos";

    private const string RutaUI = "Assets/Sprites/UI/NUevos/Creditos/";
    private const string RutaRestaurante = "Assets/Sprites/Restaurante/";
    private const string RutaFuente = "Assets/Fuentes/pixel.asset";

    private const float AnchoVentana = 576f;
    private const float AltoVentana = 591f;
    private static readonly Color ColorTexto = new Color32(76, 27, 2, 255);

    static ConstructorCreditosPlaceholder()
    {
        EditorApplication.delayCall += RevisarEscenas;
        EditorSceneManager.sceneOpened += (escena, modo) => EditorApplication.delayCall += RevisarEscenas;
    }

    private static void RevisarEscenas()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            return;

        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            EditorApplication.delayCall += RevisarEscenas;
            return;
        }

        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            Scene escena = SceneManager.GetSceneAt(i);

            if (!escena.isLoaded || escena.name != EscenaObjetivo)
                continue;

            Transform panel = BuscarPanel(escena);

            if (panel == null || panel.GetComponent<CarruselCreditos>() != null)
                continue;

            if (Construir(panel))
            {
                EditorSceneManager.MarkSceneDirty(escena);
                EditorSceneManager.SaveScene(escena);
                Debug.Log("Créditos: páginas de restaurante y contacto armadas en " + escena.name + ".");
            }
        }
    }

    [MenuItem("Tools/Cooking Cachuy/Créditos/Reconstruir páginas")]
    private static void Reconstruir()
    {
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            Scene escena = SceneManager.GetSceneAt(i);
            Transform panel = escena.isLoaded ? BuscarPanel(escena) : null;

            if (panel == null)
                continue;

            foreach (string nombre in new[] { NombrePaginaRestaurante, NombrePaginaContacto, NombreNavegacion })
            {
                Transform viejo = BuscarHijo(panel, nombre);

                if (viejo != null)
                    Object.DestroyImmediate(viejo.gameObject);
            }

            CarruselCreditos carrusel = panel.GetComponent<CarruselCreditos>();

            if (carrusel != null)
                Object.DestroyImmediate(carrusel);

            Image ventana = BuscarVentanaCreditos(panel);

            if (ventana != null)
                ventana.gameObject.SetActive(true);

            if (Construir(panel))
            {
                EditorSceneManager.MarkSceneDirty(escena);
                Debug.Log("Créditos reconstruidos en " + escena.name + ". Guarda la escena.");
            }

            return;
        }

        Debug.LogWarning("Abre la escena que tiene " + NombrePanel + " y vuelve a intentarlo.");
    }

    private static bool Construir(Transform panel)
    {
        Image ventanaCreditos = BuscarVentanaCreditos(panel);
        Transform plantillaBoton = BuscarHijo(panel, NombreBotonPlantilla);

        if (ventanaCreditos == null || plantillaBoton == null || plantillaBoton.GetComponent<Button>() == null)
        {
            Debug.LogWarning("Créditos: no encontré la ventana de créditos o " + NombreBotonPlantilla + " dentro de " + NombrePanel + ".");
            return false;
        }

        Sprite ventanaRestaurante = CargarSprite(RutaUI + "ventana_restaurante.png");
        Sprite ventanaContacto = CargarSprite(RutaUI + "ventana_contacto.png");
        Sprite foto = CargarSprite(RutaRestaurante + "restaurante_fachada_pixel.png");
        Sprite mapa = CargarSprite(RutaRestaurante + "restaurante_mapa.png");
        Sprite[] flechaIzquierda = CargarEstados("flecha_izquierda");
        Sprite[] flechaDerecha = CargarEstados("flecha_derecha");
        Sprite[] llamar = CargarEstados("btn_llamar");

        if (ventanaRestaurante == null || ventanaContacto == null || foto == null || mapa == null
            || flechaIzquierda == null || flechaDerecha == null || llamar == null)
        {
            Debug.LogWarning("Créditos: faltan sprites en " + RutaUI + " o " + RutaRestaurante + ". No se armó nada.");
            return false;
        }

        TMP_FontAsset fuente = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(RutaFuente);

        if (fuente == null)
            fuente = TMP_Settings.defaultFontAsset;

        Transform contenedor = ventanaCreditos.transform.parent;
        RectTransform rectVentana = (RectTransform)ventanaCreditos.transform;

        GameObject paginaRestaurante = CrearPagina(contenedor, NombrePaginaRestaurante, ventanaCreditos, ventanaRestaurante, out RectTransform contenidoRestaurante);
        CrearImagen(contenidoRestaurante, "Foto_Restaurante", foto, 138, 86, 438, 286);
        CrearTexto(contenidoRestaurante, fuente, "Texto_Nombre", "Nombre del restaurante", 40, TextAlignmentOptions.Center, 40, 292, 536, 340);
        CrearTexto(contenidoRestaurante, fuente, "Texto_Historia", "Aquí irá la historia del restaurante.\n(Texto pendiente)", 30, TextAlignmentOptions.Top, 60, 384, 516, 548);

        GameObject paginaContacto = CrearPagina(contenedor, NombrePaginaContacto, ventanaCreditos, ventanaContacto, out RectTransform contenidoContacto);
        CrearImagen(contenidoContacto, "Mapa", mapa, 108, 80, 468, 290);
        CrearTexto(contenidoContacto, fuente, "Texto_Direccion", "Dirección pendiente", 32, TextAlignmentOptions.Center, 40, 350, 536, 396);
        CrearTexto(contenidoContacto, fuente, "Texto_Telefono", "900 907 422", 36, TextAlignmentOptions.Center, 40, 436, 536, 476);
        Button botonLlamar = ClonarBoton(plantillaBoton, contenidoContacto, "Boton_Llamar", llamar);
        Colocar((RectTransform)botonLlamar.transform, 182, 488, 394, 532);
        botonLlamar.gameObject.AddComponent<BotonLlamar>();

        RectTransform navegacion = CrearRect(contenedor, NombreNavegacion);
        AjustarAVentana(navegacion, rectVentana);

        Button anterior = ClonarBoton(plantillaBoton, navegacion, "Boton_Anterior", flechaIzquierda);
        Button siguiente = ClonarBoton(plantillaBoton, navegacion, "Boton_Siguiente", flechaDerecha);
        UbicarFlecha((RectTransform)anterior.transform, 0f, -75f);
        UbicarFlecha((RectTransform)siguiente.transform, 1f, 75f);

        paginaRestaurante.SetActive(false);
        paginaContacto.SetActive(false);

        CarruselCreditos carrusel = panel.gameObject.AddComponent<CarruselCreditos>();
        var serializado = new SerializedObject(carrusel);
        SerializedProperty paginas = serializado.FindProperty("paginas");
        GameObject[] lista = { ventanaCreditos.gameObject, paginaRestaurante, paginaContacto };
        paginas.arraySize = lista.Length;

        for (int i = 0; i < lista.Length; i++)
            paginas.GetArrayElementAtIndex(i).objectReferenceValue = lista[i];

        serializado.FindProperty("botonAnterior").objectReferenceValue = anterior;
        serializado.FindProperty("botonSiguiente").objectReferenceValue = siguiente;
        serializado.ApplyModifiedPropertiesWithoutUndo();

        return true;
    }

    private static Transform BuscarPanel(Scene escena)
    {
        return escena.GetRootGameObjects()
            .SelectMany(raiz => raiz.GetComponentsInChildren<Transform>(true))
            .FirstOrDefault(t => t.name == NombrePanel);
    }

    private static Transform BuscarHijo(Transform raiz, string nombre)
    {
        return raiz.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == nombre);
    }

    private static Image BuscarVentanaCreditos(Transform panel)
    {
        return panel.GetComponentsInChildren<Image>(true)
            .FirstOrDefault(img => img.sprite != null && img.sprite.texture != null && img.sprite.texture.name == SpriteVentanaCreditos);
    }

    private static Sprite CargarSprite(string ruta)
    {
        return AssetDatabase.LoadAssetAtPath<Sprite>(ruta);
    }

    private static Sprite[] CargarEstados(string nombre)
    {
        Sprite[] estados =
        {
            CargarSprite(RutaUI + nombre + "_normal.png"),
            CargarSprite(RutaUI + nombre + "_hover.png"),
            CargarSprite(RutaUI + nombre + "_presionado.png")
        };

        return estados.Any(s => s == null) ? null : estados;
    }

    private static RectTransform CrearRect(Transform padre, string nombre)
    {
        var go = new GameObject(nombre, typeof(RectTransform));
        go.layer = padre.gameObject.layer;
        go.transform.SetParent(padre, false);
        return (RectTransform)go.transform;
    }

    private static GameObject CrearPagina(Transform contenedor, string nombre, Image ventanaCreditos, Sprite spriteVentana, out RectTransform contenido)
    {
        RectTransform pagina = CrearRect(contenedor, nombre);
        pagina.anchorMin = Vector2.zero;
        pagina.anchorMax = Vector2.one;
        pagina.offsetMin = Vector2.zero;
        pagina.offsetMax = Vector2.zero;
        pagina.SetSiblingIndex(ventanaCreditos.transform.GetSiblingIndex() + 1);

        GameObject ventana = Object.Instantiate(ventanaCreditos.gameObject, pagina);
        ventana.name = "Ventana";
        ventana.SetActive(true);
        ventana.GetComponent<Image>().sprite = spriteVentana;

        for (int i = ventana.transform.childCount - 1; i >= 0; i--)
            Object.DestroyImmediate(ventana.transform.GetChild(i).gameObject);

        contenido = CrearRect(pagina, "Contenido");
        AjustarAVentana(contenido, (RectTransform)ventanaCreditos.transform);

        return pagina.gameObject;
    }

    private static void AjustarAVentana(RectTransform destino, RectTransform ventana)
    {
        Vector2 centro = (ventana.anchorMin + ventana.anchorMax) * 0.5f;
        Vector2 escala = ventana.localScale;
        Vector2 mitad = Vector2.Scale((ventana.anchorMax - ventana.anchorMin) * 0.5f, escala);

        destino.anchorMin = centro - mitad;
        destino.anchorMax = centro + mitad;
        destino.pivot = new Vector2(0.5f, 0.5f);
        destino.sizeDelta = Vector2.Scale(ventana.sizeDelta, escala);
        destino.anchoredPosition = ventana.anchoredPosition;
        destino.localScale = Vector3.one;
    }

    private static void Colocar(RectTransform rt, float x0, float y0, float x1, float y1)
    {
        rt.anchorMin = new Vector2(x0 / AnchoVentana, 1f - y1 / AltoVentana);
        rt.anchorMax = new Vector2(x1 / AnchoVentana, 1f - y0 / AltoVentana);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        rt.localScale = Vector3.one;
    }

    private static void CrearImagen(RectTransform padre, string nombre, Sprite sprite, float x0, float y0, float x1, float y1)
    {
        RectTransform rt = CrearRect(padre, nombre);
        Colocar(rt, x0, y0, x1, y1);

        Image imagen = rt.gameObject.AddComponent<Image>();
        imagen.sprite = sprite;
        imagen.preserveAspect = true;
        imagen.raycastTarget = false;
    }

    private static void CrearTexto(RectTransform padre, TMP_FontAsset fuente, string nombre, string texto, float tamano,
        TextAlignmentOptions alineacion, float x0, float y0, float x1, float y1)
    {
        RectTransform rt = CrearRect(padre, nombre);
        Colocar(rt, x0, y0, x1, y1);

        TextMeshProUGUI tmp = rt.gameObject.AddComponent<TextMeshProUGUI>();

        if (fuente != null)
            tmp.font = fuente;

        tmp.text = texto;
        tmp.color = ColorTexto;
        tmp.alignment = alineacion;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        tmp.enableAutoSizing = true;
        tmp.fontSizeMin = 16;
        tmp.fontSizeMax = tamano;
        tmp.fontSize = tamano;
        tmp.raycastTarget = false;
    }

    private static Button ClonarBoton(Transform plantilla, Transform padre, string nombre, Sprite[] estados)
    {
        GameObject go = Object.Instantiate(plantilla.gameObject, padre);
        go.name = nombre;
        go.SetActive(true);

        for (int i = go.transform.childCount - 1; i >= 0; i--)
            Object.DestroyImmediate(go.transform.GetChild(i).gameObject);

        Button boton = go.GetComponent<Button>();

        for (int i = boton.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
        {
            if (boton.onClick.GetPersistentMethodName(i) != "ReproducirSFX_UI")
                UnityEventTools.RemovePersistentListener(boton.onClick, i);
        }

        Image imagen = go.GetComponent<Image>();
        imagen.sprite = estados[0];
        imagen.preserveAspect = true;
        boton.targetGraphic = imagen;
        boton.transition = Selectable.Transition.SpriteSwap;
        boton.spriteState = new SpriteState
        {
            highlightedSprite = estados[1],
            pressedSprite = estados[2],
            selectedSprite = estados[0],
            disabledSprite = estados[0]
        };

        return boton;
    }

    private static void UbicarFlecha(RectTransform rt, float anclaX, float x)
    {
        rt.anchorMin = rt.anchorMax = new Vector2(anclaX, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.localScale = Vector3.one;
        rt.sizeDelta = new Vector2(96f, 96f);
        rt.anchoredPosition = new Vector2(x, 0f);
    }
}
