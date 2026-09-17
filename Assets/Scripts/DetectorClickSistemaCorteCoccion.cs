using System;
using UnityEngine;
using UnityEngine.EventSystems;


public class DetectorClickSistemaCorteCoccion : MonoBehaviour, IPointerClickHandler
{
    public enum ClicDetectorEn
    {
        NingunElemento,
        Bandeja,
        Olla,
        Sarten,
        Mezclador,
        Emplatado
    }

    public ClicDetectorEn clicDetectorEnActual = ClicDetectorEn.NingunElemento;
    

    public Action seHaPresionadoBandeja;
    public Action seHaPresionadoOlla;
    public Action seHaPresionadoSarten;
    public Action seHaPresionadoMezclador;
    public Action seHaPresionadoEmplatado;


    public void OnPointerClick(PointerEventData eventData)
    {
        if (clicDetectorEnActual == ClicDetectorEn.Bandeja)
        {
            seHaPresionadoBandeja?.Invoke();
            //Debug.Log("Se hizo click en area de Bandeja");
        }
        else if (clicDetectorEnActual == ClicDetectorEn.Olla)
        {
            seHaPresionadoOlla?.Invoke();
            //Debug.Log("Se hizo click en la Olla");
        }
        else if (clicDetectorEnActual == ClicDetectorEn.Sarten)
        {
            seHaPresionadoSarten?.Invoke();
            //Debug.Log("Se hizo click en la Sartén");
        }

        else if (clicDetectorEnActual == ClicDetectorEn.Mezclador)
        {
            seHaPresionadoMezclador?.Invoke();
        }

        else if (clicDetectorEnActual == ClicDetectorEn.Emplatado) 
        {
            seHaPresionadoEmplatado?.Invoke();
            //Debug.Log("Se hizo click en emplatado");
        }
    }
}
