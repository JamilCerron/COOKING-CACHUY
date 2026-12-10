using System;
using UnityEngine;
using System.Collections;
public class SistemaRecaudacion : MonoBehaviour
{
    [Header("AUDIO")]
    [SerializeField] private ReproductorMusica reproductorMusica;
    [SerializeField] private ReproductorSFX reproductorSFX;
    [SerializeField] private AudioClip clip_derrota;
    [SerializeField] private AudioClip clip_victoria;
    [SerializeField] private AudioClip clip_contadorDinero;

    private int cuotaDiaria = 50;
    private int dineroAcumulado = 0;
    public int DineroAcumulado => dineroAcumulado;
    public bool CuotaCumplida => dineroAcumulado >= cuotaDiaria;
    public event Action<int> OnRecaudacionActualizada;
    public event Action<int> OnCuotaActualizada;

    public void ReiniciarDineroAcumulado()
    {
        dineroAcumulado = 0;
        OnRecaudacionActualizada?.Invoke(dineroAcumulado);
    }

    public void EmpezarARecogerDinero(int cantidadRecogida)
    {
        StartCoroutine(RecogerDinero(cantidadRecogida));
    }
    private IEnumerator RecogerDinero(int cantidad)
    {
        dineroAcumulado += cantidad;
        OnRecaudacionActualizada?.Invoke(dineroAcumulado);

        yield return new WaitForSeconds(1);
        reproductorSFX.ReproducirSFX_Corto(clip_contadorDinero);
    }

    public void ActualizarCuotaDiaria(int nuevaCuota)
    {
        cuotaDiaria = nuevaCuota;
        OnCuotaActualizada?.Invoke(cuotaDiaria);
    }

    private void Start()
    {
        if (GameManager.Instancia != null)
        {
            GameManager.Instancia.OnNivelCargado += AplicarNivel;
            ActualizarCuotaDiaria(GameManager.Instancia.NivelActual.cuotaDiaria);
        }

        ReiniciarDineroAcumulado();
    }

    private void AplicarNivel(ConfiguracionNivel nivel)
    {
        ActualizarCuotaDiaria(nivel.cuotaDiaria);
        ReiniciarDineroAcumulado();
    }

    private void OnDestroy()
    {
        if (GameManager.Instancia != null)
            GameManager.Instancia.OnNivelCargado -= AplicarNivel;
    }

    public void CobrarCuotaDiaria()
    {
        if (CuotaCumplida)
        {
            Debug.Log("Cuota diaria alcanzada.");
            ReproducirVictoria();
            return;
        }

        Debug.Log("No se pudo alcanzar la cuota diaria.");
        ReproducirDerrota();
    }

    private void ReproducirDerrota()
    {
        DetenerAudioDeJuego();

        if (reproductorSFX != null)
            reproductorSFX.ReproducirSFX_Corto(clip_derrota);
    }

    private void ReproducirVictoria()
    {
        DetenerAudioDeJuego();

        if (reproductorSFX != null)
            reproductorSFX.ReproducirSFX_Corto(clip_victoria);
    }

    private void DetenerAudioDeJuego()
    {
        if (reproductorMusica != null)
            reproductorMusica.DetenerMusica();

        if (reproductorSFX != null)
            reproductorSFX.DetenerTodosLosSFX();
    }
}