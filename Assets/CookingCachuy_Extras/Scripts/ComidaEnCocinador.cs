using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(SpriteRenderer))]
public class ComidaEnCocinador : MonoBehaviour
{
    public int ordenEncima = 1;

    static readonly FieldInfo campoElementos = typeof(Inventario<Ingrediente>).GetField("elementosAlmacenados", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
    static readonly FieldInfo campoSprites = typeof(Cocinador).GetField("sprites", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

    Cocinador cocinador;
    SpriteRenderer sr;
    SpriteRenderer comida;
    Sprite spriteTapado;
    string prefijo;
    readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Iniciar()
    {
        AgregarATodos();
        SceneManager.sceneLoaded += (s, m) => AgregarATodos();
    }

    static void AgregarATodos()
    {
        foreach (var c in Object.FindObjectsByType<Cocinador>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (c.GetComponent<ComidaEnCocinador>() == null && c.GetComponent<SpriteRenderer>() != null)
                c.gameObject.AddComponent<ComidaEnCocinador>();
    }

    void Awake()
    {
        cocinador = GetComponent<Cocinador>();
        sr = GetComponent<SpriteRenderer>();
        prefijo = cocinador is Olla ? "olla" : "sarten";

        var lista = campoSprites?.GetValue(cocinador) as List<Sprite>;
        spriteTapado = lista != null && lista.Count > 1 ? lista[1] : null;

        foreach (var s in Resources.LoadAll<Sprite>("Coccion/" + prefijo + "_crudos")) sprites[s.name] = s;

        var go = new GameObject("ComidaCruda");
        go.transform.SetParent(transform, false);
        comida = go.AddComponent<SpriteRenderer>();
        comida.sortingLayerID = sr.sortingLayerID;
        comida.sortingOrder = sr.sortingOrder + ordenEncima;
        comida.enabled = false;
    }

    void LateUpdate()
    {
        Ingrediente ing = null;
        if (campoElementos?.GetValue(cocinador) is List<Ingrediente> l && l.Count > 0) ing = l[0];

        Sprite deseado = null;
        if (ing != null && (spriteTapado == null || sr.sprite != spriteTapado) && EsCrudo(ing.ObtenerEstado()))
            sprites.TryGetValue(prefijo + "_" + ing.tipoIngrediente.ToString().ToLower() + "_crudo", out deseado);

        comida.sprite = deseado;
        comida.enabled = deseado != null;
        comida.flipX = sr.flipX;
        comida.sortingLayerID = sr.sortingLayerID;
        comida.sortingOrder = sr.sortingOrder + ordenEncima;
    }

    static bool EsCrudo(Ingrediente.Estado e)
    {
        return e == Ingrediente.Estado.Entero || e == Ingrediente.Estado.Crudo || e == Ingrediente.Estado.Cortado;
    }
}
