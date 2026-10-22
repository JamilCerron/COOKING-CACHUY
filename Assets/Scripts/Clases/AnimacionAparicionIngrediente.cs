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

    public void OnPointerDown(PointerEventData eventData)
    {
        if (ingredienteRenderer.enabled)
            return;

        ingredienteRenderer.enabled = true;

        if (animacionEscala != null)
            StopCoroutine(animacionEscala);

        animacionEscala = StartCoroutine(AnimarAparicion());
    }

    private IEnumerator AnimarAparicion()
    {
        Vector3 escalaInicial = escalaOriginal * ESCALA_INICIAL;
        transform.localScale = escalaInicial;

        float tiempoTranscurrido = 0f;

        while (tiempoTranscurrido < DURACION_ANIMACION)
        {
            tiempoTranscurrido += Time.deltaTime;

            float progreso = Mathf.Clamp01(tiempoTranscurrido / DURACION_ANIMACION);

            progreso = Mathf.SmoothStep(0f, 1f, progreso);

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