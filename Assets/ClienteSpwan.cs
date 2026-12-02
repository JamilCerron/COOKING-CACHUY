using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System;
using UnityEngine.Rendering;

public class ClienteSpwan : MonoBehaviour
{
    [Header("SPAWN")]
    [SerializeField] private List<Transform> spawnsTrf;
    [SerializeField] private int intervaloMinimo = 2;
    [SerializeField] private int intervaloMaximo = 8;
    [SerializeField] private int cantidadMaxima = 6;
    [SerializeField] private List<GameObject> activos;

    [Header("MESAS")]
    [SerializeField] private List<Transform> mesasObjetivo;
    private List<Transform> mesasAsignadas = new List<Transform>();

    // Lo asigna ConfiguracionNivel (GameManager.niveles).
    private GameObject prefabClienteNivel;

    private Coroutine corrutinaSpawn;

    [Header("TUTORIAL")]
    [SerializeField] private GameObject clienteTutorialPrefab;
    public event Action<SpriteRenderer> OnPrimeraMesaActiva;
    private SortingGroup sortingGroup;
    private bool clienteTutorialSpawneado = false;
    private int cantidadMaximaOriginal;

    [Header("AUDIO")]
    [SerializeField] private ReproductorSFX reproductor;
    [SerializeField] private AudioClip clip_pedidoEntregado;
    [SerializeField] private AudioClip clip_cobrandoPedido;
    [SerializeField] private AudioClip clip_tomandoPedido;
    [SerializeField] private AudioClip clip_impaciente;

    [Header("AMBIENTE")]
    [SerializeField] private ReproductorMusica reproductorMusica;
    [SerializeField] private int clientesMinimosParaAmbiente = 3; // más de 2 clientes

    #region CICLO DE VIDA

    private void Awake()
    {
        cantidadMaximaOriginal = cantidadMaxima;
    }

    private void Start()
    {
        if (GameManager.Instancia != null)
        {
            prefabClienteNivel = GameManager.Instancia.NivelActual.prefabCliente;
            GameManager.Instancia.OnNivelCargado += AplicarNivel;
            GameManager.Instancia.OnLimpiarPartida += LimpiarPartida;
        }
    }

    private void OnEnable()
    {
        Cliente.OnClienteDestruido += RemoverCliente;
    }

    private void OnDisable()
    {
        Cliente.OnClienteDestruido -= RemoverCliente;
    }

    private void OnDestroy()
    {
        if (GameManager.Instancia != null)
        {
            GameManager.Instancia.OnNivelCargado -= AplicarNivel;
            GameManager.Instancia.OnLimpiarPartida -= LimpiarPartida;
        }
    }

    #endregion

    #region NIVELES

    // Se llama cada vez que el GameManager carga un nivel (siguiente, reinicio o fin de tutorial).
    private void AplicarNivel(ConfiguracionNivel nivel)
    {
        prefabClienteNivel = nivel.prefabCliente;

        CancelarSpawn();
        EliminarTodosLosClientes();
        EmpezarNivelActual();
    }

    private void EliminarTodosLosClientes()
    {
        foreach (GameObject cliente in new List<GameObject>(activos))
        {
            if (cliente != null)
                Destroy(cliente);
        }

        activos.Clear();
        mesasAsignadas.Clear();
        ActualizarAmbiente();

        for (int i = 0; i < mesasObjetivo.Count; i++)
        {
            Mesa mesa = mesasObjetivo[i].parent.GetComponent<Mesa>();

            if (mesa != null)
                mesa.cliente = null;

            Cliente.NotificarMesaDisponible(i + 1);
        }
    }

    #endregion

    #region SPAWN

    private void EmpezarNivelActual()
    {
        corrutinaSpawn = StartCoroutine(Spawn());
    }

    private void CancelarSpawn()
    {
        if (corrutinaSpawn == null)
            return;

        StopCoroutine(corrutinaSpawn);
        corrutinaSpawn = null;
    }

