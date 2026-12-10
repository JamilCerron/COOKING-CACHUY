using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Olla : Cocinador
{
    [Header("AUDIO EXCLUSIVO")]
    [SerializeField] private AudioClip clip_echarIngrediente;

    [Header("BALANCE")]
    [Tooltip("Segundos que se le quitan al tiempo de cocción de cada ingrediente en la olla.")]
    [SerializeField] private float reduccionTiempoCoccion = 1.25f;

    protected override float ReduccionTiempoCoccion => reduccionTiempoCoccion;

    [Header("QUÉ SE PUEDE HERVIR (🍲)")]
    [SerializeField]
    private List<Ingrediente.TipoIngrediente> tiposPermitidos = new List<Ingrediente.TipoIngrediente>
    {
        Ingrediente.TipoIngrediente.Carne,
        Ingrediente.TipoIngrediente.Pollo,
        Ingrediente.TipoIngrediente.Papa,
        Ingrediente.TipoIngrediente.Camote,
        Ingrediente.TipoIngrediente.Arroz,
        Ingrediente.TipoIngrediente.Arverja,
    };

    protected override void Anadir(Ingrediente ingrediente)
    {
        base.Anadir(ingrediente);
        reproductor.ReproducirSFX_Corto(clip_echarIngrediente);
    }

    protected override Ingrediente.Estado ObtenerEstadoFinal()
    {
        return Ingrediente.Estado.Cocido;
    }

    public override bool EvaluarAnadir(Ingrediente objeto)
    {
        if (!ReglasCoccion.Permitido(objeto, tiposPermitidos, "olla")) return false;
        return base.EvaluarAnadir(objeto);
    }
}
