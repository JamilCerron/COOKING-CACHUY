using UnityEngine;
using System.Collections;

public class Sarten : Cocinador
{
    [Header("AUDIO")]
    [SerializeField] private ReproductorSFX reproductor;
    [SerializeField] private AudioClip clip_Freir;

    protected override Ingrediente.Estado ObtenerEstadoFinal()
    {
        return Ingrediente.Estado.Frito;
    }

    protected override IEnumerator IniciarTemporizador(Ingrediente ingrediente)
    {
        reproductor.ReproducirLoop_Sarten(clip_Freir);

        yield return base.IniciarTemporizador(ingrediente);

        reproductor.DetenerLoop_Sarten();
    }

    public override void Limpiar()
    {
        reproductor.DetenerLoop_Sarten();
        base.Limpiar();
    }
}