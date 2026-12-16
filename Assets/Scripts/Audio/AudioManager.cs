using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Volumes")]
    [Range(0f, 1f)] [SerializeField] private float volumeMusica = 0.35f;
    [Range(0f, 1f)] [SerializeField] private float volumeSFX = 0.8f;

    [Header("Trilhas Sonoras")]
    [SerializeField] private AudioClip musicaCampus;
    [SerializeField] private AudioClip musicaBatalha;

    [Header("Efeitos Sonoros (SFX)")]
    [SerializeField] private AudioClip sfxClique;
    [SerializeField] private AudioClip sfxDialogo;
    [SerializeField] private AudioClip sfxInicioBatalha;
    [SerializeField] private AudioClip sfxAcerto;
    [SerializeField] private AudioClip sfxErro;
    [SerializeField] private AudioClip sfxVitoria;
    [SerializeField] private AudioClip sfxDerrota;

    private AudioSource musicaSource;
    private AudioSource sfxSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        musicaSource = gameObject.AddComponent<AudioSource>();
        musicaSource.loop = true;
        musicaSource.playOnAwake = false;
        musicaSource.volume = volumeMusica;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.loop = false;
        sfxSource.playOnAwake = false;
        sfxSource.volume = volumeSFX;
    }

    private void Start()
    {
        TocarMusicaCampus();
    }

    public void TocarMusicaCampus() => TrocarMusica(musicaCampus);
    public void TocarMusicaBatalha() => TrocarMusica(musicaBatalha);

    public void PararMusica()
    {
        if (musicaSource != null) musicaSource.Stop();
    }

    private void TrocarMusica(AudioClip novaTrilha)
    {
        if (musicaSource == null || novaTrilha == null) return;
        if (musicaSource.clip == novaTrilha && musicaSource.isPlaying) return;

        musicaSource.clip = novaTrilha;
        musicaSource.volume = volumeMusica;
        musicaSource.Play();
    }

    public void TocarClique() => TocarSFX(sfxClique);
    public void TocarDialogo() => TocarSFX(sfxDialogo);
    public void TocarInicioBatalha() => TocarSFX(sfxInicioBatalha);
    public void TocarAcerto() => TocarSFX(sfxAcerto);
    public void TocarErro() => TocarSFX(sfxErro);
    public void TocarVitoria() => TocarSFX(sfxVitoria);
    public void TocarDerrota() => TocarSFX(sfxDerrota);

    private void TocarSFX(AudioClip clip)
    {
        if (sfxSource == null || clip == null) return;
        sfxSource.PlayOneShot(clip, volumeSFX);
    }
}