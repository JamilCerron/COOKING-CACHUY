using UnityEngine;

/// <summary>
/// Pone una silla debajo del punto donde se sienta el cliente (ColocacionCliente).
/// Va en el prefab Mesa. ClienteAnimacion la lee para saber cuánto subir al cliente
/// y hacia dónde mirar cuando se sienta.
/// </summary>
public class SillaMesa : MonoBehaviour
{
    [Header("SPRITES")]
    [Tooltip("Silla con el respaldo a la izquierda (el cliente mira a la derecha).")]
    [SerializeField] private Sprite sillaMiraDerecha;
    [Tooltip("Silla con el respaldo a la derecha (el cliente mira a la izquierda).")]
    [SerializeField] private Sprite sillaMiraIzquierda;
    [SerializeField] private bool miraIzquierda = false;

    [Header("POSICIÓN (en píxeles del sprite)")]
    [Tooltip("Si está vacío busca el hijo 'ColocacionCliente'.")]
    [SerializeField] private Transform puntoDeAsiento;
    [SerializeField] private float pixelesPorUnidad = 86f;
    [Tooltip("Dónde va la silla respecto al punto del cliente (mirando a la derecha; se espeja solo).")]
    [SerializeField] private Vector2 desplazamientoSillaPx = new Vector2(-38f, 0f);
    [Tooltip("Cuánto sube el cliente para quedar sobre el asiento.")]
    [SerializeField] private int elevacionAsientoPx = 24;

    [Header("ORDEN DE DIBUJO")]
    [Tooltip("Debe ser menor que el del cliente (2) para que la silla quede detrás.")]
    [SerializeField] private int ordenEnCapa = 1;

    private SpriteRenderer sillaRenderer;

    public bool MiraIzquierda => miraIzquierda;
    public int ElevacionAsientoPx => elevacionAsientoPx;

    private void Start()
    {
        if (puntoDeAsiento == null)
            puntoDeAsiento = transform.Find("ColocacionCliente");
        if (puntoDeAsiento == null)
        {
            Debug.LogWarning($"SillaMesa ({name}): no encontré 'ColocacionCliente'.");
            return;
        }

        GameObject silla = new GameObject("Silla");
        silla.transform.SetParent(transform, false);
        sillaRenderer = silla.AddComponent<SpriteRenderer>();
        Colocar();
    }

    // Permite ajustar la silla en Play mode desde el Inspector
    private void OnValidate()
    {
        if (Application.isPlaying && sillaRenderer != null) Colocar();
    }

    private void Colocar()
    {
        sillaRenderer.sprite = miraIzquierda ? sillaMiraIzquierda : sillaMiraDerecha;
        sillaRenderer.sortingOrder = ordenEnCapa;

        // La mesa está escalada (2.5 x 2): se compensa para que la silla no se deforme
        Vector3 escalaPadre = transform.lossyScale;
        sillaRenderer.transform.localScale = new Vector3(1f / escalaPadre.x, 1f / escalaPadre.y, 1f);

        Vector2 px = desplazamientoSillaPx;
        if (miraIzquierda) px.x = -px.x;
        sillaRenderer.transform.position = puntoDeAsiento.position + (Vector3)(px / pixelesPorUnidad);
    }
}
