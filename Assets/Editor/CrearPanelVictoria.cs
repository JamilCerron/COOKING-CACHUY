using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class CrearPanelVictoria
{
    [MenuItem("Herramientas/Crear Panel Victoria")]
    static void Crear()
    {
        if (Application.isPlaying)
        {
            EditorUtility.DisplayDialog("Panel Victoria", "Sal del modo Play primero.", "OK");
            return;
        }

        NavegadorDePaneles navegador = Object.FindFirstObjectByType<NavegadorDePaneles>(FindObjectsInactive.Include);
        if (navegador == null)
        {
            EditorUtility.DisplayDialog("Panel Victoria", "Abre la escena GameplayScene.", "OK");
            return;
        }

        SerializedObject so = new SerializedObject(navegador);
        SerializedProperty lista = so.FindProperty("paneles");
        for (int i = 0; i < lista.arraySize; i++)
        {
            SerializedProperty item = lista.GetArrayElementAtIndex(i);
            Object objeto = item.FindPropertyRelative("objetoPanel").objectReferenceValue;
            if (item.FindPropertyRelative("tipoPanel").intValue == (int)NavegadorDePaneles.TipoPanel.Victoria && objeto != null)
            {
                Selection.activeObject = objeto;
                EditorGUIUtility.PingObject(objeto);
                EditorUtility.DisplayDialog("Panel Victoria", "Ya existe en la escena.", "OK");
                return;
            }
        }

        RectTransform pausa = PanelVictoria.BuscarPausa();
        if (pausa == null)
        {
            EditorUtility.DisplayDialog("Panel Victoria", "No se encontró \"Panel_Pausa (Nuevo)\" en la escena.", "OK");
            return;
        }

        GameObject go = PanelVictoria.CrearEn(pausa);
        Object.DestroyImmediate(go.GetComponent<PanelVictoria>());
        Undo.RegisterCreatedObjectUndo(go, "Crear Panel Victoria");

        Undo.RecordObject(navegador, "Crear Panel Victoria");
        int indice = lista.arraySize;
        lista.InsertArrayElementAtIndex(indice);
        SerializedProperty nuevo = lista.GetArrayElementAtIndex(indice);
        nuevo.FindPropertyRelative("tipoPanel").intValue = (int)NavegadorDePaneles.TipoPanel.Victoria;
        nuevo.FindPropertyRelative("objetoPanel").objectReferenceValue = go;
        so.ApplyModifiedProperties();

        go.SetActive(false);
        EditorSceneManager.MarkSceneDirty(go.scene);
        Selection.activeGameObject = go;
        EditorGUIUtility.PingObject(go);
    }
}
