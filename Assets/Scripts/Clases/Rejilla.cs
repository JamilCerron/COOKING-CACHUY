using UnityEngine;

public class Rejilla : InventarioReceptivo
{
    [Header("Audio")]
    [SerializeField] private ReproductorSFX reproductor;
    [SerializeField] private AudioClip clip_rejillaLlena;
    [SerializeField] private AudioClip clip_soltarEnRejilla;

    public override bool EvaluarAnadir(Transform objeto)
    {
        Ingrediente ingrediente = objeto.GetComponent<Ingrediente>();

        if (ingrediente.ObtenerEstado() != Ingrediente.Estado.Cortado)
            return false;

        bool anadido = base.EvaluarAnadir(objeto);

        if (!anadido && ElementosAlmacenados.Count >= puntosDeColocacion.Count)
            reproductor.ReproducirSFX_Corto(clip_rejillaLlena);
        
        if (anadido)
            reproductor.ReproducirSFX_Corto(clip_soltarEnRejilla);

        return anadido;
    }
}