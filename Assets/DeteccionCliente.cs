using UnityEngine;

public class DeteccionCliente : MonoBehaviour
{
    [Header("AUDIO")]
    [SerializeField] private ReproductorSFX reproductor;
    [SerializeField] private AudioClip clip_clienteEntrando;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Cliente"))
        {
            reproductor.ReproducirSFX_Corto(clip_clienteEntrando);
        }
    }
}
