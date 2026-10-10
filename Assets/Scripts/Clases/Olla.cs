using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class Olla : Cocinador
{
    protected override Ingrediente.Estado ObtenerEstadoFinal()
    {
        return Ingrediente.Estado.Cocido;
    }
}
