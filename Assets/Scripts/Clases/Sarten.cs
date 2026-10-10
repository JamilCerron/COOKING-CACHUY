using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class Sarten : Cocinador
{
    protected override Ingrediente.Estado ObtenerEstadoFinal()
    {
        return Ingrediente.Estado.Frito;
    }
}
