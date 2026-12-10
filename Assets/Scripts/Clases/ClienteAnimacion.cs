using System.Collections;
using UnityEngine;
[RequireComponent(typeof(SpriteRenderer))]
public class ClienteAnimacion : MonoBehaviour
{
    private enum ModoSentado { Ninguno, Esperando, Comiendo }

    [Header("PERSONAJES")]
    [SerializeField] private Animator animator;
    [Tooltip("Se elige uno al azar al aparecer (Chico, Señor, Chica, Abuelito, Chica2).")]
    [SerializeField] private RuntimeAnimatorController[] personajes;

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
    private float inicioEfectos;
    private float inicioSaltito = -1f;
    private bool temblandoAlIrse;
    private int elevacionSillaPx;
    private float elevDesde, elevHasta, elevInicio, elevDuracion;

    #region CICLO DE VIDA

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (animator == null) animator = GetComponent<Animator>();
        colorBase = spriteRenderer.color;
    }

    private void LateUpdate()
    {
        if (!sentado) return;
        transform.position = posicionSentado + CalcularDesplazamiento();
    }

    #endregion

    #region API (la llama Cliente.cs)

    public void ElegirPersonajeAleatorio()
    {
        if (personajes == null || personajes.Length == 0) return;
        animator.runtimeAnimatorController = personajes[Random.Range(0, personajes.Length)];
    }

    public void Caminar(bool caminando)
    {
        animator.SetBool(ParamCaminando, caminando);
    }
    public void MirarIzquierda(bool izquierda)
    {
        spriteRenderer.flipX = izquierda;
    }
    public void Sentarse(Transform puntoDeAsiento)
    {
        SillaMesa silla = puntoDeAsiento != null ? puntoDeAsiento.GetComponentInParent<SillaMesa>() : null;
        elevacionSillaPx = silla != null ? silla.ElevacionAsientoPx : 0;
        spriteRenderer.flipX = silla != null && silla.MiraIzquierda;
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
    public void EmpezarAComer()
    {
        emocion = Cliente.EstadoEmocional.Feliz;
        spriteRenderer.color = colorBase;
        modo = ModoSentado.Comiendo;
        inicioSaltito = Time.time;
    }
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
        modo = ModoSentado.Ninguno;
        float duracion = DuracionClip("Levantarse");
        animator.SetBool(ParamSentado, false);
        EmpezarElevacion(elevacionSillaPx, 0, duracion);
        yield return new WaitForSeconds(duracion);
        sentado = false;
        transform.position = posicionSentado;
    }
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
                    y = Mathf.Round(Mathf.Sin(p * Mathf.PI) * alturaSaltito) * pixel;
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
