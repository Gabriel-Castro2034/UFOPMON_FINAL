using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }

    [Header("Referências da UI")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text speakerNameText;
    [SerializeField] private TMP_Text dialogueBodyText;
    [SerializeField] private GameObject continueHint;

    [Header("Opções de Resposta")]
    [SerializeField] private GameObject choicesPanel;
    [SerializeField] private Button choiceButton1;
    [SerializeField] private TMP_Text choiceButton1Text;
    [SerializeField] private Button choiceButton2;
    [SerializeField] private TMP_Text choiceButton2Text;

    public bool EstaAberto { get; private set; }

    private string[] falasAtuais;
    private int indiceFala;
    private bool temOpcoesPendentes;
    private bool mostrandoOpcoes;
    private bool abriuNesteFrame;

    private Action acaoOpcao1;
    private Action acaoOpcao2;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        choiceButton1.onClick.AddListener(() => SelecionarOpcao(1));
        choiceButton2.onClick.AddListener(() => SelecionarOpcao(2));

        dialoguePanel.SetActive(false);
        choicesPanel.SetActive(false);
    }

    private void Update()
    {
        if (!EstaAberto || mostrandoOpcoes) return;

        // Evita que o mesmo toque de tecla que abriu o diálogo já pule a 1ª frase
        if (abriuNesteFrame)
        {
            abriuNesteFrame = false;
            return;
        }

        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        bool avancar = keyboard.eKey.wasPressedThisFrame
                    || keyboard.spaceKey.wasPressedThisFrame
                    || keyboard.enterKey.wasPressedThisFrame;

        if (avancar)
        {
            AvancarFala();
        }
    }

    public void IniciarDialogoSimples(string nomeFalante, string[] falas)
    {
        if (falas == null || falas.Length == 0) return;

        temOpcoesPendentes = false;
        acaoOpcao1 = null;
        acaoOpcao2 = null;

        AbrirCaixa(nomeFalante, falas);
    }

    public void IniciarDialogoComOpcoes(
        string nomeFalante,
        string[] falas,
        string textoOp1,
        string textoOp2,
        Action onEscolherOpcao1,
        Action onEscolherOpcao2)
    {
        if (falas == null || falas.Length == 0) return;

        temOpcoesPendentes = true;
        choiceButton1Text.text = textoOp1;
        choiceButton2Text.text = textoOp2;
        acaoOpcao1 = onEscolherOpcao1;
        acaoOpcao2 = onEscolherOpcao2;

        AbrirCaixa(nomeFalante, falas);
    }

    private void AbrirCaixa(string nomeFalante, string[] falas)
    {
        falasAtuais = falas;
        indiceFala = 0;
        mostrandoOpcoes = false;
        abriuNesteFrame = true;
        EstaAberto = true;

        speakerNameText.text = nomeFalante;
        dialogueBodyText.text = falasAtuais[0];

        dialoguePanel.SetActive(true);
        choicesPanel.SetActive(false);
        if (continueHint != null) continueHint.SetActive(true);
        AudioManager.Instance?.TocarDialogo();
    }

    private void AvancarFala()
    {
        indiceFala++;

        if (indiceFala < falasAtuais.Length)
        {
            dialogueBodyText.text = falasAtuais[indiceFala];
            AudioManager.Instance?.TocarDialogo();
            return;
        }

        if (temOpcoesPendentes)
        {
            mostrandoOpcoes = true;
            choicesPanel.SetActive(true);
            if (continueHint != null) continueHint.SetActive(false);
            AudioManager.Instance?.TocarDialogo();
        }
        else
        {
            AudioManager.Instance?.TocarClique();
            FecharDialogo();
        }
    }

    private void SelecionarOpcao(int numero)
    {
        Action callback = numero == 1 ? acaoOpcao1 : acaoOpcao2;
        AudioManager.Instance?.TocarClique();
        // Fecha o diálogo atual antes de chamar a próxima ação (novo diálogo ou batalha)
        FecharDialogo();
        callback?.Invoke();
    }

    private void FecharDialogo()
    {
        EstaAberto = false;
        mostrandoOpcoes = false;
        temOpcoesPendentes = false;

        choicesPanel.SetActive(false);
        dialoguePanel.SetActive(false);

        GameProgressManager.Instance?.VerificarExibirVitoriaFinal();
    }
}