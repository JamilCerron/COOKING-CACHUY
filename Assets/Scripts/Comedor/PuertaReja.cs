using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class PuertaReja : MonoBehaviour
{
    [SerializeField] private Sprite[] cuadros;
    [SerializeField] private Vector2 umbral = new Vector2(-9.6f, -0.85f);
    [SerializeField] private float radioDeteccion = 1.6f;
    [SerializeField] private float segundosPorCuadro = 0.06f;
    [SerializeField] private float esperaAntesDeCerrar = 0.5f;
    [SerializeField] private AudioSource sonido;

    private SpriteRenderer sr;
    private float cuadroActual;
    private float ultimaVezConCliente = -100f;
    private int ultimoMostrado = -1;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        Mostrar(0);
    }

    private void Update()
    {
        if (cuadros == null || cuadros.Length == 0) return;

        if (HayClienteCerca()) ultimaVezConCliente = Time.time;

        bool abrir = Time.time - ultimaVezConCliente < esperaAntesDeCerrar;
        float objetivo = abrir ? cuadros.Length - 1 : 0;
        float paso = Time.deltaTime / Mathf.Max(0.01f, segundosPorCuadro);
        cuadroActual = Mathf.MoveTowards(cuadroActual, objetivo, paso);

        Mostrar(Mathf.RoundToInt(cuadroActual));
    }

    private bool HayClienteCerca()
    {
        foreach (Cliente c in FindObjectsByType<Cliente>(FindObjectsSortMode.None))
            if (Vector2.Distance(c.transform.position, umbral) <= radioDeteccion)
                return true;
        return false;
    }

    private void Mostrar(int indice)
    {
        if (cuadros == null || cuadros.Length == 0 || indice == ultimoMostrado) return;
        if (sonido != null && ultimoMostrado == 0 && indice > 0) sonido.Play();
        ultimoMostrado = indice;
        sr.sprite = cuadros[Mathf.Clamp(indice, 0, cuadros.Length - 1)];
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(umbral, radioDeteccion);
    }
}
