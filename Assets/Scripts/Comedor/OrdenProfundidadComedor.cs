using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class OrdenProfundidadComedor : MonoBehaviour
{
    [SerializeField] private int ordenInicial = 1;
    [SerializeField] private int ordenTextos = 20;
    [SerializeField] private float distanciaSentado = 0.6f;
    [SerializeField] private bool pausarEnTutorial = true;

    private struct Elemento
    {
        public Renderer renderer;
        public float profundidad;
        public int desempate;
    }

    private readonly List<Mesa> mesas = new List<Mesa>();
    private readonly Dictionary<Mesa, SpriteRenderer> spriteMesa = new Dictionary<Mesa, SpriteRenderer>();
    private readonly Dictionary<Mesa, Collider2D> colliderMesa = new Dictionary<Mesa, Collider2D>();
    private readonly Dictionary<Mesa, Transform> asientoMesa = new Dictionary<Mesa, Transform>();
    private readonly Dictionary<Mesa, SpriteRenderer> sillaMesa = new Dictionary<Mesa, SpriteRenderer>();
    private readonly List<SpriteRenderer> sillasSueltas = new List<SpriteRenderer>();
    private readonly List<SortingGroup> gruposTexto = new List<SortingGroup>();
    private readonly List<Elemento> elementos = new List<Elemento>();

    private void Start()
    {
        mesas.AddRange(FindObjectsByType<Mesa>(FindObjectsSortMode.None));

        List<SpriteRenderer> sillas = new List<SpriteRenderer>();
        foreach (SpriteRenderer sr in FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))
            if (sr.sprite != null && sr.sprite.name.StartsWith("Silla"))
                sillas.Add(sr);

        foreach (Mesa mesa in mesas)
        {
            spriteMesa[mesa] = mesa.GetComponent<SpriteRenderer>();
            colliderMesa[mesa] = mesa.GetComponent<Collider2D>();
            asientoMesa[mesa] = mesa.transform.Find("ColocacionCliente");

            foreach (SortingGroup g in mesa.GetComponentsInChildren<SortingGroup>(true))
                gruposTexto.Add(g);

            Vector3 referencia = asientoMesa[mesa] != null ? asientoMesa[mesa].position : mesa.transform.position;
            SpriteRenderer cercana = null;
            float mejor = 3f;
            foreach (SpriteRenderer s in sillas)
            {
                float d = Vector2.Distance(s.transform.position, referencia);
                if (d < mejor)
                {
                    mejor = d;
                    cercana = s;
                }
            }
            if (cercana != null)
            {
                sillaMesa[mesa] = cercana;
                sillas.Remove(cercana);
            }
        }

        sillasSueltas.AddRange(sillas);
    }

    private void LateUpdate()
    {
        if (pausarEnTutorial && TutorialManager.Instancia != null && TutorialManager.Instancia.enTutorial)
            return;

        elementos.Clear();

        foreach (Mesa mesa in mesas)
        {
            if (mesa == null) continue;
            float baseMesa = BaseDeMesa(mesa);

            if (spriteMesa[mesa] != null)
                Agregar(spriteMesa[mesa], baseMesa, 0);

            if (sillaMesa.TryGetValue(mesa, out SpriteRenderer silla) && silla != null)
                Agregar(silla, baseMesa, -2);
        }

        foreach (SpriteRenderer silla in sillasSueltas)
            if (silla != null)
                Agregar(silla, silla.transform.position.y, 0);

        foreach (Cliente cliente in FindObjectsByType<Cliente>(FindObjectsSortMode.None))
        {
            SpriteRenderer sr = cliente.GetComponent<SpriteRenderer>();
            if (sr == null) continue;

            Mesa suMesa = MesaSentado(cliente);
            if (suMesa != null) Agregar(sr, BaseDeMesa(suMesa), -1);
            else Agregar(sr, cliente.transform.position.y, 0);

            foreach (Canvas c in cliente.GetComponentsInChildren<Canvas>(true))
                c.sortingOrder = Mathf.Max(c.sortingOrder, ordenTextos);
        }

        elementos.Sort((a, b) =>
        {
            int c = b.profundidad.CompareTo(a.profundidad);
            return c != 0 ? c : a.desempate.CompareTo(b.desempate);
        });

        for (int i = 0; i < elementos.Count; i++)
            elementos[i].renderer.sortingOrder = ordenInicial + i;

        foreach (SortingGroup g in gruposTexto)
            if (g != null)
                g.sortingOrder = ordenTextos;
    }

    private void Agregar(Renderer r, float profundidad, int desempate)
    {
        elementos.Add(new Elemento { renderer = r, profundidad = profundidad, desempate = desempate });
    }

    private float BaseDeMesa(Mesa mesa)
    {
        Collider2D col = colliderMesa[mesa];
        if (col != null && col.enabled) return col.bounds.min.y;
        SpriteRenderer sr = spriteMesa[mesa];
        if (sr != null) return sr.bounds.min.y;
        return mesa.transform.position.y;
    }

    private Mesa MesaSentado(Cliente cliente)
    {
        foreach (Mesa mesa in mesas)
        {
            if (mesa == null || mesa.cliente != cliente) continue;
            Transform asiento = asientoMesa[mesa];
            if (asiento == null) return null;
            float d = Vector2.Distance(cliente.transform.position, asiento.position);
            return d <= distanciaSentado ? mesa : null;
        }
        return null;
    }
}
