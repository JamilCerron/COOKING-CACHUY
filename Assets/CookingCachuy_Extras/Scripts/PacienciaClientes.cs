using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public class PacienciaClientes : MonoBehaviour
{
    public float tiempoMaximo = 25f;
    public float impacienteDesde = 10f;
    public float enojadoDesde = 18f;
    public bool felizAlOrdenar = true;
    public bool pausarEnTutorial = true;

    static readonly FieldInfo campoEmocion =
        typeof(Cliente).GetField("estadoEmocionalActual", BindingFlags.Instance | BindingFlags.NonPublic);
    static readonly MethodInfo metodoCambiarEstado =
        typeof(Cliente).GetMethod("CambiarEstado", BindingFlags.Instance | BindingFlags.NonPublic);

    readonly Dictionary<Cliente, float> esperando = new Dictionary<Cliente, float>();
    readonly List<Cliente> borrar = new List<Cliente>();
    float proximaBusqueda;
    Cliente[] clientes = new Cliente[0];

    [Header("AUDIO")]
    [SerializeField] private ReproductorSFX reproductor;
    [SerializeField] private AudioClip clip_impaciente;

    float tiempoMaximoBase, impacienteBase, enojadoBase;
    bool basesGuardadas;

    public void UsarEsperaDelNivel(float segundos)
    {
        if (!basesGuardadas)
        {
            tiempoMaximoBase = tiempoMaximo;
            impacienteBase = impacienteDesde;
            enojadoBase = enojadoDesde;
            basesGuardadas = true;
        }

        if (segundos <= 0f || tiempoMaximoBase <= 0f)
        {
            tiempoMaximo = tiempoMaximoBase;
            impacienteDesde = impacienteBase;
            enojadoDesde = enojadoBase;
            return;
        }

        float k = segundos / tiempoMaximoBase;
        tiempoMaximo = segundos;
        impacienteDesde = impacienteBase * k;
        enojadoDesde = enojadoBase * k;
    }

    void Awake()
    {
        if (campoEmocion == null || metodoCambiarEstado == null)
            Debug.LogWarning("PacienciaClientes: no encontré 'estadoEmocionalActual' o 'CambiarEstado' en Cliente. ¿Les cambiaron el nombre?");
    }

    void Update()
    {
        if (Time.time >= proximaBusqueda)
        {
            proximaBusqueda = Time.time + 0.25f;
            clientes = FindObjectsByType<Cliente>(FindObjectsSortMode.None);
        }

        if (pausarEnTutorial && TutorialManager.Instancia != null && TutorialManager.Instancia.enTutorial) return;

        foreach (var c in clientes)
        {
            if (c == null || !c.isActiveAndEnabled) continue;
            bool listo = c.ObtenerEstadoEspera() == Cliente.EstadoEspera.ListoParaOrdenar;

            if (!listo)
            {
                if (esperando.ContainsKey(c))
                {
                    esperando.Remove(c);
                    if (felizAlOrdenar && c.ObtenerEstadoEspera() == Cliente.EstadoEspera.EsperandoPlatillo)
                        PonerEmocion(c, Cliente.EstadoEmocional.Feliz);
                }
                continue;
            }

            esperando.TryGetValue(c, out float t);
            t += Time.deltaTime;
            esperando[c] = t;

            if (t >= tiempoMaximo)
            {
                esperando.Remove(c);
                metodoCambiarEstado?.Invoke(c, new object[] { Cliente.EstadoEspera.Saliendo });
            }
            else if (t >= enojadoDesde) PonerEmocion(c, Cliente.EstadoEmocional.Enojado);
            else if (t >= impacienteDesde) PonerEmocion(c, Cliente.EstadoEmocional.Impaciente);
        }

        borrar.Clear();
        foreach (var k in esperando.Keys) if (k == null) borrar.Add(k);
        foreach (var k in borrar) esperando.Remove(k);
    }

    void PonerEmocion(Cliente c, Cliente.EstadoEmocional e)
    {
        if (campoEmocion == null) return;
        if ((int)(Cliente.EstadoEmocional)campoEmocion.GetValue(c) < (int)e)
        {
            campoEmocion.SetValue(c, e);
            if (e == Cliente.EstadoEmocional.Impaciente && reproductor != null && clip_impaciente != null)
                reproductor.ReproducirSFX_Corto(clip_impaciente);
        }
    }
}
