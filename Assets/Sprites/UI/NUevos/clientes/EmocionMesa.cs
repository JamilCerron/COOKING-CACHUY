using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

public class EmocionMesa : MonoBehaviour
{
    [Header("Mesa")]
    public int numeroMesa = -1;

    [Header("Animaciones (4 cuadros cada una)")]
    [Tooltip("Atajo: arrastra aquí los 12 cuadros de la hoja en orden " +
             "(4 rojos, 4 verdes, 4 naranjas) y se reparten solos.")]
    public Sprite[] hojaCompleta;

    public Sprite[] feliz;
    public Sprite[] impaciente;
    public Sprite[] enojado;

    public float fps = 6f;

    [Header("Efecto al aparecer o cambiar")]
    public float duracionPop = 0.2f;
    public float fuerzaPop = 0.3f;

    [Header("Solo lectura")]
    [SerializeField] private Cliente clienteActual;

    private static readonly FieldInfo campoNumeroMesa =
        typeof(Cliente).GetField("numeroMesa", BindingFlags.Instance | BindingFlags.NonPublic);
    private static readonly FieldInfo campoMesaObjetivo =
        typeof(Cliente).GetField("mesaObjetivo", BindingFlags.Instance | BindingFlags.NonPublic);
    private static readonly FieldInfo campoEmocion =
        typeof(Cliente).GetField("estadoEmocionalActual", BindingFlags.Instance | BindingFlags.NonPublic);

    private SpriteRenderer spriteRenderer;
    private Image imagen;

    private Sprite[] framesActuales;
    private Cliente.EstadoEmocional emocionMostrada;
    private bool visible;
    private float tiempoAnimacion;
    private float tiempoPop = 999f;
    private float proximaBusqueda;
    private Vector3 escalaOriginal;
    private Transform mesaRaiz;
    private Mesa mesa;

    private static readonly System.Collections.Generic.List<EmocionMesa> todas =
        new System.Collections.Generic.List<EmocionMesa>();

    private void OnEnable()  { todas.Add(this); }
    private void OnDisable() { todas.Remove(this); }

    private void Awake()
    {
        mesa = GetComponentInParent<Mesa>();
        mesaRaiz = mesa != null ? mesa.transform : (transform.parent != null ? transform.parent : transform);

        spriteRenderer = GetComponent<SpriteRenderer>();
        imagen = GetComponent<Image>();
        escalaOriginal = transform.localScale;

        RepartirHoja();
        Mostrar(false);

        if (campoNumeroMesa == null || campoEmocion == null)
            Debug.LogWarning("EmocionMesa: no encontré 'numeroMesa' o 'estadoEmocionalActual' en Cliente. " +
                             "¿Les cambiaron el nombre?");
    }

    private void OnValidate()
    {
        RepartirHoja();
    }

    private void RepartirHoja()
    {
        if (hojaCompleta == null || hojaCompleta.Length < 12) return;
        enojado    = new[] { hojaCompleta[0], hojaCompleta[1], hojaCompleta[2],  hojaCompleta[3]  };
        feliz      = new[] { hojaCompleta[4], hojaCompleta[5], hojaCompleta[6],  hojaCompleta[7]  };
        impaciente = new[] { hojaCompleta[8], hojaCompleta[9], hojaCompleta[10], hojaCompleta[11] };
    }

    private void Update()
    {
        if (Time.time >= proximaBusqueda)
        {
            proximaBusqueda = Time.time + 0.2f;
            clienteActual = BuscarCliente();
        }

        if (clienteActual == null)
        {
            if (visible) Mostrar(false);
            return;
        }

        var estado = clienteActual.ObtenerEstadoEspera();
        bool mostrar = estado == Cliente.EstadoEspera.EsperandoPlatillo
                    || estado == Cliente.EstadoEspera.Comiendo
                    || (estado == Cliente.EstadoEspera.ListoParaOrdenar && EmocionDe(clienteActual) != Cliente.EstadoEmocional.Feliz);

        if (!mostrar)
        {
            if (visible) Mostrar(false);
            return;
        }

        var emocion = estado == Cliente.EstadoEspera.Comiendo
            ? Cliente.EstadoEmocional.Feliz
            : EmocionDe(clienteActual);

        if (!visible || emocion != emocionMostrada)
        {
            emocionMostrada = emocion;
            framesActuales = FramesDe(emocion);
            Mostrar(true);
            tiempoAnimacion = 0f;
            tiempoPop = 0f;
        }

        Animar();
    }

    private Cliente BuscarCliente()
    {
#if UNITY_2023_1_OR_NEWER
        var clientes = Object.FindObjectsByType<Cliente>(FindObjectsSortMode.None);
#else
        var clientes = Object.FindObjectsOfType<Cliente>();
#endif
        if (mesa != null && mesa.cliente != null) return mesa.cliente;

        Cliente elegido = null;
        foreach (var c in clientes)
        {
            if (!EsDeEstaMesa(c)) continue;
            var e = c.ObtenerEstadoEspera();
            if (e == Cliente.EstadoEspera.EsperandoPlatillo || e == Cliente.EstadoEspera.Comiendo) return c;
            if (elegido == null) elegido = c;
        }
        return elegido;
    }

    private bool EsDeEstaMesa(Cliente c)
    {
        if (numeroMesa >= 0) return NumeroDe(c) == numeroMesa;

        Transform destino = campoMesaObjetivo != null ? campoMesaObjetivo.GetValue(c) as Transform : null;
        if (destino == null) return false;

        EmocionMesa masCercana = null;
        float mejor = float.MaxValue;
        foreach (var b in todas)
        {
            float d = (b.mesaRaiz.position - destino.position).sqrMagnitude;
            if (d < mejor) { mejor = d; masCercana = b; }
        }
        return masCercana == this;
    }

    private static int NumeroDe(Cliente c)
    {
        return campoNumeroMesa != null ? (int)campoNumeroMesa.GetValue(c) : -1;
    }

    private static Cliente.EstadoEmocional EmocionDe(Cliente c)
    {
        return campoEmocion != null
            ? (Cliente.EstadoEmocional)campoEmocion.GetValue(c)
            : Cliente.EstadoEmocional.Feliz;
    }

    private Sprite[] FramesDe(Cliente.EstadoEmocional emocion)
    {
        switch (emocion)
        {
            case Cliente.EstadoEmocional.Impaciente: return impaciente;
            case Cliente.EstadoEmocional.Enojado:    return enojado;
            default:                                 return feliz;
        }
    }

    private void Animar()
    {
        if (framesActuales == null || framesActuales.Length == 0) return;

        tiempoAnimacion += Time.deltaTime;
        int indice = (int)(tiempoAnimacion * fps) % framesActuales.Length;
        PonerSprite(framesActuales[indice]);

        if (tiempoPop < duracionPop)
        {
            tiempoPop += Time.deltaTime;
            float t = Mathf.Clamp01(tiempoPop / duracionPop);
            transform.localScale = escalaOriginal * (1f + Mathf.Sin(t * Mathf.PI) * fuerzaPop);
        }
        else
        {
            transform.localScale = escalaOriginal;
        }
    }

    private void Mostrar(bool mostrar)
    {
        visible = mostrar;
        if (spriteRenderer != null) spriteRenderer.enabled = mostrar;
        if (imagen != null) imagen.enabled = mostrar;
        if (!mostrar) transform.localScale = escalaOriginal;
    }

    private void PonerSprite(Sprite s)
    {
        if (spriteRenderer != null) spriteRenderer.sprite = s;
        if (imagen != null) imagen.sprite = s;
    }
}
