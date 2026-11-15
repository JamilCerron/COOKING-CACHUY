using System;
using System.Collections.Generic;
using UnityEngine;

public class GestorInventario : MonoBehaviour
{
    #region Singleton

    public static GestorInventario Instancia;

    private void Awake()
    {
        if (Instancia == null)
        {
            Instancia = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    #endregion

    #region Referencias del inventario

    [Header("Inventario de ingredientes")]

    public Transform Rejilla;

    public List<Transform> posicionesRejilla = new List<Transform>();

    [Header("Posiciones por estación")]

    public List<Transform> posicionesInventarioCorte = new List<Transform>();
    public List<Transform> posicionesInventarioOlla_Sarten = new List<Transform>();
    public List<Transform> posicionesInventarioEnsamblado = new List<Transform>();

    #endregion

    #region Eventos

    // Tutorial
    public event Action<SpriteRenderer> OnPapaRepuesta;
    public event Action<SpriteRenderer> OnHigadoRespuesto;

    #endregion

    #region Reposición de ingredientes

    public void ReponerIngredienteInfinito(
        GameObject ingredienteUsado,
        Transform padreOriginal,
        bool fueAlTacho)
    {
        if (padreOriginal == null)
        {
            Debug.LogWarning("No hay padre. Se cancela la reposición.");
            return;
        }

        Ingrediente ingredienteUsadoScript =
            ingredienteUsado.GetComponent<Ingrediente>();

        bool esPapaOHigadoAlTacho =
            fueAlTacho &&
            ingredienteUsadoScript != null &&
            (ingredienteUsadoScript.tipoIngrediente == Ingrediente.TipoIngrediente.Papa ||
             ingredienteUsadoScript.tipoIngrediente == Ingrediente.TipoIngrediente.Higado);

        Debug.Log($"Padre recibido: {padreOriginal.name}");
        Debug.Log($"El bool tiene este valor: {fueAlTacho}");

        bool perteneceAEstacion =
            posicionesInventarioCorte.Contains(padreOriginal) ||
            posicionesInventarioOlla_Sarten.Contains(padreOriginal);

        if (!perteneceAEstacion && !esPapaOHigadoAlTacho)
            return;

        // Buscar si ya existe un ingrediente de reemplazo.
        if (fueAlTacho && ingredienteUsadoScript != null)
        {
            foreach (Transform hijo in padreOriginal)
            {
                if (hijo.gameObject == ingredienteUsado)
                    continue;

                Ingrediente ingredienteExistente =
                    hijo.GetComponent<Ingrediente>();

                if (ingredienteExistente == null ||
                    ingredienteExistente.tipoIngrediente != ingredienteUsadoScript.tipoIngrediente)
                {
                    continue;
                }

                SpriteRenderer spriteExistente =
                    ingredienteExistente.GetComponent<SpriteRenderer>();

                Debug.LogWarning(
                    $"[REEMPLAZO ENCONTRADO] " +
                    $"Objeto: {hijo.name} | " +
                    $"ID: {hijo.gameObject.GetInstanceID()} | " +
                    $"Padre: {padreOriginal.name} | " +
                    $"Activo: {hijo.gameObject.activeSelf} | " +
                    $"Activo en escena: {hijo.gameObject.activeInHierarchy} | " +
                    $"Posición: {hijo.position} | " +
                    $"SpriteRenderer habilitado: {spriteExistente?.enabled}"
                );

                if (ingredienteExistente.tipoIngrediente == Ingrediente.TipoIngrediente.Papa)
                {
                    OnPapaRepuesta?.Invoke(spriteExistente);
                }
                else if (ingredienteExistente.tipoIngrediente == Ingrediente.TipoIngrediente.Higado)
                {
                    OnHigadoRespuesto?.Invoke(spriteExistente);
                }

                Debug.Log(
                    $"Ya existía un reemplazo de {ingredienteExistente.tipoIngrediente}. No se crea otra copia."
                );

                return;
            }
        }

        // Crear una copia del ingrediente.
        GameObject copia = Instantiate(ingredienteUsado, padreOriginal);
        copia.name = ingredienteUsado.name;
        copia.transform.position = padreOriginal.position;

        // Habilitar comportamiento de arrastre.
        ObjetoArrastrable scriptArrastre =
            copia.GetComponent<ObjetoArrastrable>();

        if (scriptArrastre != null)
        {
            scriptArrastre.enabled = true;
            scriptArrastre.Desbloquear();
        }

        // Referencias de componentes.
        Ingrediente scriptIngrediente =
            copia.GetComponent<Ingrediente>();

        SpriteRenderer spriteIngrediente =
            copia.GetComponent<SpriteRenderer>();

        BoxCollider2D colliderIngrediente =
            copia.GetComponent<BoxCollider2D>();

        ComportamientoArrastreIngrediente comportamiento =
            copia.GetComponent<ComportamientoArrastreIngrediente>();

        AnimacionAparicionIngrediente animacion =
            copia.GetComponent<AnimacionAparicionIngrediente>();

        // Habilitar componentes.
        if (scriptIngrediente != null)
            scriptIngrediente.enabled = true;

        if (comportamiento != null)
            comportamiento.enabled = true;

        if (animacion != null)
            animacion.enabled = true;

        // Configurar según el tipo de ingrediente.
        if (scriptIngrediente.tipoIngrediente == Ingrediente.TipoIngrediente.Higado)
        {
            spriteIngrediente.sortingOrder = 4;
            spriteIngrediente.enabled = false;
            colliderIngrediente.enabled = true;

            if (fueAlTacho)
            {
                OnHigadoRespuesto?.Invoke(spriteIngrediente);
                Debug.Log($"Entramos al higado: +{spriteIngrediente}");
            }

            return;
        }

        if (scriptIngrediente.tipoIngrediente == Ingrediente.TipoIngrediente.Carne ||
            scriptIngrediente.tipoIngrediente == Ingrediente.TipoIngrediente.Pollo)
        {
            spriteIngrediente.sortingOrder = 4;
            spriteIngrediente.enabled = false;
            colliderIngrediente.enabled = true;

            return;
        }

        if (scriptIngrediente.tipoIngrediente == Ingrediente.TipoIngrediente.Papa)
        {
            spriteIngrediente.sortingOrder = 4;
            spriteIngrediente.enabled = true;
            colliderIngrediente.enabled = true;

            if (fueAlTacho)
            {
                OnPapaRepuesta?.Invoke(spriteIngrediente);
                Debug.Log(spriteIngrediente);
            }

            return;
        }

        // Configuración por defecto.
        if (spriteIngrediente != null)
        {
            spriteIngrediente.sortingOrder = 4;
            spriteIngrediente.enabled = true;
        }

        if (colliderIngrediente != null)
            colliderIngrediente.enabled = true;
    }
    public void ReponerEntradaInfinita(GameObject entradaUsada, Transform padreOriginal, Vector3 posicion)
    {
        // Nace en el lugar exacto de donde se tomó la entrada original.
        GameObject copia = Instantiate(
            entradaUsada,
            posicion,
            entradaUsada.transform.rotation,
            padreOriginal
        );

        copia.name = entradaUsada.name;

        ArrastrarYSoltar arrastre = copia.GetComponent<ArrastrarYSoltar>();
        if (arrastre != null)
            arrastre.Desbloquear();

        BoxCollider2D colliderEntrada = copia.GetComponent<BoxCollider2D>();
        if (colliderEntrada != null)
            colliderEntrada.enabled = true;

        SpriteRenderer spriteEntrada = copia.GetComponent<SpriteRenderer>();
        if (spriteEntrada != null)
            spriteEntrada.enabled = true;
    }
    #endregion

    #region Movimiento de inventarios

    public void MoverInventarioRejillaACorte()
    {
        Rejilla.position = posicionesRejilla[0].position;
    }

    public void MoverInventarioRejillaACoccion()
    {
        Rejilla.position = posicionesRejilla[1].position;
    }

    #endregion
}