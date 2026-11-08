using System;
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

    public void CambiarPanel(TipoPanel tipoSeleccionado)
    {
        GameObject panelSeleccionado = null;

        foreach (PanelData panel in paneles)
        {
            if (panel.tipoPanel == tipoSeleccionado)
            {
                panelSeleccionado = panel.objetoPanel;
                break;
            }
        }

        foreach (PanelData panel in paneles)
        {
            panel.objetoPanel.SetActive(panel.objetoPanel == panelSeleccionado);
        }
    }
    public void CambiarPanel(int indice)
    {
        CambiarPanel((TipoPanel)indice);
    }
}