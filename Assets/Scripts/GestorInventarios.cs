using UnityEngine;
using System.Collections.Generic;

public class GestorInventarios : MonoBehaviour
{
    public static GestorInventarios Instancia;
    private void Awake()
    {
        if (Instancia == null)
        {
            Instancia = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public Transform inventarioRejilla;

    public List<Transform> posicionesInventarioTotalRejilla = new List<Transform>();
    public List<Transform> posicionesInventarioRejilla = new List<Transform>();

    public List<Transform> posicionesInventarioCorte = new List<Transform>();
    public List<Transform> posicionesInventarioOlla = new List<Transform>();
    public List<Transform> posicionesInventarioSarten = new List<Transform>();
    public List<Transform> posicionesInventarioEnsamblado = new List<Transform>();


    public void MoverInventarioRejillaACoccion()
    {
        inventarioRejilla.position= posicionesInventarioTotalRejilla[1].position;   
    }

    public void MoverInventarioRejillaACorte()
    {
        inventarioRejilla.position = posicionesInventarioTotalRejilla[0].position;
    }

    public void AñadirIngredienteARejilla(GameObject nuevoIngrediente)
    {
        foreach (Transform posicion in posicionesInventarioRejilla)
        {
            if (posicion.childCount == 0)
            {
                nuevoIngrediente.transform.SetParent(posicion);

                nuevoIngrediente.transform.localPosition = Vector3.zero;

                nuevoIngrediente.GetComponent<ArrastrarYSoltar>().posicionInicial = nuevoIngrediente.transform.position;

                return;
            }
        }
    }

}
