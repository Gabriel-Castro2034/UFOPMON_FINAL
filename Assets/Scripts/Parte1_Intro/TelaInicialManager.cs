using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TelaInicialManager : MonoBehaviour
{
    [Header("Configurações de Cena")]
    public string nomeCenaLaboratorio = "02_Laboratorio";

    [Header("Áudio (Opcional)")]
    public AudioClip musicaTelaInicial;
    public AudioClip sfxClique;
    [Range(0f, 1f)] public float volumeMusica = 0.35f;
    [Range(0f, 1f)] public float volumeSFX = 0.85f;

    private AudioSource musicaSource;
    private AudioSource sfxSource;
    private bool carregandoCena = false;

    private void Awake()
    {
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
        if (musicaTelaInicial != null)
        {
            musicaSource.clip = musicaTelaInicial;
            musicaSource.Play();
        }
    }

    public void IniciarJogo()
    {
        if (carregandoCena) return;
        carregandoCena = true;

        if (sfxClique != null && sfxSource != null)
        {
            StartCoroutine(RotinaIniciarComSom());
        }
        else
        {
            SceneManager.LoadScene(nomeCenaLaboratorio);
        }
    }

    private IEnumerator RotinaIniciarComSom()
    {
        sfxSource.PlayOneShot(sfxClique, volumeSFX);
        yield return new WaitForSeconds(0.15f);
        SceneManager.LoadScene(nomeCenaLaboratorio);
    }

    public void SairDoJogo()
    {
        if (sfxClique != null && sfxSource != null)
            sfxSource.PlayOneShot(sfxClique, volumeSFX);

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}