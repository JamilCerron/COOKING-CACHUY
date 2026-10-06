using UnityEngine;
using UnityEngine.EventSystems;
using System;


public class ArrastrarYSoltar : MonoBehaviour, 
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler
{
    private Transform padreInicial;
    public Vector3 posicionInicial;

    public enum EstadoBloqueado {SinBloqueo, Bloqueado}
    public EstadoBloqueado estadoBloqueoActual = EstadoBloqueado.SinBloqueo;

    public event Action seHaSoltadoEnBandeja;
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (estadoBloqueoActual == EstadoBloqueado.Bloqueado) return;
        posicionInicial = transform.position;
        padreInicial = transform.parent;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (estadoBloqueoActual == EstadoBloqueado.Bloqueado) return;
        Vector3 posicion = Camera.main.ScreenToWorldPoint(eventData.position);
        posicion.z = transform.position.z;
        transform.position = posicion;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (estadoBloqueoActual == EstadoBloqueado.Bloqueado) return;
        
        Collider2D[] objetos = Physics2D.OverlapPointAll(transform.position);
        foreach (Collider2D objeto in objetos)
        {
            if (objeto.CompareTag("BandejaDeCortar") && gameObject.CompareTag("Ingrediente"))
            {
                if (SistemaDeCorteYCoccion.Instancia.ingredienteACortar == null)
                {
                    GestorInventarios.Instancia.ReponerIngredienteInfinito(gameObject, padreInicial);

                    transform.SetParent(null);

                    SistemaColocarIngredientesOEntradas.Instancia.ColocarIngredienteEnBandeja(transform);
                    CambiarEstadoDeBloqueo(EstadoBloqueado.Bloqueado);
                    SistemaDeCorteYCoccion.Instancia.ingredienteACortar = gameObject;
                    SistemaDeCorteYCoccion.Instancia.CambiarEstadoPreparacionBandeja(SistemaDeCorteYCoccion.EstadoPreparacionBandeja.Cortando);
                    return;
                }
                else
                {
                    Debug.Log("La bandeja esta llena");
                }
            }
            else if (objeto.CompareTag("AguaOlla") && gameObject.CompareTag("Ingrediente"))
            {
                SistemaDeCorteYCoccion.Instancia.EvaluarSiAgregarIngrediente(objeto,GetComponent<Ingrediente>());
                return;
            }
            else if (objeto.CompareTag("FondoSarten") && gameObject.CompareTag("Ingrediente"))
            {
                SistemaDeCorteYCoccion.Instancia.EvaluarSiAgregarIngrediente(objeto,GetComponent<Ingrediente>());
                return;
            }
            else if (objeto.CompareTag("BandejaFinal") && gameObject.CompareTag("Entrada"))
            {
                if (GestorDePlatillos.Instancia.platilloEnEmplatado != null)
                {
                    if (GestorDePlatillos.Instancia.AñadirEntradaAEmplatado(gameObject))
                    {
                        transform.SetParent(null);

                        //gameObject.GetComponent<SpriteRenderer>().enabled = false;
                        gameObject.GetComponent<BoxCollider2D>().enabled = false;
                        CambiarEstadoDeBloqueo(EstadoBloqueado.Bloqueado);
                    }
                    return;
                }
                else
                {
                    Debug.Log("Primero debes poner el plato principal desde el mezclador.");
                }
            }

            else if (objeto.CompareTag("ZonaDeTickect") && gameObject.CompareTag("Tickect"))
            {
                GestorDePlatillos.Instancia.AprobarEmplatado(GetComponent<Tickect>());
            }

            else if (objeto.CompareTag("BandejaDeCortar") && gameObject.CompareTag("Cuchillo") && SistemaDeCorteYCoccion.Instancia.ingredienteACortar != null && SistemaDeCorteYCoccion.Instancia.ingredienteACortar.GetComponent<Ingrediente>().estadoCorteActual != Ingrediente.EstadoCorte.Cortado)
            {
                SistemaDeCorteYCoccion.Instancia.CortarIngrediente();
            }
        }

        transform.position = posicionInicial;
    }
    public void SoltarCorrectamente()
    {
        estadoBloqueoActual = EstadoBloqueado.Bloqueado;
        GestorInventarios.Instancia.ReponerIngredienteInfinito(gameObject, padreInicial);

        transform.SetParent(null);

        gameObject.GetComponent<SpriteRenderer>().enabled = false;
        gameObject.GetComponent<BoxCollider2D>().enabled = false;
    }

    public void CambiarEstadoDeBloqueo(EstadoBloqueado nuevoEstado)
    {
        estadoBloqueoActual = nuevoEstado;
    }

    public EstadoBloqueado ObtenerEstadoBloqueado()
    {
        return estadoBloqueoActual;
    }

    //public void OnEndDrag(PointerEventData eventData)
    //{
    //    if (estadoBloqueoActual == EstadoBloqueado.Bloqueado) return;

    //    Collider2D[] objetos = Physics2D.OverlapPointAll(transform.position);

    //    foreach (Collider2D objeto in objetos)
    //    {
    //        if (objeto.CompareTag("BandejaDeCortar") && gameObject.CompareTag("Ingrediente"))
    //        {
    //            if (SistemaDeCorteYCoccion.Instancia.ingredienteACortar == null)
    //            {
    //                GestorInventarios.Instancia.ReponerIngredienteInfinito(gameObject, padreInicial);

    //                transform.SetParent(null);

    //                SistemaColocarIngredientesOEntradas.Instancia.ColocarIngredienteEnBandeja(transform);
    //                CambiarEstadoDeBloqueo(EstadoBloqueado.Bloqueado);
    //                SistemaDeCorteYCoccion.Instancia.ingredienteACortar = gameObject;
    //                SistemaDeCorteYCoccion.Instancia.CambiarEstadoPreparacionBandeja(SistemaDeCorteYCoccion.EstadoPreparacionBandeja.Cortando);
    //                return;
    //            }
    //            else
    //            {
    //                Debug.Log("La bandeja esta llena");
    //            }
    //        }

    //        else if (objeto.CompareTag("BandejaDeCortar") && gameObject.CompareTag("Cuchillo") && SistemaDeCorteYCoccion.Instancia.ingredienteACortar != null && SistemaDeCorteYCoccion.Instancia.ingredienteACortar.GetComponent<Ingrediente>().estadoCorteActual != Ingrediente.EstadoCorte.Cortado)
    //        {
    //            SistemaDeCorteYCoccion.Instancia.CortarIngrediente();
    //        }

    //        else if (objeto.CompareTag("AguaOlla") && gameObject.CompareTag("Ingrediente"))
    //        {
    //            if (SistemaDeCorteYCoccion.Instancia.ingredienteACocinarOlla == null)
    //            {
    //                GestorInventarios.Instancia.ReponerIngredienteInfinito(gameObject, padreInicial);

    //                transform.SetParent(null);

    //                gameObject.GetComponent<SpriteRenderer>().enabled = false;
    //                gameObject.GetComponent<BoxCollider2D>().enabled = false;

    //                CambiarEstadoDeBloqueo(EstadoBloqueado.Bloqueado);

    //                SistemaDeCorteYCoccion.Instancia.ingredienteACocinarOlla = gameObject;
    //                SistemaDeCorteYCoccion.Instancia.CambiarEstadoPreparacionOlla(SistemaDeCorteYCoccion.EstadoPreparacionOlla.Cociendo);

    //                return;
    //            }
    //            else
    //            {
    //                Debug.Log("La olla esta llena");
    //            }
    //        }

    //        else if (objeto.CompareTag("FondoSarten") && gameObject.CompareTag("Ingrediente"))
    //        {
    //            if (SistemaDeCorteYCoccion.Instancia.ingredienteACocinarSarten == null)
    //            {
    //                GestorInventarios.Instancia.ReponerIngredienteInfinito(gameObject, padreInicial);

    //                transform.SetParent(null);

    //                gameObject.GetComponent<SpriteRenderer>().enabled = false;
    //                gameObject.GetComponent<BoxCollider2D>().enabled = false;

    //                CambiarEstadoDeBloqueo(EstadoBloqueado.Bloqueado);

    //                SistemaDeCorteYCoccion.Instancia.CambiarEstadoPreparacionSarten(SistemaDeCorteYCoccion.EstadoPreparacionSarten.Friendo);
    //                SistemaDeCorteYCoccion.Instancia.ingredienteACocinarSarten = gameObject;

    //                return;
    //            }
    //            else
    //            {
    //                Debug.Log("El sarten esta lleno");
    //            }
    //        }

