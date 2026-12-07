using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class ArrastreComidaCocinador : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private bool bloqueoTutorial;
    public int ordenAlArrastrar = 120;
    public float duracionRegreso = 0.15f;

    static readonly FieldInfo campoTemporizador = typeof(Cocinador).GetField("temporizador", BindingFlags.Instance | BindingFlags.NonPublic);
    static readonly FieldInfo campoElementos = typeof(Inventario<Ingrediente>).GetField("elementosAlmacenados", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

    Cocinador cocinador;
    GameObject fantasma;
    SpriteRenderer srFantasma;
    Ingrediente arrastrado;
    TachoAnimado tachoEncima;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Iniciar()
    {
        AgregarATodos();
        SceneManager.sceneLoaded += (s, m) => AgregarATodos();
    }

    static void AgregarATodos()
    {
        foreach (var c in Object.FindObjectsByType<Cocinador>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (c.GetComponent<ArrastreComidaCocinador>() == null)
                c.gameObject.AddComponent<ArrastreComidaCocinador>();
    }

    void Awake()
    {
        cocinador = GetComponent<Cocinador>();
        var arrastrable = GetComponent<ObjetoArrastrable>();
        if (arrastrable != null) arrastrable.enabled = false;
    }

    Ingrediente Contenido()
    {
        if (campoElementos?.GetValue(cocinador) is List<Ingrediente> l && l.Count > 0) return l[0];
        return null;
    }

    public void OnBeginDrag(PointerEventData e)
    {
        bloqueoTutorial = !(TutorialManager.Permite(TutorialManager.Zona.CocinaRecoger));
        if (bloqueoTutorial) return;
        arrastrado = Contenido();
        if (arrastrado == null) return;
        if (Cocinando(arrastrado))
        {
            arrastrado = null;
            AvisoFlotante.Mostrar("¡Se está cocinando!", transform.position + Vector3.up * 1.2f, new Color(0.9f, 0.6f, 0.1f));
            return;
        }

        Sprite sprite = null;
        Vector3 escala = arrastrado.transform.lossyScale;
        var srIng = arrastrado.GetComponent<SpriteRenderer>();
        var estados = arrastrado.GetComponent<SpritesPorEstado>();
        var estado = arrastrado.ObtenerEstado();
        bool crudo = estado == Ingrediente.Estado.Entero || estado == Ingrediente.Estado.Crudo;
        if (crudo && estados != null && estados.alArrastrar != null) sprite = estados.alArrastrar;
        else if (srIng != null) sprite = srIng.sprite;

        fantasma = new GameObject("ComidaArrastrada");
        fantasma.transform.position = Punto(e);
        fantasma.transform.localScale = escala;
        srFantasma = fantasma.AddComponent<SpriteRenderer>();
        srFantasma.sprite = sprite;
        srFantasma.sortingOrder = ordenAlArrastrar;
    }

    bool Cocinando(Ingrediente ing)
    {
        if (campoTemporizador == null || campoTemporizador.GetValue(cocinador) == null) return false;
        var e = ing.ObtenerEstado();
        return e == Ingrediente.Estado.Entero || e == Ingrediente.Estado.Crudo || e == Ingrediente.Estado.Cortado;
    }

    public void OnDrag(PointerEventData e)
    {
        if (bloqueoTutorial) return;
        if (fantasma == null) return;
        Vector3 p = Punto(e);
        fantasma.transform.position = p;

        Tacho t = TachoEn(p);
        tachoEncima = t != null ? t.GetComponent<TachoAnimado>() : null;
        if (tachoEncima != null) tachoEncima.MantenerAbierto();
    }

    public void OnEndDrag(PointerEventData e)
    {
        if (bloqueoTutorial) return;
        if (fantasma == null) return;
        Vector3 p = Punto(e);
        Tacho tacho = TachoEn(p);

        if (tacho != null && arrastrado != null && arrastrado == Contenido())
        {
            Sprite s = srFantasma.sprite;
            Vector3 escala = fantasma.transform.localScale;
            if (tacho.ProcesarObjeto(arrastrado.transform, true))
            {
                cocinador.Limpiar();
                var anim = tacho.GetComponent<TachoAnimado>();
                if (anim != null) anim.Botar(s, escala, Color.white, p);
            }
            Destroy(fantasma);
        }
        else if (arrastrado != null && arrastrado == Contenido() && ListoParaRecoger(arrastrado) && SobreRejillaCocidos(p))
        {
            Destroy(fantasma);
            cocinador.OnPointerClick(e);
        }
        else
        {
            StartCoroutine(Regresar(fantasma));
        }

        fantasma = null;
        srFantasma = null;
        arrastrado = null;
    }

    IEnumerator Regresar(GameObject go)
    {
        Vector3 desde = go.transform.position;
        Vector3 hasta = transform.position;
        for (float t = 0f; t < duracionRegreso; t += Time.deltaTime)
        {
            if (go == null) yield break;
            go.transform.position = Vector3.Lerp(desde, hasta, t / duracionRegreso);
            yield return null;
        }
        if (go != null) Destroy(go);
    }

    bool ListoParaRecoger(Ingrediente ing)
    {
        var e = ing.ObtenerEstado();
        return !Cocinando(ing) && (e == Ingrediente.Estado.Cocido || e == Ingrediente.Estado.Frito || e == Ingrediente.Estado.Quemado);
    }

    static bool SobreRejillaCocidos(Vector2 punto)
    {
        var rejilla = RejillaCocidos.Instancia;
        if (rejilla == null) return false;
        foreach (var col in Physics2D.OverlapPointAll(punto))
            if (col.GetComponentInParent<RejillaCocidos>() != null) return true;
        if (rejilla.dibujoCoccion != null)
        {
            Bounds b = rejilla.dibujoCoccion.bounds;
            return b.Contains(new Vector3(punto.x, punto.y, b.center.z));
        }
        return false;
    }

    static Tacho TachoEn(Vector2 punto)
    {
        foreach (var col in Physics2D.OverlapPointAll(punto))
        {
            var t = col.GetComponentInParent<Tacho>();
            if (t != null) return t;
        }
        return null;
    }

    static Vector3 Punto(PointerEventData e)
    {
        var p = Camera.main.ScreenToWorldPoint(e.position);
        p.z = 0f;
        return p;
    }
}
