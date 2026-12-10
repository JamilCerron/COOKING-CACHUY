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
    [SerializeField] private AudioClip clip_globoPedido;

    [Header("AMBIENTE")]
    [SerializeField] private ReproductorMusica reproductorMusica;
    [SerializeField] private int clientesMinimosParaAmbiente = 3;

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
            AplicarPaciencia(GameManager.Instancia.NivelActual);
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

    private void AplicarNivel(ConfiguracionNivel nivel)
    {
        prefabClienteNivel = nivel.prefabCliente;
        AplicarPaciencia(nivel);

        CancelarSpawn();
        EliminarTodosLosClientes();
        EmpezarNivelActual();
    }

    private void AplicarPaciencia(ConfiguracionNivel nivel)
    {
        PacienciaClientes paciencia = FindFirstObjectByType<PacienciaClientes>();
        if (paciencia != null && nivel != null) paciencia.UsarEsperaDelNivel(nivel.esperaParaPedir);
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
                (!TutorialManager.Instancia.enTutorial || !clienteTutorialSpawneado) &&
                TutorialManager.Instancia.PermiteClientes &&
                LocalAbierto()
            );

            yield return new WaitForSeconds(UnityEngine.Random.Range(intervaloMinimo, intervaloMaximo + 1));

            if (TutorialManager.Instancia.enTutorial && clienteTutorialSpawneado)
                continue;

            if (!LocalAbierto() || activos.Count >= cantidadMaxima || mesasAsignadas.Count >= mesasObjetivo.Count)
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

            bool esTutorial = TutorialManager.Instancia.enTutorial;
            GameObject prefabAInstanciar = (esTutorial && clienteTutorialPrefab != null)
                ? clienteTutorialPrefab
                : prefabClienteNivel;

            GameObject cliente = Instantiate(prefabAInstanciar, spawn.position, spawn.rotation);
            if (!esTutorial && GameManager.Instancia != null && GameManager.Instancia.TotalNiveles > 0)
                cliente.GetComponent<Cliente>().EstablecerEsperaPlatillo(GameManager.Instancia.NivelActual.esperaComida);
            cliente.GetComponent<Cliente>().Configurar(mesaTrf, numeroMesa, reproductor, clip_pedidoEntregado,
                clip_cobrandoPedido, clip_tomandoPedido, clip_impaciente,clip_globoPedido);

            mesasAsignadas.Add(mesaTrf);
            activos.Add(cliente);
            ActualizarAmbiente();

            GameObject mesaObject = mesaTrf.parent.gameObject;
            Mesa mesa = mesaObject.GetComponent<Mesa>();
            mesa.cliente = cliente.GetComponent<Cliente>();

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

    private static bool LocalAbierto()
    {
        if (TutorialManager.Instancia != null && TutorialManager.Instancia.enTutorial)
            return true;
        SistemaTemporizadorDeJuego temporizador = SistemaTemporizadorDeJuego.Instancia;
        return temporizador == null || temporizador.ActivarTemporizador;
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