//            else if (objeto.CompareTag("BandejaFinal") && gameObject.CompareTag("Entrada"))
//            {
//                if (GestorDePlatillos.Instancia.platilloEnEmplatado != null)
//                {
//                    if (GestorDePlatillos.Instancia.AñadirEntradaAEmplatado(gameObject))
//                    {
//                        transform.SetParent(null);

//                        //gameObject.GetComponent<SpriteRenderer>().enabled = false;
//                        gameObject.GetComponent<BoxCollider2D>().enabled = false;
//                        CambiarEstadoDeBloqueo(EstadoBloqueado.Bloqueado);
//}
//return;
//                }
//                else
//{
//    Debug.Log("Primero debes poner el plato principal desde el mezclador.");
//}
//            }

//            else if (objeto.CompareTag("ZonaDeTickect") && gameObject.CompareTag("Tickect"))
//{
//    GestorDePlatillos.Instancia.AprobarEmplatado(GetComponent<Tickect>());
//}

    //        else if (objeto.CompareTag("BandejaFinal") && gameObject.CompareTag("Entrada"))
    //        {
    //            SistemaColocarIngredientesOEntradas.Instancia.ColocarIngredienteEnBandejaFinal(transform);
    //            CambiarEstadoDeBloqueo(EstadoBloqueado.Bloqueado);
    //        }
    //    }

    //    transform.position = posicionInicial;
    //}
}
