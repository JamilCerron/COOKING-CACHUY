using UnityEngine;

public class ReproductorMusica : MonoBehaviour
{
    [Header("AUDIO SOURCE")]
    [SerializeField] private AudioSource fuenteMusica;
    [SerializeField] private AudioSource fuenteAmbiente;

    [Header("MENU")]
    [SerializeField] private AudioClip musicaMenu;

    [Header("GAMEPLAY")]
    [SerializeField] private AudioClip musicaJuego;
    [SerializeField] private AudioClip musicaJuegoAcelerada;
    [SerializeField] private AudioClip ambiente;

    private void Start()
    {
        ReproducirMusicaMenu();

        if (SistemaTemporizadorDeJuego.Instancia != null)
            SistemaTemporizadorDeJuego.Instancia.OnMitadTiempo += ReproducirMusicaJuegoAcelerada;
    }

    private void OnDestroy()
    {
        if (SistemaTemporizadorDeJuego.Instancia != null)
            SistemaTemporizadorDeJuego.Instancia.OnMitadTiempo -= ReproducirMusicaJuegoAcelerada;
    }

    public void ReproducirMusicaMenu()
    {
        ReproducirReiniciando(fuenteMusica, musicaMenu);
    }

    public void ReproducirMusicaJuego()
    {
        ReproducirReiniciando(fuenteMusica, musicaJuego);
    }

    public void ReproducirMusicaJuegoAcelerada()
    {
        // Evita reiniciarla si ya está sonando
        if (fuenteMusica != null && fuenteMusica.isPlaying && fuenteMusica.clip == musicaJuegoAcelerada)
            return;

        ReproducirReiniciando(fuenteMusica, musicaJuegoAcelerada);
    }

    public void ReproducirAmbiente()
    {
        if (fuenteAmbiente == null || ambiente == null)
            return;

        // Si ya está sonando, no lo reinicies
        if (fuenteAmbiente.isPlaying && fuenteAmbiente.clip == ambiente)
            return;

        ReproducirReiniciando(fuenteAmbiente, ambiente);
    }

    public void DetenerAmbiente()
    {
        if (fuenteAmbiente == null)
            return;

        fuenteAmbiente.Stop();
    }

    // Cancela música y ambiente (por ejemplo, en la derrota)
    public void DetenerMusica()
    {
        if (fuenteMusica != null)
            fuenteMusica.Stop();

        DetenerAmbiente();
    }

    private void ReproducirReiniciando(AudioSource fuente, AudioClip clip)
    {
        if (fuente == null || clip == null)
            return;

        fuente.Stop();
        fuente.clip = clip;
        fuente.loop = true;
        fuente.Play();
    }
}