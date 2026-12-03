using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EscalaFijaIngrediente : MonoBehaviour
{
    [SerializeField, HideInInspector] Vector3 escalaBase;
    [SerializeField, HideInInspector] bool tieneBase;

    static readonly FieldInfo campoEscala = typeof(AnimacionAparicionIngrediente).GetField("escalaOriginal", BindingFlags.Instance | BindingFlags.NonPublic);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Iniciar()
    {
        AgregarATodos();
        SceneManager.sceneLoaded += (s, m) => AgregarATodos();
    }

    static void AgregarATodos()
    {
        foreach (var i in Object.FindObjectsByType<Ingrediente>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (i.GetComponent<EscalaFijaIngrediente>() == null)
                i.gameObject.AddComponent<EscalaFijaIngrediente>();
    }

    void Awake()
    {
        if (tieneBase) return;
        escalaBase = transform.localScale;
        tieneBase = true;
    }

    void Start()
    {
        var anim = GetComponent<AnimacionAparicionIngrediente>();
        if (anim != null && campoEscala != null) campoEscala.SetValue(anim, escalaBase);
        transform.localScale = escalaBase;
    }
}
