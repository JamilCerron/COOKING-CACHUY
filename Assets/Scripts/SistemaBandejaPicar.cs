//using UnityEngine;

//public class SistemaBandejaPicar : MonoBehaviour
//{
//    Collider2D colliderBandejaPicar;
//    [SerializeField] Transform puntoColocacion;
//    GameObject ingredienteEnTabla;

//    private void Start()
//    {
//        colliderBandejaPicar = GetComponent<Collider2D>();
//    }

//    private void OnTriggerEnter2D(Collider2D collision)
//    {
//        if (collision.CompareTag("Ingrediente"))
//        {
//            Debug.Log("Ingrediente detectado en la bandeja de picar: " + collision.gameObject.name);
//            ingredienteEnTabla = collision.gameObject;
//            AcomodarIngrediente(ingredienteEnTabla);
//        }
//    }

//    void AcomodarIngrediente(GameObject ingredienteEnTabla)
//    {
//        Ingrediente scriptIngredienteColisionado = ingredienteEnTabla.GetComponent<Ingrediente>();
//        ArrastrarYSoltar scriptArrastrarYSoltarColisionado = ingredienteEnTabla.GetComponent<ArrastrarYSoltar>();

//        scriptIngredienteColisionado.CambiarEstadoCorte(Ingrediente.EstadoCorte.Cortando);
//        scriptArrastrarYSoltarColisionado.CambiarEstadoBloqueado(ArrastrarYSoltar.EstadoBloqueado.Bloqueado);

//        ingredienteEnTabla.transform.position = puntoColocacion.position;
//    }

    
//    //void DetectarIngrediente()
//    //{
//    //    Collider2D[] objetos = Physics2D.OverlapPointAll(transform.position);

//    //    foreach (Collider2D objeto in objetos)
//    //    {
//    //        if (objeto.CompareTag("BandejaDeCortar"))
//    //        {
//    //            Transform punto = objeto.transform.Find("PuntoColocacion");

//    //            if (punto != null)
//    //            {
//    //                transform.position = punto.position;

//    //                CambiarEstadoBloqueado(EstadoBloqueado.Bloqueado);
//    //                ingrediente.CambiarEstadoCorte(Ingrediente.EstadoCorte.Cortado);
//    //            }

//    //            return;
//    //        }

//    //        else if (objeto.CompareTag("AguaOlla"))
//    //        {
//    //            //olla.ingredienteACocinar = gameObject.GetComponent<Ingrediente>();
//    //            gameObject.GetComponent<SpriteRenderer>().enabled = false;
//    //            CambiarEstadoBloqueado(EstadoBloqueado.Bloqueado);

//    //            return;

//    //        }

//    //        else if (objeto.CompareTag("FondoSarten"))
//    //        {
//    //            //sarten.ingredienteACocinar = GetComponent<Ingrediente>();

//    //            gameObject.GetComponent<SpriteRenderer>().enabled = false;
//    //            CambiarEstadoBloqueado(EstadoBloqueado.Bloqueado);

//    //            return;
//    //        }

//    //        else if (objeto.CompareTag("FondoPlato"))
//    //        {


//    //        }
//    //    }
//    //}






//}
