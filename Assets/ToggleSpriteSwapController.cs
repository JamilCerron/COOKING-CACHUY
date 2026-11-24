using UnityEngine;
using UnityEngine.UI;

public class ToggleSpriteSwapController : MonoBehaviour
{
    [SerializeField] private Toggle toggle;

    [Header("Sprites ON")]
    [SerializeField] private Sprite normalOn;
    [SerializeField] private Sprite hoverOn;
    [SerializeField] private Sprite presionadoOn;

    [Header("Sprites OFF")]
    [SerializeField] private Sprite normalOff;
    [SerializeField] private Sprite hoverOff;
    [SerializeField] private Sprite presionadoOff;

    private void Awake()
    {
        if (toggle == null) toggle = GetComponent<Toggle>();
    }

    private void Start()
    {
        toggle.transition = Selectable.Transition.SpriteSwap;
        toggle.onValueChanged.AddListener(CambiarSprites);
        CambiarSprites(toggle.isOn);
    }

    private void OnDestroy()
    {
        if (toggle != null)
            toggle.onValueChanged.RemoveListener(CambiarSprites);
    }

    private void CambiarSprites(bool activado)
    {
        if (toggle.targetGraphic is Image img)
            img.sprite = activado ? normalOn : normalOff;

        SpriteState estado = toggle.spriteState;
        estado.highlightedSprite = activado ? hoverOn : hoverOff;
        estado.pressedSprite = activado ? presionadoOn : presionadoOff;
        estado.selectedSprite = activado ? normalOn : normalOff;
        toggle.spriteState = estado;
    }
    public void EstablecerEstado(bool activo)
    {
        toggle.SetIsOnWithoutNotify(activo);
        CambiarSprites(activo);
    }
}