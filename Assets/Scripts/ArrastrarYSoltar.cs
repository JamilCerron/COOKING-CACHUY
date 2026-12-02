using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ArrastrarYSoltar : MonoBehaviour, 
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler
{
    private SpriteRenderer spriteRenderer;
    private int sortingOrderInicial;
    [SerializeField] private int prioridadAlArrastrar = 100;

    private BoxCollider2D boxCollider;
    private Transform padreInicial;
    public Vector3 posicionInicial;

    public enum EstadoBloqueado {SinBloqueo, Bloqueado}
    public EstadoBloqueado estadoBloqueoActual = EstadoBloqueado.SinBloqueo;

    [SerializeField] Transform posicionEntrada;

    [Header("AUDIO: SOLO PARA ENTRADAS")]
    [SerializeField] private ReproductorSFX reproductor;
    [SerializeField] private AudioClip clip_SoltarEntradaEnBandeja;

    [SerializeField] private int ordenEntradaServida = 55;
    public static event Action<Transform, Transform> OnHaCaidoEnCasillaEspecial; //AGREGADO DE MANERA TEMPORAL

    private void Awake()
    {
        boxCollider = GetComponent<BoxCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        //if (spriteRenderer != null)
        //{
        //    sortingOrderInicial = spriteRenderer.sortingOrder;
        //}
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (estadoBloqueoActual == EstadoBloqueado.Bloqueado) return;
        posicionInicial = transform.position;
        padreInicial = transform.parent;

        if (spriteRenderer != null)
        {
            sortingOrderInicial = spriteRenderer.sortingOrder;
            spriteRenderer.sortingOrder = sortingOrderInicial + prioridadAlArrastrar;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (estadoBloqueoActual == EstadoBloqueado.Bloqueado) return;
        Vector3 posicion = Camera.main.ScreenToWorldPoint(eventData.position);
        posicion.z = transform.position.z;
        transform.position = posicion;
    }
    public void OnEndDrag(PointerEventData eventData)
    {
        if (estadoBloqueoActual == EstadoBloqueado.Bloqueado) return;

        if (spriteRenderer != null)
        {
            spriteRenderer.sortingOrder = sortingOrderInicial;
        }

        // Se usa la posición del objeto (la misma que usa OverlapPoint), no la del puntero
        Vector2 posPantalla = Camera.main.WorldToScreenPoint(transform.position);
        bool hayBloqueador = ObtenerOrdenBloqueador(posPantalla, out int capaBloq, out int ordenBloq);

        Collider2D[] objetos = Physics2D.OverlapPointAll(transform.position);
        foreach (Collider2D objeto in objetos)
        {
            if (hayBloqueador && !objeto.CompareTag("CasillaEspecial") && BloqueadorCubre(objeto, capaBloq, ordenBloq)) continue;

            if (objeto.CompareTag("BandejaDeCortar") && gameObject.CompareTag("Ingrediente") && gameObject.GetComponent<Ingrediente>().ObtenerEstado()!=Ingrediente.Estado.Cortado)
            {
                objeto.gameObject.GetComponent<TablaDePicar>().EvaluarAnadir(transform);
                return; //CON ESTO EVITAMOS LA LECTURA DE VOLVER A SU POSICION INICIAL SI YA SE HA SOLTADO EN LA BANDEJA DE CORTAR
            }

            else if (objeto.CompareTag("AguaOlla") && gameObject.CompareTag("Ingrediente"))
            {
                objeto.gameObject.GetComponentInParent<Olla>().EvaluarAnadir(GetComponent<Ingrediente>());

            }
            else if (objeto.CompareTag("FondoSarten") && gameObject.CompareTag("Ingrediente"))
            {
                objeto.gameObject.GetComponentInParent<Sarten>().EvaluarAnadir(GetComponent<Ingrediente>());

            }
            else if (objeto.CompareTag("BandejaFinal") && gameObject.CompareTag("Entrada"))
            {
                if (GestorDePlatillos.Instancia.AnadirEntradaAEmplatado(gameObject))
                {
                    reproductor.ReproducirSFX_Corto(clip_SoltarEntradaEnBandeja);
                    GestorInventario.Instancia.ReponerEntradaInfinita(gameObject, padreInicial, posicionInicial);

                    transform.SetParent(null);

                    transform.position = DestinoEntrada();
                    PonerEntradaEncimaDelPlatillo();
                    CambiarEstadoDeBloqueo(EstadoBloqueado.Bloqueado);
                    boxCollider.enabled = true;
                    if (GetComponent<QuitarEntradaServida>() == null)
                        gameObject.AddComponent<QuitarEntradaServida>();
                    return;
                }

                // Rechazada: vuelve a su posición original.
                transform.position = posicionInicial;
                return;
            }

            else if (objeto.CompareTag("ZonaDeTickect") && gameObject.CompareTag("Tickect"))
            {
                GestorDePlatillos.Instancia.IntentarAprobarEmplatado(GetComponent<Ticket>());
            }   

            else if (objeto.CompareTag("CasillaEspecial") && gameObject.CompareTag("Tickect"))
            {
                Debug.Log("Ha caido en casilla especial");
                OnHaCaidoEnCasillaEspecial?.Invoke(transform, padreInicial);
                return;
            }
        }

        transform.position = posicionInicial;
    }

    private Vector3 DestinoEntrada()
    {
        foreach (MarcadorPunto marca in FindObjectsByType<MarcadorPunto>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (marca.vigila != MarcadorPunto.QueVigila.EntradaServida) continue;
            Vector3 p = marca.transform.position;
            p.z = transform.position.z;
            return p;
        }
        return posicionEntrada.position;
    }

    private void PonerEntradaEncimaDelPlatillo()
    {
        foreach (SpriteRenderer sr in GetComponentsInChildren<SpriteRenderer>(true))
            sr.sortingOrder = ordenEntradaServida;

        foreach (Canvas canvas in GetComponentsInChildren<Canvas>(true))
        {
            canvas.overrideSorting = true;
            canvas.sortingOrder = ordenEntradaServida + 1;
        }
    }

    public void SoltarCorrectamente()
    {
        transform.SetParent(null);  
    }

    public void CambiarEstadoDeBloqueo(EstadoBloqueado nuevoEstado)
    {
        estadoBloqueoActual = nuevoEstado;

        if (estadoBloqueoActual == EstadoBloqueado.Bloqueado)
        {
            boxCollider.enabled = false;
        }

        else
        {
            boxCollider.enabled = true;
        }
    }

    public void IniciarBloqueo()
    {
        CambiarEstadoDeBloqueo(EstadoBloqueado.Bloqueado);
    }

    public void Desbloquear()
    {
        CambiarEstadoDeBloqueo(EstadoBloqueado.SinBloqueo);
    }


    private bool ObtenerOrdenBloqueador(Vector2 posicionPantalla, out int capa, out int orden)
    {
        capa = 0; orden = 0;

        var datos = new PointerEventData(EventSystem.current) { position = posicionPantalla };
        var resultados = new List<RaycastResult>();
        EventSystem.current.RaycastAll(datos, resultados);

        foreach (var r in resultados)
        {
            if (!r.gameObject.CompareTag("Bloqueador")) continue;

            Canvas canvas = r.gameObject.GetComponentInParent<Canvas>();
            if (canvas == null) continue;
            if (!canvas.overrideSorting) canvas = canvas.rootCanvas;

            capa = SortingLayer.GetLayerValueFromID(canvas.sortingLayerID);
            orden = canvas.sortingOrder;
            return true;
        }
        return false;
    }

    private bool BloqueadorCubre(Collider2D col, int capaBloq, int ordenBloq)
    {
        SpriteRenderer sr = col.GetComponentInParent<SpriteRenderer>();
        if (sr == null) return true; // sin sprite no se puede comparar: se considera bloqueado

        int capaSprite = SortingLayer.GetLayerValueFromID(sr.sortingLayerID);
        if (capaSprite != capaBloq) return capaSprite < capaBloq;
        return sr.sortingOrder <= ordenBloq; // en empate, gana el bloqueador
    }
}
