using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System;
using UnityEngine.Rendering;
using Unity.VisualScripting;

public class ClienteSpwan : MonoBehaviour
{
    [Header("SPAWN")]
    [SerializeField] private List<Transform> spawnsTrf;
    [SerializeField] private List<GameObject> clientesBaseNivel;
    [SerializeField] private int intervaloMinimo = 2;
    [SerializeField] private int intervaloMaximo = 8;
    [SerializeField] private List<GameObject> activos;

    [Header("MESAS")]
    [SerializeField] private List<Transform> mesasObjetivo;
    private List<Transform> mesasAsignadas = new List<Transform>();

    [Header("SOLO LECTURA")]
    [SerializeField] private int nivelActual = 1;

    private Coroutine corrutinaSpawn;

    [Header("TUTORIAL")]
    [SerializeField] private int cantidadMaxima = 6;
    public event Action<SpriteRenderer> OnPrimeraMesaActiva;
    SortingGroup sortingGroup;
    private int numero = 0;


    private void Start()
    {
        EmpezarNivelActual();
    }
    private void OnEnable()
    {
        Cliente.OnClienteDestruido += RemoverCliente; 
    }
    private void OnDisable()
    {
        Cliente.OnClienteDestruido -= RemoverCliente;
    }

    private void EmpezarNivelActual()
    {
        corrutinaSpawn = StartCoroutine(Spawn());
    }

    private IEnumerator Spawn()
    {
        while (true)
        {
            yield return new WaitUntil(() => activos.Count < cantidadMaxima && mesasAsignadas.Count < mesasObjetivo.Count);

            yield return new WaitForSeconds(UnityEngine.Random.Range(intervaloMinimo, intervaloMaximo + 1));
            List<Transform> mesasDisponibles = new List<Transform>(mesasObjetivo);

            foreach (Transform mesaAsignada in mesasAsignadas)
            {
                mesasDisponibles.Remove(mesaAsignada);
            }

            int indice = UnityEngine.Random.Range(0, mesasDisponibles.Count);

            Transform mesaTrf = mesasDisponibles[indice];
            int numeroMesa = mesasObjetivo.IndexOf(mesaTrf) + 1;

            Transform spawn = spawnsTrf[UnityEngine.Random.Range(0, spawnsTrf.Count)];

            GameObject cliente = Instantiate(clientesBaseNivel[nivelActual - 1], spawn.position, spawn.rotation);
            cliente.GetComponent<Cliente>().Configurar(mesaTrf, numeroMesa);

            mesasAsignadas.Add(mesaTrf);
            activos.Add(cliente);
            GameObject mesaObject = mesaTrf.parent.gameObject;
            Mesa mesa = mesaObject.GetComponent<Mesa>();
            mesa.cliente = cliente.GetComponent<Cliente>();

            //TUTORIAL
            if (numero == 0)
            {
                indice++;
                SpriteRenderer mesaSpr = mesaObject.GetComponent<SpriteRenderer>();
                sortingGroup = mesaObject.GetComponentInChildren<SortingGroup>();
                sortingGroup.sortingOrder = 10;

                OnPrimeraMesaActiva?.Invoke(mesaSpr);
            }

        }
    }

    private void CancelarSpawn()
    {
        StopCoroutine(corrutinaSpawn);
        corrutinaSpawn = null;
    }

    public void EmpezarSiguienteNivel(int valor)
    {
        CancelarSpawn();
        nivelActual++;
        EmpezarNivelActual();
    }

    //TUTORIAL

    public IEnumerator CambiarLimite()
    {
        cantidadMaxima = 1;
        yield return new WaitUntil(() => !GameManager.Instancia.enTutorial);
        sortingGroup.sortingOrder = 4;
        cantidadMaxima = 6;
    }

    private void RemoverCliente(GameObject cliente, Transform mesa)
    {
        activos.Remove(cliente);
        mesasAsignadas.Remove(mesa);

        Mesa m = mesa.parent.GetComponent<Mesa>();
        if (m != null && m.cliente != null && m.cliente.gameObject == cliente)
            m.cliente = null;
    }
}
