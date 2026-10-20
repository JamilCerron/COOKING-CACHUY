//using System;
//using UnityEngine;
//using UnityEngine.EventSystems;
//using UnityEngine.UIElements;

//public abstract class Recipiente : InventarioConColocaciones<Transform>, IPointerClickHandler
//{
//    public abstract void OnPointerClick(PointerEventData eventData);
//    protected abstract Ingrediente.Estado ObtenerEstadoFinal();

//    protected override void AnadirAInventario(Transform ingrediente, Transform casillaDisponible)
//    {
//        GestorInventario.Instancia.ReponerIngredienteInfinito(ingrediente.gameObject, ingrediente.parent);
//        ingrediente.GetComponent<ArrastrarYSoltar>().IniciarBloqueo();
//    }
//    public virtual void Limpiar()
//    {
//        ingredienteAlmacenado = null;
//    }

//}
