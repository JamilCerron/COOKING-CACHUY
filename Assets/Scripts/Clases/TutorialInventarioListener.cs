using System;
using System.Linq;
using UnityEngine;

public class TutorialInventarioListener : MonoBehaviour
{
    [SerializeField] private InventarioConColocaciones inventario;

    public event Action OnInventarioLleno;
    public event Action OnIngredienteAnadido;
    public event Action<SpriteRenderer, Canvas> OnPrimerTiketAnadido;
    public event Action<SpriteRenderer, Canvas> OnSegundoTiketAnadido;

    private int contadorTiket;

    private void OnEnable()
    {
        if (inventario != null)
            inventario.OnObjetoAnadido += EvaluarReglasTutorial;
    }

    private void OnDisable()
    {
        if (inventario != null)
            inventario.OnObjetoAnadido -= EvaluarReglasTutorial;
    }

    private void EvaluarReglasTutorial(Transform objeto)
    {
        if (objeto != null && objeto.GetComponent<Ingrediente>() != null)
            OnIngredienteAnadido?.Invoke();
        VerificarIngredientes();
        VerificarTicket(objeto);
    }

    private void VerificarIngredientes()
    {
        bool contienePapa = inventario.ElementosAlmacenados.Any(
            e => e != null &&
            e.TryGetComponent(out Ingrediente ing) &&
            ing.tipoIngrediente == Ingrediente.TipoIngrediente.Papa);

        bool contieneHigado = inventario.ElementosAlmacenados.Any(
            e => e != null &&
            e.TryGetComponent(out Ingrediente ing) &&
            ing.tipoIngrediente == Ingrediente.TipoIngrediente.Higado);

        if (contienePapa && contieneHigado)
        {
            OnInventarioLleno?.Invoke();
        }
    }

    private void VerificarTicket(Transform objeto)
    {
        if (!objeto.TryGetComponent<Ticket>(out _)) return;

        SpriteRenderer spriteTiket = objeto.GetComponentInChildren<SpriteRenderer>(true);
        Canvas canvasTiket = objeto.GetComponentInChildren<Canvas>(true);

        if (spriteTiket == null || canvasTiket == null)
        {
            Debug.LogWarning("El ticket no tiene SpriteRenderer o Canvas asignado.");
            return;
        }

        if (contadorTiket == 0)
        {
            contadorTiket++;
            OnPrimerTiketAnadido?.Invoke(spriteTiket, canvasTiket);
        }
        else if (contadorTiket == 1)
        {
            contadorTiket++;
            OnSegundoTiketAnadido?.Invoke(spriteTiket, canvasTiket);
        }
    }
}