#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEngine;

/// Tools > Cooking Cachuy > Ocultar textos viejos del HUD
/// Apaga (solo el dibujo) los textos blancos viejos: "CUOTA DIARIA", "GANANCIA" y "TIEMPO RESTANTE",
/// que se montaban encima del HUD nuevo de madera. HUD.cs los sigue actualizando, así que no se rompe nada.
/// Se puede deshacer con Ctrl + Z.
public static class OcultarTextosViejosHUD
{
    static readonly string[] Nombres = { "TMP_RecaudacionAcumulada", "TMP_RecaudacionDiaria", "TMP_TemporizadorJuego" };

    [MenuItem("Tools/Cooking Cachuy/Ocultar textos viejos del HUD")]
    static void Ocultar()
    {
        int n = 0;
        foreach (var t in Object.FindObjectsByType<TextMeshProUGUI>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (System.Array.IndexOf(Nombres, t.gameObject.name) < 0) continue;
            Undo.RecordObject(t, "ocultar texto");
            t.enabled = false;
            n++;
        }
        UnityEditor.SceneManagement.EditorSceneManager.MarkAllScenesDirty();
        Debug.Log($"[HUD] {n} textos viejos ocultos. Guarda la escena (Ctrl + S).");
    }
}
#endif
