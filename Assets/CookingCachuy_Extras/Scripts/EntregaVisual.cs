using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

/// Ayudas visuales para llevar el plato al cliente (se crea sola, no hay que ponerla en la escena):
///  - Mientras llevas un plato (ticket aprobado), sale el plato en una esquina de la pantalla.
///  - En el comedor, una flechita amarilla rebota sobre la mesa del cliente que pidió ese plato.
///  - Al entregarlo, saltan moneditas de esa mesa.
/// NO modifica los scripts del equipo: solo mira GestorDePlatillos.platilloEnMano y las Mesas.
public class EntregaVisual : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Crear()
    {
        if (FindFirstObjectByType<EntregaVisual>() != null) return;
        new GameObject("EntregaVisual").AddComponent<EntregaVisual>();
    }

    [Header("Plato en la mano (esquina de la pantalla)")]
    public Vector2 anclaPantalla = new Vector2(0f, 0f);     // 0,0 = abajo izquierda
    public Vector2 posicionPantalla = new Vector2(110f, 150f);
    public float tamanoIcono = 110f;

    [Header("Flecha sobre la mesa")]
    public float alturaFlecha = 0.4f;
    public float escalaFlecha = 1f;
    public bool flechaSoloEnTutorial = true;
    public int ordenDibujo = 200;

    static readonly FieldInfo campoPlatillo = typeof(Cliente).GetField("platilloElegido", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

    Sprite flecha, moneda;
    Image icono;
    Platillo iconoDe;
    readonly Dictionary<Mesa, GameObject> flechas = new Dictionary<Mesa, GameObject>();
    readonly HashSet<Mesa> esperando = new HashSet<Mesa>();

    void Awake()
    {
        flecha = Resources.Load<Sprite>("CookingCachuy/flecha_mesa");
        moneda = Resources.Load<Sprite>("CookingCachuy/moneda");
        CrearIcono();
    }

    void CrearIcono()
    {
        var c = new GameObject("PlatoEnMano_UI").AddComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 40;
        var cs = c.gameObject.AddComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; cs.referenceResolution = new Vector2(1920, 1080); cs.matchWidthOrHeight = 1f;
        c.transform.SetParent(transform, false);
        icono = new GameObject("Plato").AddComponent<Image>();
        icono.transform.SetParent(c.transform, false);
        icono.preserveAspect = true; icono.raycastTarget = false;
        var rt = icono.rectTransform;
        rt.anchorMin = rt.anchorMax = anclaPantalla; rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = posicionPantalla; rt.sizeDelta = Vector2.one * tamanoIcono;
        icono.enabled = false;
    }

    void Update()
    {
        var g = GestorDePlatillos.Instancia;
        Platillo enMano = g != null ? g.platilloEnMano : null;

        // ---- icono del plato en la mano ----
        if (enMano != iconoDe)
        {
            iconoDe = enMano;
            Sprite s = null;
            if (enMano != null && enMano.prefabPlatilloVisual != null)
            {
                var r = enMano.prefabPlatilloVisual.GetComponentInChildren<SpriteRenderer>(true);
                if (r != null) s = r.sprite;
            }
            icono.sprite = s; icono.enabled = s != null;
        }
        if (icono.enabled)
        {
            float k = Mathf.Sin(Time.unscaledTime * 4f);
            icono.rectTransform.anchoredPosition = posicionPantalla + Vector2.up * k * 6f;
        }

        // ---- flechas sobre las mesas que esperan ese plato ----
        var vistas = new HashSet<Mesa>();
        foreach (var mesa in FindObjectsByType<Mesa>(FindObjectsSortMode.None))
        {
            var cl = mesa.cliente;
            bool espera = cl != null && cl.ObtenerEstadoEspera() == Cliente.EstadoEspera.EsperandoPlatillo;

            // ¿se acaba de entregar en esta mesa? → moneditas
            if (esperando.Contains(mesa) && cl != null && cl.ObtenerEstadoEspera() == Cliente.EstadoEspera.Comiendo)
                StartCoroutine(Monedas(Arriba(mesa), Capa(mesa)));
            if (espera) esperando.Add(mesa); else esperando.Remove(mesa);

            bool flechaActiva = !flechaSoloEnTutorial || (TutorialManager.Instancia != null && TutorialManager.Instancia.enTutorial);
            bool marcar = flechaActiva && espera && enMano != null && campoPlatillo != null && (Platillo)campoPlatillo.GetValue(cl) == enMano;
            if (!marcar) continue;
            vistas.Add(mesa);
            if (!flechas.TryGetValue(mesa, out var f) || f == null) flechas[mesa] = f = CrearFlecha(Capa(mesa));
            float b = Mathf.Abs(Mathf.Sin(Time.time * 5f)) * 0.25f;
            f.transform.position = Arriba(mesa) + Vector3.up * (alturaFlecha + b);
        }
        foreach (var m in new List<Mesa>(flechas.Keys))
            if (!vistas.Contains(m)) { if (flechas[m] != null) Destroy(flechas[m]); flechas.Remove(m); }
    }

    Vector3 Arriba(Mesa mesa)
    {
        Bounds? b = null;
        var col = mesa.GetComponent<Collider2D>();
        if (col != null) b = col.bounds;
        else { var r = mesa.GetComponentInChildren<Renderer>(); if (r != null) b = r.bounds; }
        if (b == null) return mesa.transform.position;
        var bb = b.Value;
        return new Vector3(bb.center.x, bb.max.y, mesa.transform.position.z - 1f);
    }

    // misma capa de dibujo que la mesa, para que no quede detrás
    int Capa(Mesa mesa)
    {
        var r = mesa.GetComponentInChildren<SpriteRenderer>();
        return r != null ? r.sortingLayerID : 0;
    }

    GameObject CrearFlecha(int capa)
    {
        var go = new GameObject("Flecha_Mesa");
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = flecha; sr.sortingLayerID = capa; sr.sortingOrder = ordenDibujo;
        go.transform.localScale = Vector3.one * escalaFlecha;
        return go;
    }

    IEnumerator Monedas(Vector3 desde, int capa)
    {
        if (moneda == null) yield break;
        for (int i = 0; i < 5; i++)
        {
            StartCoroutine(UnaMoneda(desde, new Vector2(Random.Range(-1.2f, 1.2f), Random.Range(2.5f, 4f)), capa));
            yield return new WaitForSeconds(0.05f);
        }
    }

    IEnumerator UnaMoneda(Vector3 p, Vector2 v, int capa)
    {
        var go = new GameObject("Moneda");
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = moneda; sr.sortingLayerID = capa; sr.sortingOrder = ordenDibujo + 1;
        float dur = 0.8f;
        for (float t = 0; t < dur; t += Time.deltaTime)
        {
            v.y -= 9f * Time.deltaTime;
            p += (Vector3)(v * Time.deltaTime);
            go.transform.position = p;
            float k = t / dur;
            go.transform.localScale = new Vector3(Mathf.Abs(Mathf.Cos(t * 12f)) * 0.8f + 0.2f, 1f, 1f);
            sr.color = new Color(1, 1, 1, k < 0.7f ? 1f : 1f - (k - 0.7f) / 0.3f);
            yield return null;
        }
        Destroy(go);
    }
}
