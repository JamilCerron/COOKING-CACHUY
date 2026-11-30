using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class Olla : Cocinador
{
    [Header("AUDIO EXCLUSIVO")]
    [SerializeField] private AudioClip clip_echarIngrediente;
    protected override void Anadir(Ingrediente ingrediente)
    {
        base.Anadir(ingrediente);
        reproductor.ReproducirSFX_Corto(clip_echarIngrediente);
    }
    protected override Ingrediente.Estado ObtenerEstadoFinal()
    {
        return Ingrediente.Estado.Cocido;
    }
}
