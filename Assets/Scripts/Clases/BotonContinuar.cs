using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class BotonContinuar : MonoBehaviour
{
    private void OnEnable()
    {
        GetComponent<Button>().interactable = GameManager.HayPartidaGuardada;
    }
}