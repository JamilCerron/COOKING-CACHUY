using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Inventario de la estación de emplatado: recibe el platillo que prepara el Mezclador
/// y crea el plato físico en uno de sus puntos de colocación.
/// </summary>
public class Emplatado : InventarioConColocaciones
{
    [Header("ESTACIONES")]
    [SerializeField] private Mezclador mezclador;

    private void OnEnable()
    {
        if (mezclador != null)
            mezclador.OnPlatilloPreparado += CrearPlatoFisico;
    }

    private void OnDisable()
    {
        if (mezclador != null)
            mezclador.OnPlatilloPreparado -= CrearPlatoFisico;
    }

    private void CrearPlatoFisico(Platillo platillo)
    {
        if (platillo.prefabPlatilloVisual == null)
            return;

        GameObject platoFisico = Instantiate(platillo.prefabPlatilloVisual);

        // EvaluarAnadir lo emparenta al primer punto libre y lo centra.
        if (!EvaluarAnadir(platoFisico.transform))
        {
            Debug.LogWarning("No hay un punto libre en Emplatado para el plato.");
            Destroy(platoFisico);
            return;
        }

        SpriteRenderer spritePlatillo =
            platoFisico.GetComponentInChildren<SpriteRenderer>(true);

        if (spritePlatillo != null)
        {
            TutorialManager.Instancia.AsignarSprite(
                TutorialManager.TipoSprite.PlatilloHigadoPrefab,
                spritePlatillo
            );
        }
    }

    /// <summary>Destruye el plato físico (al aprobar el ticket o al limpiar la estación).</summary>
    public void VaciarPlato()
    {
        List<Transform> copia = new List<Transform>(ElementosAlmacenados);

        foreach (Transform elemento in copia)
        {
            if (elemento == null)
                continue;

            // Se desemparenta antes de destruir para liberar el punto en el mismo frame.
            elemento.SetParent(null);
            Destroy(elemento.gameObject);
        }

        Limpiar();
    }
}