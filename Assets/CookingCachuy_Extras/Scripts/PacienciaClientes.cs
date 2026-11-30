using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

/// Si nadie atiende a un cliente que está "¡Listo para pedir!", se impacienta,
/// se enoja y al final se va.
/// NO modifica Cliente.cs: lee y cambia su estado igual que EmocionMesa.
///
/// Ponlo UNA vez en cualquier objeto de la escena (por ejemplo en el GameManager).
public class PacienciaClientes : MonoBehaviour
{
    [Tooltip("Segundos que espera para que le tomen el pedido antes de irse.")]
    public float tiempoMaximo = 25f;
    [Tooltip("A los cuántos segundos se pone impaciente.")]
    public float impacienteDesde = 10f;
    [Tooltip("A los cuántos segundos se enoja.")]
    public float enojadoDesde = 18f;
    [Tooltip("Al tomarle el pedido vuelve a estar feliz (la espera del plato empieza de cero).")]
    public bool felizAlOrdenar = true;
    [Tooltip("Durante el tutorial los clientes esperan sin irse.")]
    public bool pausarEnTutorial = true;

    static readonly FieldInfo campoEmocion =
        typeof(Cliente).GetField("estadoEmocionalActual", BindingFlags.Instance | BindingFlags.NonPublic);
    static readonly MethodInfo metodoCambiarEstado =
        typeof(Cliente).GetMethod("CambiarEstado", BindingFlags.Instance | BindingFlags.NonPublic);

    readonly Dictionary<Cliente, float> esperando = new Dictionary<Cliente, float>();
    readonly List<Cliente> borrar = new List<Cliente>();
    float proximaBusqueda;
    Cliente[] clientes = new Cliente[0];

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
                    esperando.Remove(c);   // ya ordenó (o se fue)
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
                metodoCambiarEstado?.Invoke(c, new object[] { Cliente.EstadoEspera.Saliendo });   // Cliente.Salir() hace el resto
            }
            else if (t >= enojadoDesde) PonerEmocion(c, Cliente.EstadoEmocional.Enojado);
            else if (t >= impacienteDesde) PonerEmocion(c, Cliente.EstadoEmocional.Impaciente);
        }

        // limpiar clientes destruidos
        borrar.Clear();
        foreach (var k in esperando.Keys) if (k == null) borrar.Add(k);
        foreach (var k in borrar) esperando.Remove(k);
    }

    static void PonerEmocion(Cliente c, Cliente.EstadoEmocional e)
    {
        if (campoEmocion == null) return;
        if ((Cliente.EstadoEmocional)campoEmocion.GetValue(c) != e) campoEmocion.SetValue(c, e);
    }
}
