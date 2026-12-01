using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// Avisa qué pasó al usar el mezclador (antes los ingredientes solo "desaparecían").
///  - Verde: "¡Plato listo! → Emplatado"
///  - Rojo:  "No coincide con ningún pedido" (y en la Consola dice qué ingredientes había y en qué estado)
/// No modifica Mezclador.cs: escucha sus eventos.
[RequireComponent(typeof(Mezclador))]
public class AvisosMezclador : MonoBehaviour
{
    public Vector3 desplazamiento = new Vector3(0f, 1.8f, 0f);
    public float tamanoLetra = 4f;

    Mezclador mezclador;
    readonly List<string> contenido = new List<string>();

    void Awake() { mezclador = GetComponent<Mezclador>(); }
    void OnEnable() { mezclador.OnMezclaAprobada += Bien; mezclador.OnMezclaFallida += Mal; }
    void OnDisable() { mezclador.OnMezclaAprobada -= Bien; mezclador.OnMezclaFallida -= Mal; }

    // guarda qué hay adentro antes de que se borre
    void LateUpdate()
    {
        contenido.Clear();
        foreach (var t in mezclador.ElementosAlmacenados)
        {
            if (t == null) continue;
            var ing = t.GetComponent<Ingrediente>();
            if (ing != null) contenido.Add($"{ing.tipoIngrediente} ({ing.ObtenerEstado()})");
        }
    }

    void Bien() { Mostrar("¡Plato listo! → Emplatado", new Color(0.2f, 0.75f, 0.25f)); }

    void Mal()
    {
        Mostrar("No coincide con ningún pedido", new Color(0.9f, 0.2f, 0.2f));
        Debug.Log("[Mezclador] La mezcla no coincidió con ningún pedido activo. Tenía: " +
                  (contenido.Count > 0 ? string.Join(", ", contenido) : "nada") +
                  ". Revisa que algún cliente haya pedido ese plato y que cada ingrediente esté cortado y cocido/frito como pide la receta.");
    }

    void Mostrar(string texto, Color color)
    {
        var go = new GameObject("AvisoMezclador");
        go.transform.position = transform.position + desplazamiento;
        var tmp = go.AddComponent<TextMeshPro>();
        tmp.text = texto; tmp.fontSize = tamanoLetra; tmp.color = color;
        tmp.alignment = TextAlignmentOptions.Center; tmp.sortingOrder = 60;
        tmp.rectTransform.sizeDelta = new Vector2(8f, 2f);
        StartCoroutine(Animar(tmp));
    }

    IEnumerator Animar(TextMeshPro tmp)
    {
        float t = 0; Vector3 ini = tmp.transform.position; Color c = tmp.color;
        while (t < 1.6f && tmp != null)
        {
            t += Time.deltaTime;
            tmp.transform.position = ini + Vector3.up * (t * 0.6f);
            c.a = Mathf.Clamp01(2f - t * 1.25f); tmp.color = c;
            yield return null;
        }
        if (tmp != null) Destroy(tmp.gameObject);
    }
}
