using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class BotonLlamar : MonoBehaviour
{
    [SerializeField] private string numero = "900907422";

    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(Llamar);
    }

    private void Llamar()
    {
        if (!string.IsNullOrWhiteSpace(numero))
            Application.OpenURL("tel:" + numero.Replace(" ", ""));
    }
}
