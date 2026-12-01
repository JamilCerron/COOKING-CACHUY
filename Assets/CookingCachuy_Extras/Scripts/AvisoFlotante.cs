using TMPro;
using UnityEngine;

/// Texto que sube y se desvanece (avisos cortos del juego).
public class AvisoFlotante : MonoBehaviour
{
    TextMeshPro tmp; float t; Vector3 ini; Color c;

    public static void Mostrar(string texto, Vector3 posicion, Color color, float tamano = 4f)
    {
        var go = new GameObject("Aviso");
        go.transform.position = posicion;
        var tmp = go.AddComponent<TextMeshPro>();
        tmp.text = texto; tmp.fontSize = tamano; tmp.color = color;
        tmp.alignment = TextAlignmentOptions.Center; tmp.sortingOrder = 80;
        tmp.rectTransform.sizeDelta = new Vector2(8f, 2f);
        go.AddComponent<AvisoFlotante>();
    }

    void Start() { tmp = GetComponent<TextMeshPro>(); ini = transform.position; c = tmp.color; }

    void Update()
    {
        t += Time.deltaTime;
        transform.position = ini + Vector3.up * (t * 0.6f);
        c.a = Mathf.Clamp01(2f - t * 1.25f); tmp.color = c;
        if (t > 1.6f) Destroy(gameObject);
    }
}
