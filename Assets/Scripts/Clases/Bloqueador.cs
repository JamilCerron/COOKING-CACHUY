using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class Bloqueador : MonoBehaviour, IPointerDownHandler
{
    public event Action OnSeHaPulsado;
    public void OnPointerDown(PointerEventData eventData)
    {
        OnSeHaPulsado?.Invoke();
    }
}
