using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SelectorModoInicio : MonoBehaviour
{
    private Canvas canvas;
    private readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();

    private void Awake()
    {
        foreach (Sprite sprite in Resources.LoadAll<Sprite>("Tutorial/botones_tutorial_sheet"))
            sprites[sprite.name] = sprite;

        GameObject go = new GameObject("SelectorModoCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        go.transform.SetParent(transform, false);
        canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000;
        CanvasScaler escalador = go.GetComponent<CanvasScaler>();
        escalador.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escalador.referenceResolution = new Vector2(1920f, 1080f);
        escalador.matchWidthOrHeight = 0.5f;

        GameObject fondo = CrearImagen("Fondo", go.transform, null, new Color(0f, 0f, 0f, 0.6f));
        RectTransform frt = (RectTransform)fondo.transform;
        frt.anchorMin = Vector2.zero;
        frt.anchorMax = Vector2.one;
        frt.offsetMin = Vector2.zero;
        frt.offsetMax = Vector2.zero;

        Sprite spritePanel = Resources.Load<Sprite>("Tutorial/panel_empezar");
        GameObject panel = CrearImagen("Panel", fondo.transform, spritePanel, spritePanel != null ? Color.white : new Color(0.55f, 0.38f, 0.24f));
        ((RectTransform)panel.transform).sizeDelta = new Vector2(540f, 654f) * 0.85f;

        CrearBoton(panel.transform, "jugar_tutorial", "Jugar tutorial", new Vector2(0f, 80f), () => Elegir(false));
        CrearBoton(panel.transform, "saltar_tutorial", "Saltar tutorial", new Vector2(0f, -15f), () => Elegir(true));
        CrearBoton(panel.transform, "menu", "Menu", new Vector2(0f, -110f), Ocultar);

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
        if (TutorialManager.Instancia != null)
        {
            if (saltar)
                TutorialManager.Instancia.MarcarComoCompletado();
            else
                TutorialManager.Instancia.MarcarComoPendiente();
        }
        GameManager.Instancia.IniciarConModoElegido();
    }

    private static GameObject CrearImagen(string nombre, Transform padre, Sprite sprite, Color color)
    {
        GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(padre, false);
        Image imagen = go.GetComponent<Image>();
        imagen.sprite = sprite;
        imagen.color = color;
        return go;
    }

    private void CrearBoton(Transform padre, string clave, string textoRespaldo, Vector2 posicion, System.Action accion)
    {
        sprites.TryGetValue("btn_" + clave + "_normal", out Sprite normal);
        sprites.TryGetValue("btn_" + clave + "_hover", out Sprite hover);
        sprites.TryGetValue("btn_" + clave + "_presionado", out Sprite presionado);

        GameObject go = CrearImagen(clave, padre, normal, normal != null ? Color.white : new Color(1f, 0.85f, 0.4f));
        RectTransform rt = (RectTransform)go.transform;
        rt.anchoredPosition = posicion;
        rt.sizeDelta = normal != null ? normal.rect.size * 2.4f : new Vector2(340f, 60f);

        Button boton = go.AddComponent<Button>();
        boton.onClick.AddListener(() => accion());
        if (normal != null)
        {
            boton.transition = Selectable.Transition.SpriteSwap;
            SpriteState estado = new SpriteState
            {
                highlightedSprite = hover,
                selectedSprite = normal,
                pressedSprite = presionado
            };
            boton.spriteState = estado;
            return;
        }

        GameObject etiqueta = new GameObject("Texto", typeof(RectTransform), typeof(TextMeshProUGUI));
        etiqueta.transform.SetParent(go.transform, false);
        RectTransform ert = (RectTransform)etiqueta.transform;
        ert.anchorMin = Vector2.zero;
        ert.anchorMax = Vector2.one;
        ert.offsetMin = Vector2.zero;
        ert.offsetMax = Vector2.zero;
        TextMeshProUGUI texto = etiqueta.GetComponent<TextMeshProUGUI>();
        texto.text = textoRespaldo;
        texto.fontSize = 30;
        texto.alignment = TextAlignmentOptions.Center;
        texto.color = Color.black;
    }
}
