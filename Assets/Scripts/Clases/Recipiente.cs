using System;
using UnityEngine;
using UnityEngine.EventSystems;

public abstract class Recipiente : MonoBehaviour,IPointerClickHandler
{
    protected abstract Ingrediente.Estado ObtenerEstadoFinal();
    [SerializeField] protected Ingrediente ingredienteAlmacenado;
    
    public abstract void OnPointerClick(PointerEventData eventData);

    public virtual void EvaluarSiAgregarIngrediente(Ingrediente ingrediente)
    {
        if (ObtenerIngredienteAlmacenado() != null)
        {
            Debug.LogWarning($"{name} ya tiene un ingrediente.");
            return;
        }

        GestorInventarios.Instancia.ReponerIngredienteInfinito(ingrediente.gameObject, ingrediente.gameObject.transform.parent);
        ingrediente.GetComponent<ArrastrarYSoltar>().SoltarCorrectamente();
        this.AgregarNuevoIngrediente(ingrediente);

        Debug.Log($"{ingrediente.name} agregado a {name}");
    }
    public virtual void AgregarNuevoIngrediente(Ingrediente nuevoIngrediente)
    {
        ingredienteAlmacenado = nuevoIngrediente;
    }
    public virtual void Limpiar()
    {
        ingredienteAlmacenado = null;
    }
    public Ingrediente ObtenerIngredienteAlmacenado()
    {
        return ingredienteAlmacenado;
    }
}
