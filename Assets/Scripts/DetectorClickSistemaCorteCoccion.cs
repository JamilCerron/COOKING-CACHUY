using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class DetectorClickSistemaCorteCoccion : MonoBehaviour, IPointerClickHandler
{
    public enum DetectarClicEn
    {
        NingunElemento,
        Bandeja,
        Olla,
        Sarten,
        Mezclador,
        Emplatado
    }

    public DetectarClicEn clicDetectorEn = DetectarClicEn.NingunElemento;

    public event Action seHaPresionadoOlla;
    public event Action seHaPresionadoSarten;
    public event Action seHaPresionadoMezclador;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!TutorialManager.Permite(TutorialManager.Zona.CocinaPulsar)) return;
        if (clicDetectorEn == DetectarClicEn.Bandeja)
        {
            
        }
        else if (clicDetectorEn == DetectarClicEn.Olla)
        {
            seHaPresionadoOlla?.Invoke();
        }
        else if (clicDetectorEn == DetectarClicEn.Sarten)
        {
            seHaPresionadoSarten?.Invoke();
        }

        else if (clicDetectorEn == DetectarClicEn.Mezclador)
        {
            seHaPresionadoMezclador?.Invoke();
        }
    }
}
