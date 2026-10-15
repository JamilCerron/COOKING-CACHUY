using System;
using System.Collections.Generic;
using UnityEngine;

public class NavegadorDePaneles : MonoBehaviour
{
    [Serializable]
    private struct PanelData
    {
        public int id;
        public GameObject objetoPanel;
    }
    [SerializeField] private List<PanelData> paneles;
    private const int ID_PANEL_VICTORIA = 4;
    private const int ID_PANEL_DERROTA = 5;

    public void CambiarPanel(int id)
    {
        foreach (PanelData panel in paneles)
        {
            panel.objetoPanel.SetActive(panel.id == id);
        }
    }
    public void ActivarPanelVictoria()
    {
        CambiarPanel(ID_PANEL_VICTORIA);
    }
    public void ActivarPanelDerrota()
    {
        CambiarPanel(ID_PANEL_DERROTA);
    }
}
