using System.Collections;
using UnityEngine;

/// <summary>
/// Todo lo visual del cliente: personaje, caminar, sentarse, levantarse,
/// colores por emoción y pequeños movimientos mientras espera o come.
/// Cliente.cs solo le avisa qué está pasando; aquí se decide cómo se ve.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class ClienteAnimacion : MonoBehaviour
{
    private enum ModoSentado { Ninguno, Esperando, Comiendo }

    [System.Serializable]
    public class ExpresionesPersonaje
    {
        public RuntimeAnimatorController personaje;
        public Sprite feliz;
        public Sprite serio;
        public Sprite enojado;
    }

    [Header("PERSONAJES")]
    [SerializeField] private Animator animator;
    [Tooltip("Se elige uno al azar al aparecer (Chico, Señor, Chica, Abuelito, Chica2).")]
    [SerializeField] private RuntimeAnimatorController[] personajes;

    [Header("EXPRESIONES (sentado)")]
    [Tooltip("Cambia la cara según la paciencia: feliz, serio (impaciente) o enojado. Comiendo = feliz.")]
    [SerializeField] private bool usarExpresiones = true;
    [SerializeField] private ExpresionesPersonaje[] expresiones;

    [Header("COLORES POR EMOCIÓN")]
    [SerializeField] private bool colorearPorEmocion = true;
    [SerializeField] private Color colorImpaciente = new Color(1f, 0.27f, 0f);
    [SerializeField] private Color colorEnojado = Color.red;

    [Header("ESPERA (sentado)")]
    [Tooltip("Tamaño de 1 píxel del sprite. Las hojas de clientes usan 86.")]
    [SerializeField] private float pixelesPorUnidad = 86f;
    [Tooltip("Cada cuánto 'respira' (sube/baja 1 px) estando feliz.")]
    [SerializeField] private float respiracionFeliz = 0.9f;
    [Tooltip("Cada cuánto se mueve estando impaciente (más rápido = más ansioso).")]
    [SerializeField] private float respiracionImpaciente = 0.3f;
    [Tooltip("Velocidad del temblor de lado a lado estando enojado.")]
    [SerializeField] private float temblorEnojado = 0.06f;

    [Header("COMIENDO")]
    [Tooltip("Cada cuánto 'mastica' (sube/baja 1 px).")]
    [SerializeField] private float ritmoMasticar = 0.22f;
    [Tooltip("Saltito de alegría al recibir su plato (en píxeles).")]
    [SerializeField] private int alturaSaltito = 4;
    [SerializeField] private float duracionSaltito = 0.25f;

    [Header("AL IRSE")]
    [Tooltip("Si se va enojado, tiembla este tiempo antes de levantarse.")]
    [SerializeField] private float rabietaAlIrse = 0.4f;
    [Tooltip("Respaldo si no se encuentran los clips Sentarse_/Levantarse_.")]
    [SerializeField] private float duracionRespaldo = 0.7f;

    private static readonly int ParamCaminando = Animator.StringToHash("Caminando");
    private static readonly int ParamSentado = Animator.StringToHash("Sentado");

    private SpriteRenderer spriteRenderer;
    private Color colorBase;

    private ModoSentado modo = ModoSentado.Ninguno;
    private Cliente.EstadoEmocional emocion = Cliente.EstadoEmocional.Feliz;
    private bool sentado;
    private Vector3 posicionSentado;
    private float inicioEfectos;   // los efectos empiezan cuando termina de sentarse
    private float inicioSaltito = -1f;
    private bool temblandoAlIrse;
    private ExpresionesPersonaje expresionActual;

    // Subida a la silla (en píxeles), se interpola durante Sentarse/Levantarse
    private int elevacionSillaPx;
    private float elevDesde, elevHasta, elevInicio, elevDuracion;

    #region CICLO DE VIDA

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (animator == null) animator = GetComponent<Animator>();
        colorBase = spriteRenderer.color;
        expresionActual = BuscarExpresiones(animator.runtimeAnimatorController);
    }

    private void LateUpdate()
    {
        if (!sentado) return;
        transform.position = posicionSentado + CalcularDesplazamiento();
        AplicarExpresion();
    }

    #endregion

    #region API (la llama Cliente.cs)

    public void ElegirPersonajeAleatorio()
    {
        if (personajes == null || personajes.Length == 0) return;
        animator.runtimeAnimatorController = personajes[Random.Range(0, personajes.Length)];
        expresionActual = BuscarExpresiones(animator.runtimeAnimatorController);
    }

    public void Caminar(bool caminando)
    {
        animator.SetBool(ParamCaminando, caminando);
    }

    /// <summary>Los sprites miran a la derecha; true = mirar a la izquierda.</summary>
    public void MirarIzquierda(bool izquierda)
    {
        spriteRenderer.flipX = izquierda;
    }

    /// <summary>Llegó a la mesa: Sentarse -> Sentado (sobre la silla), y empieza a esperar.</summary>
    public void Sentarse(Transform puntoDeAsiento)
    {
        // La silla (si la mesa tiene) dice cuánto subir y hacia dónde mirar
        SillaMesa silla = puntoDeAsiento != null ? puntoDeAsiento.GetComponentInParent<SillaMesa>() : null;
        elevacionSillaPx = silla != null ? silla.ElevacionAsientoPx : 0;
        spriteRenderer.flipX = silla != null && silla.MiraIzquierda;

        // Queda exacto en su silla (con su escala real); si no hay silla, en su punto
        Vector3? destino = null;
        if (silla != null && silla.TieneSilla) destino = silla.CalcularPuntoDePies(transform.lossyScale.y);
        else if (puntoDeAsiento != null) destino = puntoDeAsiento.position;
        if (destino.HasValue)
            transform.position = new Vector3(destino.Value.x, destino.Value.y, transform.position.z);

        animator.SetBool(ParamCaminando, false);
        animator.SetBool(ParamSentado, true);

        float duracion = DuracionClip("Sentarse");
        sentado = true;
        posicionSentado = transform.position;
        modo = ModoSentado.Esperando;
        inicioEfectos = Time.time + duracion;
        EmpezarElevacion(0, elevacionSillaPx, duracion);
    }

    /// <summary>La paciencia cambió: color y forma de moverse en la silla.</summary>
    public void CambiarEmocion(Cliente.EstadoEmocional nuevaEmocion)
    {
        emocion = nuevaEmocion;
        if (!colorearPorEmocion) return;

        switch (emocion)
        {
            case Cliente.EstadoEmocional.Feliz: spriteRenderer.color = colorBase; break;
            case Cliente.EstadoEmocional.Impaciente: spriteRenderer.color = colorImpaciente; break;
            case Cliente.EstadoEmocional.Enojado: spriteRenderer.color = colorEnojado; break;
        }
    }

    /// <summary>Recibió su plato: saltito de alegría y luego "mastica".</summary>
    public void EmpezarAComer()
    {
        emocion = Cliente.EstadoEmocional.Feliz;
        spriteRenderer.color = colorBase;
        modo = ModoSentado.Comiendo;
        inicioSaltito = Time.time;
    }

    /// <summary>Se levanta (y si está enojado, primero hace una rabieta). Espera a que termine.</summary>
    public IEnumerator Levantarse()
    {
        if (!sentado)
        {
            animator.SetBool(ParamSentado, false);
            yield break;
        }

        if (emocion == Cliente.EstadoEmocional.Enojado && rabietaAlIrse > 0f)
        {
            temblandoAlIrse = true;
            yield return new WaitForSeconds(rabietaAlIrse);
            temblandoAlIrse = false;
        }

        // Se levanta y baja de la silla a la vez
        modo = ModoSentado.Ninguno;
        float duracion = DuracionClip("Levantarse");
        animator.SetBool(ParamSentado, false);
        EmpezarElevacion(elevacionSillaPx, 0, duracion);
        yield return new WaitForSeconds(duracion);

        // Vuelve a su sitio exacto antes de moverse por la ruta
        sentado = false;
        transform.position = posicionSentado;
    }

    /// <summary>Cambio de nivel: todo vuelve a como apareció.</summary>
    public void Reiniciar()
    {
        if (sentado) transform.position = posicionSentado;

        sentado = false;
        temblandoAlIrse = false;
        modo = ModoSentado.Ninguno;
        emocion = Cliente.EstadoEmocional.Feliz;
        inicioSaltito = -1f;
        elevacionSillaPx = 0;
        EmpezarElevacion(0, 0, 0f);

        spriteRenderer.color = colorBase;
        spriteRenderer.flipX = false;
        animator.SetBool(ParamSentado, false);
        animator.SetBool(ParamCaminando, false);
    }

    #endregion

    #region EXPRESIONES

    private ExpresionesPersonaje BuscarExpresiones(RuntimeAnimatorController controlador)
    {
        if (expresiones == null) return null;
        foreach (ExpresionesPersonaje e in expresiones)
        {
            if (e != null && e.personaje == controlador) return e;
        }
        return null;
    }

    private void AplicarExpresion()
    {
        if (!usarExpresiones || expresionActual == null) return;
        if (modo == ModoSentado.Ninguno && !temblandoAlIrse) return;
        if (Time.time < inicioEfectos) return;

        Sprite cara = ElegirCara();
        if (cara != null) spriteRenderer.sprite = cara;
    }

    private Sprite ElegirCara()
    {
        if (modo == ModoSentado.Comiendo) return expresionActual.feliz;

        switch (emocion)
        {
            case Cliente.EstadoEmocional.Impaciente: return expresionActual.serio;
            case Cliente.EstadoEmocional.Enojado: return expresionActual.enojado;
            default: return expresionActual.feliz;
        }
    }

    #endregion

    #region EFECTOS

    private Vector3 CalcularDesplazamiento()
    {
        float pixel = 1f / pixelesPorUnidad * transform.lossyScale.y;
        float t = Time.time;
        float x = 0f, y = 0f;
        float elevacion = ElevacionActualPx() * pixel;

        if (temblandoAlIrse)
        {
            x = Alternar(t, temblorEnojado) ? pixel : -pixel;
            return new Vector3(x, elevacion, 0f);
        }

        // Mientras corre la animación de sentarse solo sube a la silla
        if (t < inicioEfectos || modo == ModoSentado.Ninguno) return new Vector3(0f, elevacion, 0f);

        if (modo == ModoSentado.Esperando)
        {
            switch (emocion)
            {
                case Cliente.EstadoEmocional.Feliz:
                    y = Alternar(t, respiracionFeliz) ? pixel : 0f;
                    break;
                case Cliente.EstadoEmocional.Impaciente:
                    y = Alternar(t, respiracionImpaciente) ? pixel : 0f;
                    break;
                case Cliente.EstadoEmocional.Enojado:
                    x = Alternar(t, temblorEnojado) ? pixel : -pixel;
                    y = Alternar(t, respiracionImpaciente) ? pixel : 0f;
                    break;
            }
        }
        else if (modo == ModoSentado.Comiendo)
        {
            y = Alternar(t, ritmoMasticar) ? pixel : 0f;

            if (inicioSaltito >= 0f)
            {
                float p = (t - inicioSaltito) / duracionSaltito;
                if (p < 1f)
                    y = Mathf.Round(Mathf.Sin(p * Mathf.PI) * alturaSaltito) * pixel; // en píxeles enteros
                else
                    inicioSaltito = -1f;
            }
        }

        return new Vector3(x, y + elevacion, 0f);
    }

    private void EmpezarElevacion(int desde, int hasta, float duracion)
    {
        elevDesde = desde;
        elevHasta = hasta;
        elevInicio = Time.time;
        elevDuracion = duracion;
    }

    // En píxeles enteros para que no se vea borroso
    private float ElevacionActualPx()
    {
        float p = elevDuracion > 0f ? Mathf.Clamp01((Time.time - elevInicio) / elevDuracion) : 1f;
        return Mathf.Round(Mathf.Lerp(elevDesde, elevHasta, p));
    }

    private static bool Alternar(float tiempo, float intervalo)
    {
        if (intervalo <= 0f) return false;
        return Mathf.FloorToInt(tiempo / intervalo) % 2 == 1;
    }

    // Duración real del clip del personaje actual (respeta los override controllers)
    private float DuracionClip(string prefijo)
    {
        RuntimeAnimatorController controlador = animator.runtimeAnimatorController;
        if (controlador != null)
        {
            foreach (AnimationClip clip in controlador.animationClips)
            {
                if (clip != null && clip.name.StartsWith(prefijo))
                    return clip.length;
            }
        }
        return duracionRespaldo;
    }

    #endregion
}
