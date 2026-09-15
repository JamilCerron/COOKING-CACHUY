//using System.Collections;
//using UnityEngine;
//using UnityEngine.EventSystems;

//public class SistemaOlla : MonoBehaviour
//{
//    public Ingrediente ingredienteACocinar;
//    public Tapa tapaOlla;

//    private void OnEnable()
//    {
//        if (tapaOlla != null)
//        {
//            tapaOlla.seHaIniciadoCoccionOlla += EjecutarTemporizador;
//        }
//    }

//    private void OnDisable()
//    {
//        if (tapaOlla != null)
//        {
//            tapaOlla.seHaIniciadoCoccionOlla -= EjecutarTemporizador;
//        }
//    }

//    void EjecutarTemporizador()
//    {
//        StartCoroutine(IniciarTemporizadorOlla());
//    }

//    IEnumerator IniciarTemporizadorOlla()
//    {
//        yield return new WaitForSeconds(4);
//        ingredienteACocinar.estadoCoccionActual = Ingrediente.EstadoCoccion.Cocido;

//        Debug.Log($"{ingredienteACocinar} se ha cocido");
//        //yield return new WaitForSeconds(4);

//        //Debug.Log($"{ingredienteACocinar} se ha quemado");
//        //ingredienteACocinar.estadoCoccionActual = Ingrediente.EstadoCoccion.Quemado;
//    }

//}