//using System.Collections;
//using UnityEngine;
//using UnityEngine.EventSystems;

//public class SistemaSarten : MonoBehaviour
//{
//    public Ingrediente ingredienteACocinar;
//    public Tapa tapaSarten;

//    private void OnEnable()
//    {       
//            tapaSarten.seHaIniciadoCoccionSarten += EjecutarTemporizador;
//    }

//    private void OnDisable()
//    {
//            tapaSarten.seHaIniciadoCoccionSarten -= EjecutarTemporizador;
//    }

//    void EjecutarTemporizador()
//    {
//        Debug.Log("Se ha iniciado temporiazdor sarten");
//        StartCoroutine(IniciarTemporizadorSarten());
//    }

//    IEnumerator IniciarTemporizadorSarten()
//    {
//        yield return new WaitForSeconds(4);
//        ingredienteACocinar.estadoCoccionActual = Ingrediente.EstadoCoccion.Cocido;

//        Debug.Log($"{ingredienteACocinar} se ha cocido");
//        //yield return new WaitForSeconds(4);

//        //Debug.Log($"{ingredienteACocinar} se ha quemado");
//        //ingredienteACocinar.estadoCoccionActual = Ingrediente.EstadoCoccion.Quemado;
//    }

//}