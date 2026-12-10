using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;

public class AnimacionAparicionIngrediente : MonoBehaviour, IPointerDownHandler
{
    private SpriteRenderer ingredienteRenderer;
    private Vector3 escalaOriginal;
    private Coroutine animacionEscala;

    private const float ESCALA_INICIAL = 0.45f;
    private const float DURACION_ANIMACION = 0.4f;

    private void Awake()
    {
        ingredienteRenderer = GetComponent<SpriteRenderer>();
        escalaOriginal = transform.localScale;
    }

    private void OnDisable()
    {
        if (animacionEscala != null)
        {
            StopCoroutine(animacionEscala);
            animacionEscala = null;
            transform.localScale = escalaOriginal;
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!TutorialManager.Permite(TutorialManager.Zona.Ingrediente)) return;
        if (ingredienteRenderer.enabled)
            return;

        ingredienteRenderer.enabled = true;

        if (animacionEscala != null)
        {
            StopCoroutine(animacionEscala);
            animacionEscala = null;
        }

        transform.localScale = escalaOriginal;
    }

    private IEnumerator AnimarAparicion()
    {
        Vector3 escalaInicial = escalaOriginal * ESCALA_INICIAL;
        transform.localScale = escalaInicial;

        float tiempo = 0f;

        while (tiempo < DURACION_ANIMACION)
        {
            tiempo += Time.unscaledDeltaTime;
            float progreso = Mathf.SmoothStep(0f, 1f, tiempo / DURACION_ANIMACION);
            transform.localScale = Vector3.Lerp(escalaInicial, escalaOriginal, progreso);
            yield return null;
        }

        transform.localScale = escalaOriginal;
        animacionEscala = null;
    }

    public void OcultarYRestablecer()
    {
        if (animacionEscala != null)
        {
            StopCoroutine(animacionEscala);
            animacionEscala = null;
        }

        ingredienteRenderer.enabled = false;
        transform.localScale = escalaOriginal;
    }
}