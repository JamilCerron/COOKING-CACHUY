#if UNITY_EDITOR
using System.Reflection;
using UnityEditor;
using UnityEngine;

/// Tools > Cooking Cachuy > Crear marcas editables de rejillas
/// Crea en la escena una "rejilla fantasma" por cada lugar donde aparece una rejilla:
///  - Rejilla de cocidos: en Cocción y en Emplatado
///  - Rejilla de cortados (la del equipo): en Corte y en Cocción (sus posicionesRejilla)
/// Se ven sin darle Play: muévelas, escálalas o voltéalas ahí mismo. Al jugar se esconden.
/// Se puede deshacer con Ctrl + Z.
public static class CrearMarcasRejillas
{
    [MenuItem("Tools/Cooking Cachuy/Crear marcas editables de rejillas")]
    static void Crear()
    {
        Undo.SetCurrentGroupName("Marcas de rejillas");
        int grupo = Undo.GetCurrentGroup();
        int n = 0;

        // --- rejilla de cocidos ---
        var rc = Object.FindFirstObjectByType<RejillaCocidos>(FindObjectsInactive.Include);
        if (rc != null)
        {
            var trans = Object.FindFirstObjectByType<TransicionDeEstaciones>();
            Transform anclaCoc = null, anclaEmp = null;
            if (trans != null)
            {
                var so = new SerializedObject(trans);
                anclaCoc = so.FindProperty("anclaECoccion")?.objectReferenceValue as Transform;
                anclaEmp = so.FindProperty("anclaEnsamblado")?.objectReferenceValue as Transform;
            }
            var dib = rc.transform.Find("Dibujo");
            var sp = dib != null ? dib.GetComponent<SpriteRenderer>()?.sprite : null;
            Undo.RecordObject(rc, "marcas");
            if (rc.puntoCoccion == null && anclaCoc != null)
            { rc.puntoCoccion = Marca("Rejilla_Cocidos_EnCoccion", sp, anclaCoc.position + (Vector3)rc.enCoccion, rc.escalaBaseDibujo, false); n++; }
            if (rc.puntoEmplatado == null && anclaEmp != null)
            { rc.puntoEmplatado = Marca("Rejilla_Cocidos_EnEmplatado", sp, anclaEmp.position + (Vector3)rc.enEmplatado, rc.escalaBaseDibujo, rc.voltearEnEmplatado); n++; }
        }

        // --- rejilla de cortados (GestorInventario.posicionesRejilla): solo una vista previa en cada punto ---
        var gi = Object.FindFirstObjectByType<GestorInventario>(FindObjectsInactive.Include);
        if (gi != null && gi.Rejilla != null)
        {
            var srR = gi.Rejilla.GetComponentInChildren<SpriteRenderer>();
            foreach (var punto in gi.posicionesRejilla)
            {
                if (punto == null || punto.GetComponent<PuntoRejilla>() != null) continue;
                var sr = punto.GetComponent<SpriteRenderer>();
                if (sr == null) sr = Undo.AddComponent<SpriteRenderer>(punto.gameObject);
                Undo.RecordObject(sr, "vista previa");
                sr.sprite = srR != null ? srR.sprite : null;
                sr.sortingOrder = srR != null ? srR.sortingOrder : 1;
                Undo.AddComponent<PuntoRejilla>(punto.gameObject);
                n++;
            }
        }

        Undo.CollapseUndoOperations(grupo);
        UnityEditor.SceneManagement.EditorSceneManager.MarkAllScenesDirty();
        Debug.Log($"[Rejillas] {n} marcas creadas. Muévelas en la escena sin Play y guarda (Ctrl + S).");
    }

    static PuntoRejilla Marca(string nombre, Sprite sp, Vector3 pos, float escala, bool volteada)
    {
        var go = GameObject.Find(nombre);
        if (go == null) { go = new GameObject(nombre); Undo.RegisterCreatedObjectUndo(go, nombre); }
        go.transform.position = new Vector3(pos.x, pos.y, 0f);
        go.transform.localScale = Vector3.one * escala;
        var sr = go.GetComponent<SpriteRenderer>();
        if (sr == null) sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sp; sr.flipX = volteada; sr.sortingOrder = 2;
        var pr = go.GetComponent<PuntoRejilla>();
        if (pr == null) pr = go.AddComponent<PuntoRejilla>();
        return pr;
    }
}
#endif
