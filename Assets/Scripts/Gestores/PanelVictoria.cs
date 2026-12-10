using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PanelVictoria : MonoBehaviour
{
    [Header("Textos")]
    public string titulo = "¡GANASTE!";
    [TextArea] public string mensaje = "¡Completaste todos los días!\nCooking Cachuy es el mejor restaurante del barrio.";

    [Header("Colores")]
    public Color colorTitulo = new Color32(255, 236, 196, 255);
    public Color colorMensaje = new Color32(255, 236, 196, 255);
    public Color colorBanda = new Color32(168, 100, 62, 255);
    public Color colorBloqueo = new Color(0f, 0f, 0f, 0.56f);

    [Header("Tamaños")]
    public float tamanoTitulo = 44f;
    public float tamanoMensaje = 34f;
    public float posicionBoton = -260f;

    static bool suscrito;

    const string NombrePanelPausa = "Panel_Pausa (Nuevo)";
    const string NombreFondoPausa = "fondo";
    const string NombreBotonMenu = "Button_menu";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Iniciar()
    {
        if (!suscrito)
        {
            suscrito = true;
            SceneManager.sceneLoaded += (escena, modo) => Asegurar();
        }
        Asegurar();
    }

    static void Asegurar()
    {
        NavegadorDePaneles navegador = FindFirstObjectByType<NavegadorDePaneles>(FindObjectsInactive.Include);
        if (navegador == null || navegador.TienePanel(NavegadorDePaneles.TipoPanel.Victoria)) return;

        RectTransform pausa = BuscarPausa();
        if (pausa == null || pausa.parent == null) return;

        GameObject go = CrearEn(pausa);
        navegador.RegistrarPanel(NavegadorDePaneles.TipoPanel.Victoria, go);
    }

    public static RectTransform BuscarPausa()
    {
        foreach (RectTransform rt in FindObjectsByType<RectTransform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (rt.name == NombrePanelPausa) return rt;
        return null;
    }

    public static GameObject CrearEn(RectTransform pausa)
    {
        GameObject go = new GameObject("Panel_Victoria", typeof(RectTransform));
        go.layer = pausa.gameObject.layer;
        RectTransform raiz = (RectTransform)go.transform;
        raiz.SetParent(pausa.parent, false);
        raiz.SetSiblingIndex(pausa.GetSiblingIndex() + 1);
        raiz.anchorMin = Vector2.zero;
        raiz.anchorMax = Vector2.one;
        raiz.sizeDelta = Vector2.zero;
        raiz.anchoredPosition = Vector2.zero;

        PanelVictoria panel = go.AddComponent<PanelVictoria>();
        panel.Construir(pausa);
        return go;
    }

    void Construir(RectTransform pausa)
    {
        RectTransform raiz = (RectTransform)transform;

        Image bloqueo = NuevoRect("Bloqueo", raiz).gameObject.AddComponent<Image>();
        Estirar(bloqueo.rectTransform);
        bloqueo.color = colorBloqueo;

        Transform fondoPausa = pausa.Find(NombreFondoPausa);
        RectTransform fondo = null;
        if (fondoPausa != null)
        {
            fondo = (RectTransform)Instantiate(fondoPausa.gameObject, raiz, false).transform;
            fondo.name = "Fondo";
            fondo.gameObject.SetActive(true);

            RectTransform banda = NuevoRect("Banda", fondo);
            banda.anchorMin = new Vector2(190f / 540f, 1f - 64f / 654f);
            banda.anchorMax = new Vector2(350f / 540f, 1f - 22f / 654f);
            banda.sizeDelta = Vector2.zero;
            banda.anchoredPosition = Vector2.zero;
            Image imgBanda = banda.gameObject.AddComponent<Image>();
            imgBanda.color = colorBanda;
            imgBanda.raycastTarget = false;
        }

        TMP_FontAsset fuente = BuscarFuente();

        TextMeshProUGUI txtTitulo = CrearTexto("Titulo", raiz, titulo, tamanoTitulo, colorTitulo, fuente);
        TextMeshProUGUI txtMensaje = CrearTexto("Mensaje", raiz, mensaje, tamanoMensaje, colorMensaje, fuente);

        if (fondo != null)
        {
            Rect r = fondo.rect;
            Vector2 escala = fondo.localScale;
            Vector2 centro = fondo.anchoredPosition + new Vector2((0.5f - fondo.pivot.x) * r.width * escala.x, (0.5f - fondo.pivot.y) * r.height * escala.y);
            float ancho = r.width * escala.x;
            float alto = r.height * escala.y;
            float arriba = centro.y + alto * 0.5f;

            txtTitulo.rectTransform.sizeDelta = new Vector2(ancho * (160f / 540f) * 1.4f, alto * (42f / 654f));
            txtTitulo.rectTransform.anchoredPosition = new Vector2(centro.x, arriba - alto * (43f / 654f));

            txtMensaje.rectTransform.sizeDelta = new Vector2(ancho * 0.78f, alto * 0.45f);
            txtMensaje.rectTransform.anchoredPosition = new Vector2(centro.x, centro.y + alto * 0.12f);
        }
        else
        {
            txtTitulo.rectTransform.sizeDelta = new Vector2(600f, 80f);
            txtTitulo.rectTransform.anchoredPosition = new Vector2(0f, 300f);
            txtMensaje.rectTransform.sizeDelta = new Vector2(650f, 400f);
            txtMensaje.rectTransform.anchoredPosition = new Vector2(0f, 60f);
        }

        Transform botonPausa = pausa.Find(NombreBotonMenu);
        if (botonPausa != null)
        {
            RectTransform boton = (RectTransform)Instantiate(botonPausa.gameObject, raiz, false).transform;
            boton.name = "Button_Menu";
            boton.gameObject.SetActive(true);
            boton.anchoredPosition = new Vector2(0f, posicionBoton);
            Button b = boton.GetComponent<Button>();
            if (b != null) b.interactable = true;
        }
    }

    static TMP_FontAsset BuscarFuente()
    {
        string[] preferidas = { "pixel", "press", "determination" };
        TextMeshProUGUI[] textos = FindObjectsByType<TextMeshProUGUI>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (string clave in preferidas)
            foreach (TextMeshProUGUI t in textos)
                if (t.font != null && t.font.name.ToLowerInvariant().Contains(clave)) return t.font;
        foreach (TextMeshProUGUI t in textos)
            if (t.font != null) return t.font;
        return TMP_Settings.defaultFontAsset;
    }

    static TextMeshProUGUI CrearTexto(string nombre, RectTransform padre, string texto, float tamano, Color color, TMP_FontAsset fuente)
    {
        RectTransform rt = NuevoRect(nombre, padre);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        TextMeshProUGUI tmp = rt.gameObject.AddComponent<TextMeshProUGUI>();
        if (fuente != null) tmp.font = fuente;
        tmp.text = texto;
        tmp.fontSize = tamano;
        tmp.enableAutoSizing = true;
        tmp.fontSizeMin = 14f;
        tmp.fontSizeMax = tamano;
        tmp.color = color;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.raycastTarget = false;
        return tmp;
    }

    static RectTransform NuevoRect(string nombre, Transform padre)
    {
        GameObject go = new GameObject(nombre, typeof(RectTransform));
        go.layer = padre.gameObject.layer;
        RectTransform rt = (RectTransform)go.transform;
        rt.SetParent(padre, false);
        rt.localScale = Vector3.one;
        return rt;
    }

    static void Estirar(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.sizeDelta = Vector2.zero;
        rt.anchoredPosition = Vector2.zero;
    }
}
