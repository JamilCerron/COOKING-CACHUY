using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SelectorModoInicio : MonoBehaviour
{
    private Canvas canvas;

    private void Awake()
    {
        GameObject go = new GameObject("SelectorModoCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        go.transform.SetParent(transform, false);
        canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000;
        CanvasScaler escalador = go.GetComponent<CanvasScaler>();
        escalador.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escalador.referenceResolution = new Vector2(1920f, 1080f);

        GameObject fondo = CrearPanel("Fondo", go.transform, new Color(0f, 0f, 0f, 0.7f), Vector2.zero, new Vector2(2400f, 1400f));
        GameObject panel = CrearPanel("Panel", fondo.transform, new Color(0.15f, 0.1f, 0.08f), Vector2.zero, new Vector2(900f, 640f));
        CrearTexto("Titulo", panel.transform, "¿Cómo quieres empezar?", new Vector2(0f, 220f), new Vector2(800f, 120f), 56);
        CrearBoton(panel.transform, "Jugar tutorial", new Vector2(0f, 50f), () => Elegir(false));
        CrearBoton(panel.transform, "Saltar tutorial", new Vector2(0f, -80f), () => Elegir(true));
        CrearBoton(panel.transform, "Volver", new Vector2(0f, -210f), () => Ocultar());

        canvas.gameObject.SetActive(false);
    }

    public void Mostrar()
    {
        canvas.gameObject.SetActive(true);
    }

    private void Ocultar()
    {
        canvas.gameObject.SetActive(false);
    }

    private void Elegir(bool saltar)
    {
        Ocultar();
        if (saltar && TutorialManager.Instancia != null)
            TutorialManager.Instancia.MarcarComoCompletado();
        GameManager.Instancia.IniciarNuevaPartida();
    }

    private static GameObject CrearPanel(string nombre, Transform padre, Color color, Vector2 posicion, Vector2 tamano)
    {
        GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(padre, false);
        RectTransform rt = (RectTransform)go.transform;
        rt.anchoredPosition = posicion;
        rt.sizeDelta = tamano;
        go.GetComponent<Image>().color = color;
        return go;
    }

    private static GameObject CrearTexto(string nombre, Transform padre, string texto, Vector2 posicion, Vector2 tamano, float tamanoFuente)
    {
        GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(padre, false);
        RectTransform rt = (RectTransform)go.transform;
        rt.anchoredPosition = posicion;
        rt.sizeDelta = tamano;
        TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.text = texto;
        tmp.fontSize = tamanoFuente;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        return go;
    }

    private static void CrearBoton(Transform padre, string texto, Vector2 posicion, System.Action accion)
    {
        GameObject go = CrearPanel(texto, padre, new Color(1f, 0.85f, 0.4f), posicion, new Vector2(560f, 110f));
        go.AddComponent<Button>().onClick.AddListener(() => accion());
        GameObject etiqueta = CrearTexto("Texto", go.transform, texto, Vector2.zero, new Vector2(560f, 110f), 44);
        etiqueta.GetComponent<TextMeshProUGUI>().color = Color.black;
    }
}
