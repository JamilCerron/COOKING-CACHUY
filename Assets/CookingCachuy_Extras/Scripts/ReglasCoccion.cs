using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// Reglas para saber si un ingrediente puede entrar a la olla o a la sartén.
/// Las usan Olla.cs y Sarten.cs.
public static class ReglasCoccion
{
    // Estos no se cortan: van directo a cocinar
    static readonly Ingrediente.TipoIngrediente[] SinCortar =
    {
        Ingrediente.TipoIngrediente.Arroz,
        Ingrediente.TipoIngrediente.Arverja,
    };

    public static bool Permitido(Ingrediente ing, List<Ingrediente.TipoIngrediente> permitidos, string donde)
    {
        if (ing == null) return false;

        if (permitidos != null && permitidos.Count > 0 && !permitidos.Contains(ing.tipoIngrediente))
            return Rechazar(ing, $"{ing.tipoIngrediente} no se puede poner en la {donde}.");

        var estado = ing.ObtenerEstado();
        if (estado == Ingrediente.Estado.Cocido || estado == Ingrediente.Estado.Frito || estado == Ingrediente.Estado.Quemado)
            return Rechazar(ing, $"{ing.tipoIngrediente} ya está {estado}.");

        bool necesitaCorte = System.Array.IndexOf(SinCortar, ing.tipoIngrediente) < 0;
        if (necesitaCorte && estado != Ingrediente.Estado.Cortado)
            return Rechazar(ing, $"Primero hay que cortar {ing.tipoIngrediente}.");

        return true;
    }

    static bool Rechazar(Ingrediente ing, string motivo)
    {
        Debug.Log("[Cocción] " + motivo);
        var sr = ing.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            var p = ing.GetComponent<ParpadeoRechazo>();
            if (p == null) p = ing.gameObject.AddComponent<ParpadeoRechazo>();
            p.Parpadear(sr);
        }
        return false;
    }
}

/// Parpadeo rojo cuando un ingrediente es rechazado.
public class ParpadeoRechazo : MonoBehaviour
{
    Coroutine c;
    public void Parpadear(SpriteRenderer sr)
    {
        if (c != null) StopCoroutine(c);
        c = StartCoroutine(Hacer(sr));
    }
    IEnumerator Hacer(SpriteRenderer sr)
    {
        Color baseCol = Color.white;
        for (int i = 0; i < 3; i++)
        {
            sr.color = new Color(1f, 0.35f, 0.35f, 1f);
            yield return new WaitForSeconds(0.08f);
            sr.color = baseCol;
            yield return new WaitForSeconds(0.08f);
        }
        c = null;
    }
}
