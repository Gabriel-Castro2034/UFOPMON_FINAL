using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [Header("Cenas")]
    [SerializeField] private string nomeCenaIntro = "IntroTutorial";

    [Header("Botões Principais")]
    [SerializeField] private Button btnIniciar;
    [SerializeField] private Button btnSair;

    [Header("Áudio do Menu (Opcional)")]
    [SerializeField] private AudioClip musicaMenu;
    [SerializeField] private AudioClip sfxClique;
    [Range(0f, 1f)] [SerializeField] private float volumeMusica = 0.35f;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.loop = true;
        audioSource.playOnAwake = false;
        audioSource.volume = volumeMusica;

        if (btnIniciar != null) btnIniciar.onClick.AddListener(IniciarJogo);
        if (btnSair != null) btnSair.onClick.AddListener(SairDoJogo);
    }

    private void Start()
    {
        if (musicaMenu != null)
        {
            audioSource.clip = musicaMenu;
            audioSource.Play();
        }
    }

    public void IniciarJogo()
    {
        TocarClique();
        SceneManager.LoadScene(nomeCenaIntro);
    }

    public void SairDoJogo()
    {
        TocarClique();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void TocarClique()
    {
        if (sfxClique != null && audioSource != null)
        {
            audioSource.PlayOneShot(sfxClique, 0.85f);
        }
    }
}