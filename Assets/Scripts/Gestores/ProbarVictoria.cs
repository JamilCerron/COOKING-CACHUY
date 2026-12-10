#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.InputSystem;

public class ProbarVictoria : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Crear()
    {
        var go = new GameObject("ProbarVictoria");
        DontDestroyOnLoad(go);
        go.AddComponent<ProbarVictoria>();
    }

    private void Update()
    {
        var teclado = Keyboard.current;
        if (teclado == null || !teclado.f9Key.wasPressedThisFrame) return;
        if (GameManager.Instancia == null) return;
        GameManager.Instancia.CambiarEstadoJuego(GameManager.EstadoJuego.Victoria);
    }
}
#endif
