using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class LaboratorioDialogoManager : MonoBehaviour
{
    [Header("Elementos da Tela")]
    public Image fundoLaboratorio;
    public TMP_Text textoDialogo;
    public GameObject painelEscolhaLivros;

    [Header("Imagens do Laboratorio")]
    public Sprite imagemIanSozinho;
    public Sprite imagemIanComGeminiEPC;

    [Header("Pop-Up de Itens Adquiridos (PC e Gemini)")]
    [Tooltip("Em qual fala de 'Falas Depois Da Escolha' o pop-up aparece (0 = primeira, 1 = segunda)")]
    public int indiceFalaEntregaReforcos = 1;
    public GameObject painelDestaqueReforcos;
    public Image fundoEscuroPopUp;
    [Range(0f, 1f)]
    public float opacidadeFundoEscuro = 0.65f;

    [Header("Configuracoes")]
    public float velocidadeDigitacao = 0.03f;
    public string nomeProximaCena = "03_TransicaoOnibus";

    [Header("Audio (Opcional)")]
    public AudioClip musicaLaboratorio;
    public AudioClip sfxDialogo;
    public AudioClip sfxClique;
    public AudioClip sfxItemAdquirido;
    [Range(0f, 1f)] public float volumeMusica = 0.35f;
    [Range(0f, 1f)] public float volumeSFX = 0.85f;

    [Header("1. Falas ANTES de escolher o livro (Ian sozinho)")]
    [TextArea(2, 4)]
    public string[] falasAntesDaEscolha = new string[]
    {
        "IAN: Bem-vindo ao nosso laboratório de Computação Gráfica!"
    };

    [Header("2. Falas DEPOIS de escolher o livro (Ian entrega PC e Gemini)")]
    [TextArea(2, 4)]
    public string[] falasDepoisDaEscolha = new string[]
    {
        "IAN: Boa escolha! O livro {LIVRO} agora é a sua arma principal!",
        "IAN: E pra reforçar seu arsenal, leva também o Computador e o Gemini! Agora você tem 3 armas contra a professora Gilda.",
        "IAN: Corre pro ponto que o ônibus pra UFOP já tá passando — boa sorte na avaliação final!"
    };

    private enum Fase { FalasIniciais, EscolhendoLivro, FalasFinais }
    private Fase faseAtual = Fase.FalasIniciais;

    private int indiceAtual = 0;
    private Coroutine rotinaDigitacao;
    private Coroutine rotinaPopUp;
    private Coroutine rotinaFadeFundo;
    private bool estaDigitando = false;
    private string textoAtualCompleto = "";
    private int frameBloqueioClique = -1;

    private AudioSource musicaSource;
    private AudioSource sfxSource;

    void Awake()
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

    void Start()
    {
        if (musicaLaboratorio != null)
        {
            musicaSource.clip = musicaLaboratorio;
            musicaSource.Play();
        }

        if (painelEscolhaLivros != null)
            painelEscolhaLivros.SetActive(false);

        EsconderPopUp();

        if (fundoLaboratorio != null && imagemIanSozinho != null)
            fundoLaboratorio.sprite = imagemIanSozinho;

        faseAtual = Fase.FalasIniciais;
        indiceAtual = 0;
        IniciarFala(falasAntesDaEscolha[indiceAtual], false);
    }

    void Update()
    {
        if (faseAtual == Fase.EscolhendoLivro) return;
        if (Time.frameCount <= frameBloqueioClique) return;

        bool apertouAvancar = false;

        #if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null &&
            (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.enterKey.wasPressedThisFrame))
        {
            apertouAvancar = true;
        }
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            apertouAvancar = true;
        }
        #else
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetMouseButtonDown(0))
        {
            apertouAvancar = true;
        }
        #endif

        if (!apertouAvancar) return;

        if (estaDigitando)
        {
            if (rotinaDigitacao != null)
                StopCoroutine(rotinaDigitacao);

            textoDialogo.text = textoAtualCompleto;
            estaDigitando = false;
            return;
        }

        indiceAtual++;

        if (faseAtual == Fase.FalasIniciais)
        {
            if (indiceAtual < falasAntesDaEscolha.Length)
            {
                IniciarFala(falasAntesDaEscolha[indiceAtual], true);
            }
            else
            {
                TocarSFX(sfxDialogo);
                faseAtual = Fase.EscolhendoLivro;
                if (painelEscolhaLivros != null)
                    painelEscolhaLivros.SetActive(true);
            }
        }
        else if (faseAtual == Fase.FalasFinais)
        {
            if (indiceAtual < falasDepoisDaEscolha.Length)
            {
                AtualizarVisualFalaFinal(indiceAtual);
                IniciarFala(FormatarTexto(falasDepoisDaEscolha[indiceAtual]), true);
            }
            else
            {
                TocarSFX(sfxClique);
                SceneManager.LoadScene(nomeProximaCena);
            }
        }
    }

    public void EscolherLivro(string nomeLivro)
    {
        TocarSFX(sfxClique);

        // Salva na classe estática (para o jogo rodando) e no PlayerPrefs (backup)
        DadosDoJogo.SalvarLivroEscolhido(nomeLivro);

        frameBloqueioClique = Time.frameCount;

        if (painelEscolhaLivros != null)
            painelEscolhaLivros.SetActive(false);

        faseAtual = Fase.FalasFinais;
        indiceAtual = 0;

        AtualizarVisualFalaFinal(indiceAtual);
        IniciarFala(FormatarTexto(falasDepoisDaEscolha[indiceAtual]), false);
    }

    void AtualizarVisualFalaFinal(int indice)
    {
        if (indice == indiceFalaEntregaReforcos)
        {
            if (fundoLaboratorio != null && imagemIanComGeminiEPC != null)
                fundoLaboratorio.sprite = imagemIanComGeminiEPC;

            DadosDoJogo.recebeuReforcos = true;
            TocarSFX(sfxItemAdquirido != null ? sfxItemAdquirido : sfxClique);
            MostrarPopUp();
        }
        else
        {
            if (indice < indiceFalaEntregaReforcos && fundoLaboratorio != null && imagemIanSozinho != null)
                fundoLaboratorio.sprite = imagemIanSozinho;

            EsconderPopUp();
        }
    }

    void MostrarPopUp()
    {
        if (fundoEscuroPopUp != null)
        {
            fundoEscuroPopUp.gameObject.SetActive(true);
            if (rotinaFadeFundo != null) StopCoroutine(rotinaFadeFundo);
            rotinaFadeFundo = StartCoroutine(AnimarFadeFundo());
        }

        if (painelDestaqueReforcos != null)
        {
            painelDestaqueReforcos.SetActive(true);
            if (rotinaPopUp != null) StopCoroutine(rotinaPopUp);
            rotinaPopUp = StartCoroutine(AnimarPopUp(painelDestaqueReforcos.transform));
        }
    }

    void EsconderPopUp()
    {
        if (rotinaPopUp != null) StopCoroutine(rotinaPopUp);
        if (rotinaFadeFundo != null) StopCoroutine(rotinaFadeFundo);

        if (painelDestaqueReforcos != null)
            painelDestaqueReforcos.SetActive(false);

        if (fundoEscuroPopUp != null)
            fundoEscuroPopUp.gameObject.SetActive(false);
    }

    IEnumerator AnimarFadeFundo()
    {
        float duracao = 0.2f;
        float tempo = 0f;
        Color cor = fundoEscuroPopUp.color;
        cor.a = 0f;
        fundoEscuroPopUp.color = cor;

        while (tempo < duracao)
        {
            tempo += Time.deltaTime;
            cor.a = Mathf.Lerp(0f, opacidadeFundoEscuro, Mathf.Clamp01(tempo / duracao));
            fundoEscuroPopUp.color = cor;
            yield return null;
        }

        cor.a = opacidadeFundoEscuro;
        fundoEscuroPopUp.color = cor;
    }

    IEnumerator AnimarPopUp(Transform alvo)
    {
        float duracao = 0.3f;
        float tempo = 0f;
        alvo.localScale = Vector3.zero;

        while (tempo < duracao)
        {
            tempo += Time.deltaTime;
            float t = Mathf.Clamp01(tempo / duracao);
            float escala = Mathf.Sin(t * Mathf.PI * 0.65f) / Mathf.Sin(Mathf.PI * 0.65f);
            alvo.localScale = Vector3.one * escala;
            yield return null;
        }

        alvo.localScale = Vector3.one;
    }

    string FormatarTexto(string texto)
    {
        return texto.Replace("{LIVRO}", DadosDoJogo.ObterLivroEscolhido());
    }

    void IniciarFala(string frase, bool tocarSom)
    {
        textoAtualCompleto = frase;

        if (tocarSom)
            TocarSFX(sfxDialogo);

        if (rotinaDigitacao != null)
            StopCoroutine(rotinaDigitacao);

        rotinaDigitacao = StartCoroutine(DigitarTexto(frase));
    }

    IEnumerator DigitarTexto(string frase)
    {
        estaDigitando = true;
        textoDialogo.text = "";

        foreach (char letra in frase)
        {
            textoDialogo.text += letra;
            yield return new WaitForSeconds(velocidadeDigitacao);
        }

        estaDigitando = false;
    }

    void TocarSFX(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip, volumeSFX);
        }
    }
}