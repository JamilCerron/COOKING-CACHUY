using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(BoxCollider2D))]
public class BotonMezclar : MonoBehaviour, IPointerClickHandler
{
    public int ordenDibujo = 20;
    public Color colorApagado = new Color(0.6f, 0.6f, 0.6f, 1f);

    SpriteRenderer sr;
    Vector3 escala;
    bool animando;

    void Reset()
    {
        var r = GetComponent<SpriteRenderer>();
        if (r != null) r.sortingOrder = ordenDibujo;
    }

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        escala = transform.localScale;
    }

    void Update()
    {
        var p = PlatoArmado.Instancia;
        bool activo = p != null && p.Cantidad > 0;
        sr.color = activo ? Color.white : colorApagado;
    }

    public void OnPointerClick(PointerEventData e)
    {
        if (animando) return;
        StartCoroutine(Apretar());
        if (PlatoArmado.Instancia != null) PlatoArmado.Instancia.Mezclar();
    }

    IEnumerator Apretar()
    {
        animando = true;
        transform.localScale = new Vector3(escala.x * 1.08f, escala.y * 0.85f, escala.z);
        yield return new WaitForSeconds(0.08f);
        transform.localScale = escala;
        animando = false;
    }
}
