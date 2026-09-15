using System;
using UnityEngine;
using UnityEngine.EventSystems;
public class Tapa : MonoBehaviour/*, IPointerClickHandler*/
{
    public enum TipoEstacion
    {
        Olla,
        Sarten
    }
    public TipoEstacion tipoEstacion;
    //public Action seHaIniciadoCoccionOlla;
    //public Action seHaIniciadoCoccionSarten;
    //public Action seHaRecogidoCocido;
    public Action seHaRecogidoQuemado;

    //private SistemaOlla ollaPrincipal;
    //private SistemaSarten sartenPrincipal;

    private void Start()
    {
        //ollaPrincipal = GetComponentInParent<SistemaOlla>();
        //sartenPrincipal = GetComponentInParent<SistemaSarten>();
    }

    //public void OnPointerClick(PointerEventData eventData)
    //{

    //    if (tipoEstacion == TipoEstacion.Olla)
    //    {
    //        Debug.Log("Se ha presionado la tapa en Olla");
    //        if (ollaPrincipal != null && ollaPrincipal.ingredienteACocinar != null)
    //        {
    //            Ingrediente ingrediente = ollaPrincipal.ingredienteACocinar;

    //            if (ingrediente.estadoCoccionActual == Ingrediente.EstadoCoccion.Crudo)
    //            {
    //                seHaIniciadoCoccionOlla?.Invoke();
    //            }
    //            else if (ingrediente.estadoCoccionActual == Ingrediente.EstadoCoccion.Cocido)
    //            {
    //                GestorInventarios gestor = FindObjectOfType<GestorInventarios>();
    //                if (gestor != null)
    //                {
    //                    ingrediente.destino = Ingrediente.Destino.Ensamblado;
    //                    gestor.AñadirIngredienteInventario(ingrediente.gameObject);

    //                    ollaPrincipal.ingredienteACocinar = null;
    //                }
    //            }
    //            else if (ingrediente.estadoCoccionActual == Ingrediente.EstadoCoccion.Quemado)
    //            {

    //            }
    //        }
    //        else
    //        {
    //            Debug.LogWarning("No hay ningún ingrediente en la olla para cocinar o recoger.");
    //        }
    //    }

    //    else if(tipoEstacion == TipoEstacion.Sarten)
    //    {
    //        Debug.Log($"Se ha presionado la tapa en Sarten | ID: {gameObject.GetInstanceID()} | Nombre: {gameObject.name}");
    //        if (sartenPrincipal != null && sartenPrincipal.ingredienteACocinar != null)
    //        {
    //            Ingrediente ingrediente = sartenPrincipal.ingredienteACocinar;

    //            if (ingrediente.estadoCoccionActual == Ingrediente.EstadoCoccion.Crudo)
    //            {
    //                seHaIniciadoCoccionSarten?.Invoke();
    //            }
    //            else if (ingrediente.estadoCoccionActual == Ingrediente.EstadoCoccion.Cocido)
    //            {
    //                GestorInventarios gestor = FindObjectOfType<GestorInventarios>();
    //                if (gestor != null)
    //                {
    //                    ingrediente.destino = Ingrediente.Destino.Ensamblado;
    //                    gestor.AñadirIngredienteInventario(ingrediente.gameObject);

    //                    sartenPrincipal.ingredienteACocinar = null;
    //                }
    //            }
    //            else if (ingrediente.estadoCoccionActual == Ingrediente.EstadoCoccion.Quemado)
    //            {
    //                // Lógica cuando se quema
    //            }
    //        }
    //        else
    //        {
    //            Debug.LogWarning("No hay ningún ingrediente en la olla para cocinar o recoger.");
    //        }
    //    }
       
    //}
}