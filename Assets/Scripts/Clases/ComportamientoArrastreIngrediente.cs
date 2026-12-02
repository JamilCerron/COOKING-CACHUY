using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ComportamientoArrastreIngrediente : MonoBehaviour, IComportamientoArrastre
{
    [SerializeField] private InventarioReceptivo inventarioReceptivo;

    private Vector3 posicionInicial;
    private Transform posicionOriginalInventario;
    private Transform padreOriginal;
    private Transform posicionOrigenInicial;

    [Header("AUDIO")]
    [SerializeField] private ReproductorSFX reproductor;
    [SerializeField] private AudioClip clip_AlMoverDeSuRecipienteBase;

    private bool enRecipienteBase = true;


    private void Awake()
    {
        Ingrediente ingrediente = GetComponent<Ingrediente>();

        if (ingrediente != null &&
            (ingrediente.tipoIngrediente == Ingrediente.TipoIngrediente.Papa ||
             ingrediente.tipoIngrediente == Ingrediente.TipoIngrediente.Higado))
        {
            posicionOrigenInicial = transform.parent;
        }
    }
    public void AlIniciarArrastre()
    {
        // Primero se guarda el estado, para que nada dependa del sonido
        posicionInicial = transform.position;

        Transform nuevoPadre = transform.parent;

        if (nuevoPadre != null && nuevoPadre.name != "PuntoDeColocacion")
        {
            padreOriginal = nuevoPadre;
        }

        Debug.Log($"Padre conservado: {padreOriginal}");

        if (inventarioReceptivo != null)
        {
            posicionOriginalInventario = transform.parent;
            inventarioReceptivo.RetirarElemento(transform);
        }

        // SFX al sacarlo de su recipiente base
        if (enRecipienteBase && reproductor != null && clip_AlMoverDeSuRecipienteBase != null)
        {
            reproductor.ReproducirSFX_Corto(clip_AlMoverDeSuRecipienteBase);
        }
    }

    public void AlSoltar(IReceptorArrastre receptor)
    {
        if (receptor is Component componenteReceptor && BloqueadorCubreReceptor(componenteReceptor))
        {
            RestaurarOrigen();
            return;
        }
        // CASO 1: recuperar la casilla original.
        if (receptor is InventarioReceptivo inventarioDestino &&
            inventarioDestino == inventarioReceptivo &&
            inventarioDestino.RestaurarEnPosicion(
                transform, posicionOriginalInventario))
        {
            return;
        }

        // CASO 2: el receptor acepta el ingrediente.
        if (receptor != null && receptor.ProcesarObjeto(transform))
        {
            if (receptor is Tacho)
            {
                Ingrediente ingrediente = GetComponent<Ingrediente>();

                Transform destinoReposicion = padreOriginal;

                if (ingrediente != null &&
                    (ingrediente.tipoIngrediente == Ingrediente.TipoIngrediente.Papa ||
                     ingrediente.tipoIngrediente == Ingrediente.TipoIngrediente.Higado))
                {
                    destinoReposicion = posicionOrigenInicial;
                }

                GestorInventario.Instancia.ReponerIngredienteInfinito(
                    gameObject, destinoReposicion, true);
            }
            else if (receptor is TablaDePicar || receptor is Cocinador)
            {
                GestorInventario.Instancia.ReponerIngredienteInfinito(gameObject, padreOriginal, false);
            }

            enRecipienteBase = false; // ya salió de su recipiente base

            inventarioReceptivo = receptor as InventarioReceptivo;

            posicionOriginalInventario = inventarioReceptivo != null
                ? transform.parent
                : null;

            return;
        }

        // CASO 3: el receptor rechaza el ingrediente.
        if (receptor != null)
        {
            RestaurarOrigen();
            return;
        }

        // CASO 4: se suelta fuera de un receptor.
        if (inventarioReceptivo != null)
        {
            RestaurarEnInventarioAnterior();
            return;
        }

        // CASO 5: el ingrediente estaba libre.
        RestaurarPosicionInicial();

        transform.position = posicionInicial;
    }

    private void RestaurarOrigen()
    {
        if (inventarioReceptivo != null)
        {
            RestaurarEnInventarioAnterior();
            return;
        }

        RestaurarPosicionInicial();
    }

    private void RestaurarEnInventarioAnterior()
    {
        if (inventarioReceptivo.RestaurarEnPosicion(
            transform, posicionOriginalInventario))
        {
            return;
        }

        if (!inventarioReceptivo.EvaluarAnadir(transform))
        {
            RestaurarPosicionInicial();
        }
    }

    private void RestaurarPosicionInicial()
    {
        transform.position = posicionInicial;
    }


    //TUTORIAL
    private bool BloqueadorCubreReceptor(Component receptor)
    {
        if (EventSystem.current == null || Camera.main == null) return false;

        // Mismo punto que usa la física: la posición del objeto arrastrado
        Vector2 posPantalla = Camera.main.WorldToScreenPoint(transform.position);
        var datos = new PointerEventData(EventSystem.current) { position = posPantalla };

        var resultados = new List<RaycastResult>();
        EventSystem.current.RaycastAll(datos, resultados);

        foreach (RaycastResult r in resultados)
        {
            if (r.gameObject.GetComponentInParent<Bloqueador>() == null) continue;

            Canvas canvas = r.gameObject.GetComponentInParent<Canvas>();
            if (canvas == null) continue;
            if (!canvas.overrideSorting) canvas = canvas.rootCanvas;

            int capaBloq = SortingLayer.GetLayerValueFromID(canvas.sortingLayerID);
            int ordenBloq = canvas.sortingOrder;

            SpriteRenderer sr = receptor.GetComponentInParent<SpriteRenderer>();
            if (sr == null) return true; // sin sprite no se puede comparar: se bloquea

            int capaSprite = SortingLayer.GetLayerValueFromID(sr.sortingLayerID);
            if (capaSprite != capaBloq) return capaSprite < capaBloq;
            return sr.sortingOrder <= ordenBloq; // en empate gana el bloqueador
        }

        return false; // no hay bloqueador sobre ese punto
    }
}