using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class InventarioConColocaciones : Inventario<Transform>
{
    [SerializeField] protected List<Transform> puntosDeColocacion;

    // Evento genérico: avisa a cualquier sistema externo que algo entró
    public event Action<Transform> OnObjetoAnadido;

    // Las clases hijas no pueden invocar un event directamente, por eso este método
    protected void NotificarAnadido(Transform objeto) => OnObjetoAnadido?.Invoke(objeto);

    // Propiedad de solo lectura: permite a scripts externos consultar la lista sin modificarla
    public IReadOnlyList<Transform> ElementosAlmacenados => elementosAlmacenados;

    protected virtual void Start()
    {
        if (GameManager.Instancia != null)
        {
            GameManager.Instancia.OnNivelCargado += ReiniciarPorNivel;
            GameManager.Instancia.OnLimpiarPartida += VaciarAlReiniciar;
        }
    }

    protected virtual void OnDestroy()
    {
        if (GameManager.Instancia != null)
        {
            GameManager.Instancia.OnNivelCargado -= ReiniciarPorNivel;
            GameManager.Instancia.OnLimpiarPartida -= VaciarAlReiniciar;
        }
    }

    protected virtual void ReiniciarPorNivel(ConfiguracionNivel nivel) => VaciarYDestruir();

    private void VaciarAlReiniciar() => ReiniciarPorNivel(null);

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

                NotificarAnadido(objeto);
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

        // Se destruye (no solo se desemparenta) para no dejar objetos sueltos en la escena
        foreach (Transform posicion in puntosDeColocacion)
        {
            for (int i = posicion.childCount - 1; i >= 0; i--)
            {
                Transform hijo = posicion.GetChild(i);
                hijo.SetParent(null);
                Destroy(hijo.gameObject);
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