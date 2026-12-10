using UnityEngine;
using UnityEngine.UI;

public class EstadoVisualBoton : MonoBehaviour
{
    [SerializeField] private Image imagenBoton;
    [SerializeField] private Color colorOscuro = new Color(0.6f, 0.6f, 0.6f);

    [Header("Sprites encendido")]
    [SerializeField] private Sprite normalOn;
    [SerializeField] private Sprite hoverOn;
    [SerializeField] private Sprite presionadoOn;

    [Header("Sprites apagado")]
    [SerializeField] private Sprite normalOff;
    [SerializeField] private Sprite hoverOff;
    [SerializeField] private Sprite presionadoOff;

    private Color colorOriginal;
    private bool colorCapturado;
    private bool activoActual = true;

    private void Start()
    {
        EstablecerActivo(activoActual);
    }

    public void EstablecerActivo(bool activo)
    {
        activoActual = activo;
        if (imagenBoton == null)
            imagenBoton = GetComponent<Image>();
        if (imagenBoton == null)
            return;

        if (!colorCapturado)
        {
            colorOriginal = imagenBoton.color;
            colorCapturado = true;
        }

        Sprite normal = activo ? normalOn : normalOff;
        if (normal == null)
        {
            imagenBoton.color = activo ? colorOriginal : colorOscuro;
            return;
        }

        imagenBoton.color = colorOriginal;
        imagenBoton.sprite = normal;
        imagenBoton.preserveAspect = true;

        Button boton = GetComponent<Button>();
        if (boton == null)
            return;
        boton.transition = Selectable.Transition.SpriteSwap;
        SpriteState estado = boton.spriteState;
        Sprite hover = activo ? hoverOn : hoverOff;
        Sprite presionado = activo ? presionadoOn : presionadoOff;
        estado.highlightedSprite = hover != null ? hover : normal;
        estado.pressedSprite = presionado != null ? presionado : normal;
        estado.selectedSprite = normal;
        estado.disabledSprite = normal;
        boton.spriteState = estado;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (normalOn != null && normalOff != null)
            return;

        string nombre = gameObject.name.ToLowerInvariant();
        string prefijo = nombre.Contains("music") ? "toggle_musica_" : (nombre.Contains("sfx") || nombre.Contains("sonido") ? "toggle_sonido_" : null);
        if (prefijo == null)
            return;

        bool cambio = false;
        foreach (Object o in UnityEditor.AssetDatabase.LoadAllAssetsAtPath("Assets/Sprites/UI/NUevos/botones_hud_sheet.png"))
        {
            if (!(o is Sprite sp) || !sp.name.StartsWith(prefijo))
                continue;
            string resto = sp.name.Substring(prefijo.Length);
            switch (resto)
            {
                case "on_normal": if (normalOn == null) { normalOn = sp; cambio = true; } break;
                case "on_hover": if (hoverOn == null) { hoverOn = sp; cambio = true; } break;
                case "on_presionado": if (presionadoOn == null) { presionadoOn = sp; cambio = true; } break;
                case "off_normal": if (normalOff == null) { normalOff = sp; cambio = true; } break;
                case "off_hover": if (hoverOff == null) { hoverOff = sp; cambio = true; } break;
                case "off_presionado": if (presionadoOff == null) { presionadoOff = sp; cambio = true; } break;
            }
        }
        if (cambio)
            UnityEditor.EditorUtility.SetDirty(this);
    }
#endif
}
