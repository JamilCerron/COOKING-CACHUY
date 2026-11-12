using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public abstract class InventarioConColocaciones : Inventario<Transform>
{
    [SerializeField] private List<Transform> puntosDeColocacion;

    //TUTORIAL
    public event Action OnInventarioLleno;
    public event Action <SpriteRenderer, Canvas> OnPrimerTiketAnadido;
    public event Action <SpriteRenderer,Canvas> OnSegundoTiketAnadido;
    private int contadorTiket;
    public override bool EvaluarAnadir(Transform objeto)
    {
        elementosAlmacenados.RemoveAll(e => e == null);
        foreach (Transform posicion in puntosDeColocacion)
        {
            if (posicion.childCount == 0)
            {
                Anadir(objeto);
                Colocar(objeto, posicion);

                //Debug.Log($"{name}: ACEPTADO");

                //TUTORIAL
                bool contienePapa = elementosAlmacenados.Any(
                elemento => elemento != null &&
                elemento.TryGetComponent(out Ingrediente ingrediente) &&
                ingrediente.tipoIngrediente == Ingrediente.TipoIngrediente.Papa);


                bool contieneHigado = elementosAlmacenados.Any(
                    elemento => elemento != null &&
                    elemento.TryGetComponent(out Ingrediente ingrediente) &&
                    ingrediente.tipoIngrediente == Ingrediente.TipoIngrediente.Higado);


                if (contienePapa && contieneHigado)
                {
                    OnInventarioLleno?.Invoke();
                }
                if (objeto.TryGetComponent<Ticket>(out _))
                {
                    SpriteRenderer spriteTiket =
                        objeto.GetComponentInChildren<SpriteRenderer>(true);

                    Canvas canvasTiket =
                        objeto.GetComponentInChildren<Canvas>(true);

                    if (spriteTiket == null || canvasTiket == null)
                    {
                        Debug.LogWarning(
                            "El ticket no tiene SpriteRenderer o Canvas asignado."
                        );
                    }
                    else if (contadorTiket == 0)
                    {
                        contadorTiket++;
                        OnPrimerTiketAnadido?.Invoke(spriteTiket, canvasTiket);
                    }
                    else if (contadorTiket == 1)
                    {
                        contadorTiket++;
                        OnSegundoTiketAnadido?.Invoke(spriteTiket, canvasTiket);
                    }
                }


                return true;
            }
        }
        //Debug.Log($"{name}: RECHAZADO");



        return false;
    }
    protected virtual void Colocar(Transform objeto, Transform transform)
    {
        objeto.SetParent(transform);
        objeto.localPosition = Vector3.zero;
    }
    protected virtual void Colocar(Transform posicion)
    {
    }
    public override void Limpiar()
    {
        base.Limpiar();

        foreach (Transform posicion in puntosDeColocacion)
        {
            if (posicion.childCount != 0)
            {
                posicion.GetChild(0).SetParent(null);
            }
        }
    }
    public virtual void RetirarElemento(Transform objeto)
    {
        if (!elementosAlmacenados.Remove(objeto))
            return;

        objeto.SetParent(null);
    }
    public bool RestaurarEnPosicion(Transform objeto, Transform posicion)
    {
        if (posicion == null || posicion.childCount != 0)
            return false;

        Anadir(objeto);
        Colocar(objeto, posicion);

        return true;
    }
}