    private IEnumerator Spawn()
    {
        while (true)
        {
            yield return new WaitUntil(() =>
                activos.Count < cantidadMaxima &&
                mesasAsignadas.Count < mesasObjetivo.Count &&
                (!TutorialManager.Instancia.enTutorial || !clienteTutorialSpawneado)
            );

            yield return new WaitForSeconds(UnityEngine.Random.Range(intervaloMinimo, intervaloMaximo + 1));

            // Verificación extra tras la espera por si el estado cambió
            if (TutorialManager.Instancia.enTutorial && clienteTutorialSpawneado)
                continue;

            List<Transform> mesasDisponibles = new List<Transform>(mesasObjetivo);

            foreach (Transform mesaAsignada in mesasAsignadas)
            {
                mesasDisponibles.Remove(mesaAsignada);
            }

            int indice = UnityEngine.Random.Range(0, mesasDisponibles.Count);

            Transform mesaTrf = mesasDisponibles[indice];
            int numeroMesa = mesasObjetivo.IndexOf(mesaTrf) + 1;

            Transform spawn = spawnsTrf[UnityEngine.Random.Range(0, spawnsTrf.Count)];

            // Elegir prefab según si está en tutorial o en juego normal
            bool esTutorial = TutorialManager.Instancia.enTutorial;
            GameObject prefabAInstanciar = (esTutorial && clienteTutorialPrefab != null)
                ? clienteTutorialPrefab
                : prefabClienteNivel;

            GameObject cliente = Instantiate(prefabAInstanciar, spawn.position, spawn.rotation);
            cliente.GetComponent<Cliente>().Configurar(mesaTrf, numeroMesa, reproductor, clip_pedidoEntregado,
                clip_cobrandoPedido, clip_tomandoPedido, clip_impaciente);

            mesasAsignadas.Add(mesaTrf);
            activos.Add(cliente);
            ActualizarAmbiente();

            GameObject mesaObject = mesaTrf.parent.gameObject;
            Mesa mesa = mesaObject.GetComponent<Mesa>();
            mesa.cliente = cliente.GetComponent<Cliente>();

            // TUTORIAL (solo para el único cliente del tutorial)
            if (esTutorial && !clienteTutorialSpawneado)
            {
                clienteTutorialSpawneado = true;
                SpriteRenderer mesaSpr = mesaObject.GetComponent<SpriteRenderer>();
                sortingGroup = mesaObject.GetComponentInChildren<SortingGroup>();
                if (sortingGroup != null)
                    sortingGroup.sortingOrder = 10;

                OnPrimeraMesaActiva?.Invoke(mesaSpr);
            }
        }
    }

    private void RemoverCliente(GameObject cliente, Transform mesa)
    {
        activos.Remove(cliente);
        mesasAsignadas.Remove(mesa);
        ActualizarAmbiente();

        Mesa m = mesa.parent.GetComponent<Mesa>();
        if (m != null && m.cliente != null && m.cliente.gameObject == cliente)
            m.cliente = null;
    }

    private void LimpiarPartida()
    {
        StopAllCoroutines();
        corrutinaSpawn = null;

        EliminarTodosLosClientes();

        clienteTutorialSpawneado = false;
        cantidadMaxima = cantidadMaximaOriginal;

        if (sortingGroup != null)
        {
            sortingGroup.sortingOrder = 4;
            sortingGroup = null;
        }
    }

    #endregion

    #region AMBIENTE

    private void ActualizarAmbiente()
    {
        if (reproductorMusica == null)
            return;

        if (activos.Count >= clientesMinimosParaAmbiente)
            reproductorMusica.ReproducirAmbiente();
        else
            reproductorMusica.DetenerAmbiente();
    }

    #endregion

    #region TUTORIAL

    public IEnumerator CambiarLimite()
    {
        cantidadMaxima = 1;

        if (corrutinaSpawn == null)
            EmpezarNivelActual();

        yield return new WaitUntil(() => !TutorialManager.Instancia.enTutorial);

        if (sortingGroup != null)
            sortingGroup.sortingOrder = 4;

        cantidadMaxima = cantidadMaximaOriginal;
    }

    #endregion
}