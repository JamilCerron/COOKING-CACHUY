using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class InventarioConColocaciones : Inventario<Transform>
{
    [SerializeField] private List<Transform> puntosDeColocacion;

    // Evento genérico: avisa a cualquier sistema externo que algo entró
    public event Action<Transform> OnObjetoAnadido;

    // Propiedad de solo lectura: permite a scripts externos consultar la lista sin modificarla
    public IReadOnlyList<Transform> ElementosAlmacenados => elementosAlmacenados;
    protected virtual void Start()
    {
        if (GameManager.Instancia != null)
            GameManager.Instancia.OnNivelCargado += ReiniciarPorNivel;
    }

    protected virtual void OnDestroy()
    {
        if (GameManager.Instancia != null)
            GameManager.Instancia.OnNivelCargado -= ReiniciarPorNivel;
    }

    protected virtual void ReiniciarPorNivel(ConfiguracionNivel nivel) => VaciarYDestruir();

    public virtual void VaciarYDestruir()
    {
        foreach (Transform elemento in new List<Transform>(elementosAlmacenados))
        {
            if (elemento == null) continue;

            elemento.SetParent(null);
            Destroy(elemento.gameObject);
        }

        Limpiar();
    }
    public override bool EvaluarAnadir(Transform objeto)
    {
        elementosAlmacenados.RemoveAll(e => e == null);

        foreach (Transform posicion in puntosDeColocacion)
        {
            if (PuntoDisponible(posicion))
            {
                Anadir(objeto);
                Colocar(objeto, posicion);

                OnObjetoAnadido?.Invoke(objeto);
                return true;
            }
        }
        return false;
    }
    protected virtual bool PuntoDisponible(Transform posicion)
    {
        return posicion.childCount == 0;
    }

    protected virtual void Colocar(Transform objeto, Transform transform)
    {
        objeto.SetParent(transform);
        objeto.localPosition = Vector3.zero;
    }

    protected virtual void Colocar(Transform posicion) { }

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