using UnityEngine;

/// <summary>
/// Une cada mesa con su silla y calcula dónde tiene que quedar el cliente
/// para que se vea sentado justo en el asiento.
/// - Usa la silla que ya está puesta en la escena (la más cercana), o la que arrastres en "Silla".
/// - Si no hay ninguna, crea una.
/// - Mueve el punto ColocacionCliente para que el cliente camine hasta su silla.
/// Funciona con cualquier escala de la silla.
/// </summary>
public class SillaMesa : MonoBehaviour
{
    [Header("SILLA")]
    [Tooltip("Silla de la escena. Si está vacío, busca la silla más cercana.")]
    [SerializeField] private SpriteRenderer silla;
    [Tooltip("Distancia máxima para buscar la silla automáticamente.")]
    [SerializeField] private float radioBusqueda = 3f;
    [Tooltip("Marcar si la silla mira a la izquierda (respaldo a la derecha).")]
    [SerializeField] private bool miraIzquierda = false;

    [Header("SI NO HAY SILLA EN LA ESCENA")]
    [SerializeField] private bool crearSiNoHay = true;
    [SerializeField] private Sprite sillaMiraDerecha;
    [SerializeField] private Sprite sillaMiraIzquierda;
    [SerializeField] private int ordenEnCapa = 0;

    [Header("PUNTO DEL CLIENTE")]
    [Tooltip("Si está vacío busca el hijo 'ColocacionCliente'.")]
    [SerializeField] private Transform puntoDeAsiento;

    [Header("MEDIDAS DE LA SILLA (px del sprite de la silla)")]
    [Tooltip("Del pivote (centro abajo) a la cara delantera del respaldo, en X.")]
    [SerializeField] private float respaldoX = -16f;
    [Tooltip("Del pivote (abajo) a la parte de arriba del asiento, en Y.")]
    [SerializeField] private float asientoY = 68f;

    [Header("MEDIDAS DEL CLIENTE SENTADO (px del sprite del cliente)")]
    [SerializeField] private float pixelesPorUnidadCliente = 86f;
    [Tooltip("Del pivote del cliente a su espalda (sentado), en X.")]
    [SerializeField] private float espaldaX = -54f;
    [Tooltip("Del pivote del cliente a su trasero (sentado), en Y.")]
    [SerializeField] private float traseroY = 44f;
    [Tooltip("Cuánto sube el cliente al sentarse (llega parado un poco más abajo).")]
    [SerializeField] private int elevacionAsientoPx = 24;
    [Tooltip("Escala del prefab Cliente_Base (solo para ubicar el punto al inicio; al sentarse usa la escala real).")]
    [SerializeField] private float escalaClienteEsperada = 1.4782033f;

    public bool MiraIzquierda => miraIzquierda;
    public int ElevacionAsientoPx => elevacionAsientoPx;

    private void Awake()
    {
        if (puntoDeAsiento == null)
            puntoDeAsiento = transform.Find("ColocacionCliente");
        if (puntoDeAsiento == null)
        {
            Debug.LogWarning($"SillaMesa ({name}): no encontré 'ColocacionCliente'.");
            return;
        }

        if (silla == null) silla = BuscarSillaCercana();
        if (silla == null && crearSiNoHay) silla = CrearSilla();
        if (silla == null) return;

        AlinearPuntoConSilla();
    }

    public bool TieneSilla => silla != null;

    /// <summary>
    /// Dónde van los pies del cliente (parado, justo antes de subir al asiento)
    /// para que sentado quede con la espalda en el respaldo y el trasero en el asiento.
    /// </summary>
    public Vector3 CalcularPuntoDePies(float escalaCliente)
    {
        float dir = miraIzquierda ? -1f : 1f;
        Vector3 escalaSilla = silla.transform.lossyScale;
        float ppuSilla = silla.sprite != null ? silla.sprite.pixelsPerUnit : 86f;

        // Respaldo a la altura del asiento (mundo)
        Vector3 respaldo = silla.transform.position + new Vector3(
            dir * respaldoX / ppuSilla * Mathf.Abs(escalaSilla.x),
            asientoY / ppuSilla * escalaSilla.y,
            0f);

        // Pivote del cliente sentado: espalda contra el respaldo, trasero sobre el asiento
        float px = escalaCliente / pixelesPorUnidadCliente;
        Vector3 sentado = respaldo + new Vector3(-dir * espaldaX * px, -traseroY * px, 0f);

        return new Vector3(sentado.x, sentado.y - elevacionAsientoPx * px, puntoDeAsiento.position.z);
    }

    /// <summary>Mueve ColocacionCliente para que el cliente camine hasta su silla.</summary>
    private void AlinearPuntoConSilla()
    {
        puntoDeAsiento.position = CalcularPuntoDePies(escalaClienteEsperada);
    }

    private SpriteRenderer BuscarSillaCercana()
    {
        SpriteRenderer mejor = null;
        float mejorDist = radioBusqueda;

#if UNITY_2023_1_OR_NEWER
        var renderers = FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None);
#else
        var renderers = FindObjectsOfType<SpriteRenderer>();
#endif
        foreach (SpriteRenderer sr in renderers)
        {
            if (sr.sprite == null || !sr.sprite.name.StartsWith("Silla")) continue;

            float d = Vector2.Distance(sr.transform.position, puntoDeAsiento.position);
            if (d < mejorDist)
            {
                mejorDist = d;
                mejor = sr;
            }
        }
        return mejor;
    }

    private SpriteRenderer CrearSilla()
    {
        Sprite sprite = miraIzquierda ? sillaMiraIzquierda : sillaMiraDerecha;
        if (sprite == null) return null;

        GameObject go = new GameObject("Silla");
        go.transform.SetParent(transform, false);

        // Misma escala que el cliente (compensando la escala de la mesa)
        Vector3 escalaPadre = transform.lossyScale;
        go.transform.localScale = new Vector3(escalaClienteEsperada / escalaPadre.x, escalaClienteEsperada / escalaPadre.y, 1f);

        float dir = miraIzquierda ? -1f : 1f;
        go.transform.position = puntoDeAsiento.position + new Vector3(-dir * 38f * escalaClienteEsperada / pixelesPorUnidadCliente, 0f, 0f);

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = ordenEnCapa;
        return sr;
    }

    private void OnDrawGizmosSelected()
    {
        if (puntoDeAsiento == null) return;
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(puntoDeAsiento.position, 0.08f);
        if (silla != null) Gizmos.DrawLine(puntoDeAsiento.position, silla.transform.position);
    }
}
