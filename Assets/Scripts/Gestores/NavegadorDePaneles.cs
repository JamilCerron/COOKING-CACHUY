
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NavegadorDePaneles : MonoBehaviour
{
    public enum TipoPanel
    {
        Principal = 0,
        Creditos = 1,
        HUD = 2,
        Pausa = 3,
        Victoria = 4,
        Derrota = 5
    }

    [Serializable]
    private class PanelData
    {
        public TipoPanel tipoPanel;
        public GameObject objetoPanel;
    }

    [SerializeField] private List<PanelData> paneles;
    [SerializeField] private CanvasGroup pantallaNegra;
    [SerializeField] private float duracionFade = 0.3f;

    private Coroutine transicion;
    private TipoPanel panelActual;

    private void Awake()
    {
        pantallaNegra.alpha = 0;
        pantallaNegra.blocksRaycasts = false;
        pantallaNegra.interactable = false;

        AplicarCambio(TipoPanel.Principal);
    }

    public void CambiarPanel(TipoPanel tipoSeleccionado)
    {
        if (tipoActualEsPausa(tipoSeleccionado))
        {
            if (transicion != null)
            {
                StopCoroutine(transicion);
                transicion = null;
            }

            pantallaNegra.alpha = 0;
            pantallaNegra.blocksRaycasts = false;

            AplicarCambio(tipoSeleccionado);
            return;
        }

        if (transicion != null)
            StopCoroutine(transicion);

        transicion = StartCoroutine(RealizarTransicion(tipoSeleccionado));
    }

    public bool TienePanel(TipoPanel tipo)
    {
        foreach (PanelData panel in paneles)
            if (panel.tipoPanel == tipo && panel.objetoPanel != null)
                return true;
        return false;
    }

    public void RegistrarPanel(TipoPanel tipo, GameObject objeto)
    {
        if (objeto == null || TienePanel(tipo)) return;
        paneles.Add(new PanelData { tipoPanel = tipo, objetoPanel = objeto });
        objeto.SetActive(panelActual == tipo);
    }

    public void CambiarPanel(int indice)
    {
        CambiarPanel((TipoPanel)indice);
    }

    private bool tipoActualEsPausa(TipoPanel tipo)
    {
        return panelActual == TipoPanel.Pausa ||
               tipo == TipoPanel.Pausa;
    }

    private IEnumerator RealizarTransicion(TipoPanel tipo)
    {
        pantallaNegra.blocksRaycasts = true;

        if (pantallaNegra.alpha < 1)
            yield return Fade(1);

        AplicarCambio(tipo);

        yield return Fade(0);

        pantallaNegra.blocksRaycasts = false;
        transicion = null;
    }

    private void AplicarCambio(TipoPanel tipo)
    {
        foreach (PanelData panel in paneles)
        {
            panel.objetoPanel.SetActive(panel.tipoPanel == tipo);
        }

        panelActual = tipo;
    }

    private IEnumerator Fade(float destino)
    {
        float inicio = pantallaNegra.alpha;
        float tiempo = 0;

        while (tiempo < duracionFade)
        {
            tiempo += Time.unscaledDeltaTime;

            pantallaNegra.alpha = Mathf.Lerp(
                inicio,
                destino,
                tiempo / duracionFade
            );

            yield return null;
        }

        pantallaNegra.alpha = destino;
    }
}
