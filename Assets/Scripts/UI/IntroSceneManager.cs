using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class IntroSceneManager : MonoBehaviour
{
    [Header("Cena do Jogo")]
    [SerializeField] private string nomeCenaOverworld = "Overworld";

    [Header("Referências da UI")]
    [SerializeField] private TMP_Text speakerNameText;
    [SerializeField] private TMP_Text dialogueBodyText;
    [SerializeField] private Button nextButton;
    [SerializeField] private TMP_Text nextButtonText;
    [SerializeField] private Image fadeOverlay;

    [Header("Falas do Ian (Objetivo e Controles)")]
    [SerializeField] private string nomePersonagem = "Ian";
    [TextArea(2, 4)]
    [SerializeField] private string[] falasIntroducao =
    {
        "E aí! Bem-vindo ao campus. O semestre está acabando e você precisa ser aprovado nas 3 matérias para passar!",
        "Use WASD ou as Setas para andar pelo campus e aperte E ou Espaço para conversar e desafiar os 3 professores.",
        "Atenção na batalha: cada professor cobra uma matéria específica. Equipe o livro certo na mochila, senão você não vai entender nada das perguntas!",
        "Você tem 20 segundos para responder cada questão antes de perder energia. Boa sorte na prova!"
    };

    [Header("Áudio (Opcional)")]
    [SerializeField] private AudioClip musicaIntro;
    [SerializeField] private AudioClip sfxDialogo;
    [SerializeField] private AudioClip sfxClique;
    [Range(0f, 1f)] [SerializeField] private float volumeMusica = 0.35f;

    private int indiceFalaAtual;
    private bool carregandoJogo;
    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.loop = true;
        audioSource.playOnAwake = false;
        audioSource.volume = volumeMusica;

        if (nextButton != null)
        {
            nextButton.onClick.AddListener(AvancarFala);
        }

        if (fadeOverlay != null)
        {
            Color c = fadeOverlay.color;
            c.a = 0f;
            fadeOverlay.color = c;
        }
    }

    private void Start()
    {
        if (musicaIntro != null)
        {
            audioSource.clip = musicaIntro;
            audioSource.Play();
        }

        if (speakerNameText != null)
            speakerNameText.text = nomePersonagem;

        indiceFalaAtual = 0;
        ExibirFalaAtual(false);
    }

    private void Update()
    {
        if (carregandoJogo) return;

        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.eKey.wasPressedThisFrame
            || keyboard.spaceKey.wasPressedThisFrame
            || keyboard.enterKey.wasPressedThisFrame)
        {
            AvancarFala();
        }
    }

    public void AvancarFala()
    {
        if (carregandoJogo) return;

        indiceFalaAtual++;

        if (indiceFalaAtual < falasIntroducao.Length)
        {
            ExibirFalaAtual(true);
        }
        else
        {
            StartCoroutine(RotinaIniciarOverworld());
        }
    }

    private void ExibirFalaAtual(bool tocarSom)
    {
        if (falasIntroducao == null || falasIntroducao.Length == 0) return;

        if (dialogueBodyText != null)
            dialogueBodyText.text = falasIntroducao[indiceFalaAtual];

        if (nextButtonText != null)
        {
            bool ultimaFala = indiceFalaAtual == falasIntroducao.Length - 1;
            nextButtonText.text = ultimaFala ? "Começar! [E] >>" : "Continuar [E] >>";
        }

        if (tocarSom && sfxDialogo != null && audioSource != null)
        {
            audioSource.PlayOneShot(sfxDialogo, 0.85f);
        }
    }

    private IEnumerator RotinaIniciarOverworld()
    {
        carregandoJogo = true;

        if (sfxClique != null && audioSource != null)
            audioSource.PlayOneShot(sfxClique, 0.9f);

        if (fadeOverlay != null)
        {
            float tempo = 0f;
            float duracao = 0.35f;
            Color c = fadeOverlay.color;

            while (tempo < duracao)
            {
                tempo += Time.deltaTime;
                c.a = Mathf.Lerp(0f, 1f, tempo / duracao);
                fadeOverlay.color = c;
                yield return null;
            }
        }

        SceneManager.LoadScene(nomeCenaOverworld);
    }
}