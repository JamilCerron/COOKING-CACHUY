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

    public event Action seHaPresionadoBandeja;
    public event Action seHaPresionadoOlla;
    public event Action seHaPresionadoSarten;
    public event Action seHaPresionadoMezclador;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (clicDetectorEn == DetectarClicEn.Bandeja)
        {
            seHaPresionadoBandeja?.Invoke();
            Debug.Log("Se hizo click en area de Bandeja");
        }
        else if (clicDetectorEn == DetectarClicEn.Olla)
        {
            seHaPresionadoOlla?.Invoke();
            //Debug.Log("Se hizo click en la Olla");
        }
        else if (clicDetectorEn == DetectarClicEn.Sarten)
        {
            seHaPresionadoSarten?.Invoke();
            //Debug.Log("Se hizo click en la Sartén");
        }

        else if (clicDetectorEn == DetectarClicEn.Mezclador)
        {
            seHaPresionadoMezclador?.Invoke();
        }
    }
}
