using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class BattleManager : MonoBehaviour
{
    public static BattleManager Instance { get; private set; }

    [Header("Catálogo dos 3 Livros Iniciais")]
    [Tooltip("Arraste aqui os 3 LivroData possíveis do jogo. Apenas o escolhido no laboratório será usado.")]
    [SerializeField] private List<LivroData> catalogoLivros = new List<LivroData>();

    [Header("Painéis Principais")]
    [SerializeField] private GameObject battlePanel;
    [SerializeField] private Image transitionOverlay;

    [Header("HUD do Oponente")]
    [SerializeField] private Image opponentSpriteImage;
    [SerializeField] private TMP_Text opponentNameText;
    [SerializeField] private Slider opponentHPSlider;
    [SerializeField] private TMP_Text opponentHPText;

    [Header("HUD do Livro do Jogador")]
    [SerializeField] private Image playerBookSpriteImage;
    [SerializeField] private TMP_Text playerBookNameText;
    [SerializeField] private Slider playerHPSlider;
    [SerializeField] private TMP_Text playerHPText;

    [Header("Log e Menus de Ação")]
    [SerializeField] private TMP_Text battleLogText;
    [SerializeField] private GameObject actionMenuPanel;
    [SerializeField] private Button btnResponder;
    [SerializeField] private Button btnComputador;
    [SerializeField] private TMP_Text btnComputadorText;
    [SerializeField] private Button btnGemini;
    [SerializeField] private TMP_Text btnGeminiText;
    [SerializeField] private Button btnFugir;

    [Header("Quiz (4 Alternativas)")]
    [SerializeField] private GameObject quizPanel;
    [SerializeField] private Button[] quizButtons = new Button[4];
    [SerializeField] private TMP_Text[] quizButtonTexts = new TMP_Text[4];

    [Header("Tempo Limite")]
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private float tempoLimitePorPergunta = 20f;

    public bool EmBatalha { get; private set; }

    private BatalhaData batalhaAtual;
    private LivroData livroEquipado;
    private Action onVitoriaCallback;

    private int hpOponente;
    private int hpLivroAtual;
    private int hpLivroMaximoEfetivo;
    private int danoAcertoEfetivo;
    private int danoErroEfetivo;
    private float tempoLimiteEfetivo;

    private int cargasComputador;
    private int cargasGemini;
    private bool dicaUsadaNaPergunta;
    private bool geminiUsadoNaPergunta;
    private HashSet<int> alternativasEliminadas = new HashSet<int>();

    private int indicePerguntaAtual;
    private bool turnoOcupado;
    private float tempoRestante;
    private bool perguntaEmAndamento;

    private readonly string[] letras = { "A", "B", "C", "D" };

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        btnResponder.onClick.AddListener(AbrirPerguntaAtual);
        if (btnComputador != null) btnComputador.onClick.AddListener(UsarComputador);
        if (btnGemini != null) btnGemini.onClick.AddListener(UsarGemini);
        btnFugir.onClick.AddListener(TentarFugir);

        for (int i = 0; i < quizButtons.Length; i++)
        {
            int indice = i;
            quizButtons[i].onClick.AddListener(() => ResponderAlternativa(indice));
        }

        if (timerText != null) timerText.gameObject.SetActive(false);
        battlePanel.SetActive(false);
        DefinirAlphaTransicao(0f);
    }

    private void Update()
    {
        if (!EmBatalha || turnoOcupado || !quizPanel.activeSelf) return;

        // Permite voltar ao menu de ações (Esc ou Backspace) para usar Computador ou Gemini
        var keyboard = Keyboard.current;
        if (keyboard != null && (keyboard.escapeKey.wasPressedThisFrame || keyboard.backspaceKey.wasPressedThisFrame))
        {
            VoltarParaMenuAcoes();
            return;
        }

        tempoRestante -= Time.deltaTime;
        AtualizarVisualTimer();

        if (tempoRestante <= 0f)
        {
            StartCoroutine(RotinaTempoEsgotado());
        }
    }

    public void IniciarBatalha(BatalhaData dadosBatalha, Action onVitoria = null)
    {
        if (EmBatalha || dadosBatalha == null || catalogoLivros.Count == 0) return;

        EmBatalha = true;
        turnoOcupado = true;
        perguntaEmAndamento = false;
        batalhaAtual = dadosBatalha;
        onVitoriaCallback = onVitoria;
        indicePerguntaAtual = 0;

        livroEquipado = ObterLivroDoJogador();
        AplicarPassivaDoLivro();
        ResetarAjudasDaPergunta();

        hpLivroAtual = hpLivroMaximoEfetivo;
        hpOponente = batalhaAtual.hpMaximo;

        StartCoroutine(RotinaEntradaBatalha());
    }

    private LivroData ObterLivroDoJogador()
    {
        string escolhido = DadosDoJogo.ObterLivroEscolhido();
        if (!string.IsNullOrEmpty(escolhido))
        {
            LivroData encontrado = catalogoLivros.Find(l =>
                l != null && l.nomeLivro.IndexOf(escolhido, StringComparison.OrdinalIgnoreCase) >= 0);

            if (encontrado != null) return encontrado;
        }

        return catalogoLivros[0];
    }

    private void AplicarPassivaDoLivro()
    {
        hpLivroMaximoEfetivo = livroEquipado.hpMaximo;
        danoAcertoEfetivo = batalhaAtual.danoAoAcertar;
        danoErroEfetivo = batalhaAtual.danoAoErrar;
        tempoLimiteEfetivo = tempoLimitePorPergunta;
        cargasComputador = 1;
        cargasGemini = 1;

        switch (livroEquipado.efeitoPassivo)
        {
            case EfeitoPassivoLivro.TempoExtraCalculo:
                tempoLimiteEfetivo += 10f;
                break;

            case EfeitoPassivoLivro.DanoCriticoCompGrafica:
                danoAcertoEfetivo = Mathf.RoundToInt(batalhaAtual.danoAoAcertar * 1.4f);
                cargasGemini += 1;
                break;

            case EfeitoPassivoLivro.EscudoEDicaOpenGL:
                hpLivroMaximoEfetivo += 50;
                danoErroEfetivo = Mathf.Max(5, Mathf.RoundToInt(batalhaAtual.danoAoErrar * 0.7f));
                cargasComputador += 1;
                break;
        }
    }

    private void ResetarAjudasDaPergunta()
    {
        dicaUsadaNaPergunta = false;
        geminiUsadoNaPergunta = false;
        alternativasEliminadas.Clear();
    }

    private IEnumerator RotinaEntradaBatalha()
    {
        AudioManager.Instance?.PararMusica();
        AudioManager.Instance?.TocarInicioBatalha();

        for (int i = 0; i < 2; i++)
        {
            yield return FadeTransicao(0f, 0.85f, 0.08f);
            yield return FadeTransicao(0.85f, 0f, 0.08f);
        }
        yield return FadeTransicao(0f, 1f, 0.25f);

        ConfigurarVisualBatalha();
        battlePanel.SetActive(true);
        actionMenuPanel.SetActive(false);
        quizPanel.SetActive(false);
        if (timerText != null) timerText.gameObject.SetActive(false);

        AudioManager.Instance?.TocarMusicaBatalha();
        battleLogText.text = $"{batalhaAtual.nomeOponente} quer testar seus conhecimentos!";

        yield return new WaitForSeconds(0.15f);
        yield return FadeTransicao(1f, 0f, 0.3f);

        yield return new WaitForSeconds(1.2f);
        battleLogText.text = $"{livroEquipado.nomeLivro} entrou em campo! ({livroEquipado.descricaoPassiva})";
        yield return new WaitForSeconds(1.5f);

        MostrarMenuAcoes();
    }

    private void ConfigurarVisualBatalha()
    {
        opponentSpriteImage.sprite = batalhaAtual.spriteBatalha;
        opponentNameText.text = batalhaAtual.nomeOponente;
        opponentHPSlider.maxValue = batalhaAtual.hpMaximo;
        opponentHPSlider.value = hpOponente;
        opponentHPText.text = $"{hpOponente} / {batalhaAtual.hpMaximo}";

        playerBookSpriteImage.sprite = livroEquipado.spriteBatalha;
        playerBookNameText.text = livroEquipado.nomeLivro;
        playerHPSlider.maxValue = hpLivroMaximoEfetivo;
        playerHPSlider.value = hpLivroAtual;
        playerHPText.text = $"{hpLivroAtual} / {hpLivroMaximoEfetivo}";

        AtualizarBotoesAjuda();
    }

    private void AtualizarBotoesAjuda()
    {
        if (btnComputador != null)
            btnComputador.interactable = cargasComputador > 0 && !dicaUsadaNaPergunta;

        if (btnComputadorText != null)
            btnComputadorText.text = $"Computador ({cargasComputador})";

        if (btnGemini != null)
            btnGemini.interactable = cargasGemini > 0 && !geminiUsadoNaPergunta;

        if (btnGeminiText != null)
            btnGeminiText.text = $"Gemini ({cargasGemini})";
    }

    private void MostrarMenuAcoes()
    {
        turnoOcupado = false;
        quizPanel.SetActive(false);
        if (timerText != null) timerText.gameObject.SetActive(false);
        AtualizarBotoesAjuda();
        actionMenuPanel.SetActive(true);

        battleLogText.text = $"O que {livroEquipado.nomeLivro} vai fazer? (Use Computador ou Gemini para ajuda)";
    }

    private void VoltarParaMenuAcoes()
    {
        AudioManager.Instance?.TocarClique();
        quizPanel.SetActive(false);
        if (timerText != null) timerText.gameObject.SetActive(false);
        AtualizarBotoesAjuda();
        actionMenuPanel.SetActive(true);
        battleLogText.text = "Escolha uma ferramenta de apoio ou clique em Responder!";
    }

    private void UsarComputador()
    {
        if (turnoOcupado || cargasComputador <= 0 || dicaUsadaNaPergunta || batalhaAtual.perguntas.Count == 0)
            return;

        AudioManager.Instance?.TocarClique();
        cargasComputador--;
        dicaUsadaNaPergunta = true;
        AtualizarBotoesAjuda();

        PerguntaData pergunta = batalhaAtual.perguntas[indicePerguntaAtual];
        string dica = string.IsNullOrWhiteSpace(pergunta.dicaComputador)
            ? "Revise com atenção os termos-chave do enunciado!"
            : pergunta.dicaComputador;

        battleLogText.text = $"[COMPUTADOR]: {dica}";
    }

    private void UsarGemini()
    {
        if (turnoOcupado || cargasGemini <= 0 || geminiUsadoNaPergunta || batalhaAtual.perguntas.Count == 0)
            return;

        AudioManager.Instance?.TocarClique();
        cargasGemini--;
        geminiUsadoNaPergunta = true;

        PerguntaData pergunta = batalhaAtual.perguntas[indicePerguntaAtual];
        List<int> indicesErrados = new List<int>();
        for (int i = 0; i < 4; i++)
        {
            if (i != pergunta.indiceCorreto)
                indicesErrados.Add(i);
        }

        // Sorteia 2 alternativas erradas para eliminar
        alternativasEliminadas.Clear();
        while (alternativasEliminadas.Count < 2 && indicesErrados.Count > 0)
        {
            int sorteado = UnityEngine.Random.Range(0, indicesErrados.Count);
            alternativasEliminadas.Add(indicesErrados[sorteado]);
            indicesErrados.RemoveAt(sorteado);
        }

        AtualizarBotoesAjuda();
        AbrirPerguntaAtual();
    }

    private void AbrirPerguntaAtual()
    {
        if (turnoOcupado || batalhaAtual.perguntas.Count == 0) return;

        AudioManager.Instance?.TocarClique();

        if (!perguntaEmAndamento)
        {
            tempoRestante = tempoLimiteEfetivo;
            perguntaEmAndamento = true;
        }

        PerguntaData pergunta = batalhaAtual.perguntas[indicePerguntaAtual];
        battleLogText.text = pergunta.enunciado;

        for (int i = 0; i < 4; i++)
        {
            bool eliminada = alternativasEliminadas.Contains(i);
            quizButtons[i].interactable = !eliminada;

            if (eliminada)
            {
                quizButtonTexts[i].text = $"{letras[i]}) [Eliminada pelo Gemini]";
            }
            else
            {
                string textoAlt = (pergunta.alternativas != null && i < pergunta.alternativas.Length)
                    ? pergunta.alternativas[i]
                    : "-";
                quizButtonTexts[i].text = $"{letras[i]}) {textoAlt}";
            }
        }

        actionMenuPanel.SetActive(false);
        quizPanel.SetActive(true);

        if (timerText != null)
        {
            timerText.gameObject.SetActive(true);
            AtualizarVisualTimer();
        }
    }

    private void AtualizarVisualTimer()
    {
        if (timerText == null) return;

        int segundos = Mathf.Max(0, Mathf.CeilToInt(tempoRestante));
        timerText.text = $"Tempo: {segundos}s  [ESC: Ajuda]";
        timerText.color = segundos <= 5 ? Color.red : Color.yellow;
    }

    private void ResponderAlternativa(int indiceEscolhido)
    {
        if (turnoOcupado || alternativasEliminadas.Contains(indiceEscolhido)) return;

        PerguntaData pergunta = batalhaAtual.perguntas[indicePerguntaAtual];
        bool acertou = indiceEscolhido == pergunta.indiceCorreto;
        StartCoroutine(RotinaFinalizarTurnoPergunta(acertou, false));
    }

    private IEnumerator RotinaTempoEsgotado()
    {
        yield return RotinaFinalizarTurnoPergunta(false, true);
    }

    private IEnumerator RotinaFinalizarTurnoPergunta(bool acertou, bool porTempoEsgotado)
    {
        turnoOcupado = true;
        perguntaEmAndamento = false;
        quizPanel.SetActive(false);
        if (timerText != null) timerText.gameObject.SetActive(false);

        if (acertou)
        {
            hpOponente = Mathf.Max(0, hpOponente - danoAcertoEfetivo);
            battleLogText.text = $"Resposta certa! {livroEquipado.nomeLivro} causou {danoAcertoEfetivo} de dano!";
            AudioManager.Instance?.TocarAcerto();
            StartCoroutine(PiscarSprite(opponentSpriteImage));
            yield return AnimarBarraHP(opponentHPSlider, opponentHPText, hpOponente, batalhaAtual.hpMaximo);
        }
        else
        {
            hpLivroAtual = Mathf.Max(0, hpLivroAtual - danoErroEfetivo);
            battleLogText.text = porTempoEsgotado
                ? $"Tempo esgotado! {batalhaAtual.nomeOponente} causou {danoErroEfetivo} de dano!"
                : $"Resposta errada! {batalhaAtual.nomeOponente} causou {danoErroEfetivo} de dano!";

            AudioManager.Instance?.TocarErro();
            StartCoroutine(PiscarSprite(playerBookSpriteImage));
            yield return AnimarBarraHP(playerHPSlider, playerHPText, hpLivroAtual, hpLivroMaximoEfetivo);
        }

        indicePerguntaAtual = (indicePerguntaAtual + 1) % batalhaAtual.perguntas.Count;
        ResetarAjudasDaPergunta();
        yield return new WaitForSeconds(1.4f);

        if (hpOponente <= 0)
        {
            AudioManager.Instance?.PararMusica();
            AudioManager.Instance?.TocarVitoria();
            battleLogText.text = $"Você venceu o desafio de {batalhaAtual.nomeOponente}!";
            yield return new WaitForSeconds(1.8f);
            yield return RotinaSaidaBatalha();
            onVitoriaCallback?.Invoke();
            yield break;
        }

        if (hpLivroAtual <= 0)
        {
            AudioManager.Instance?.PararMusica();
            AudioManager.Instance?.TocarDerrota();
            battleLogText.text = $"{livroEquipado.nomeLivro} ficou sem energia! Revise a matéria e tente de novo.";
            yield return new WaitForSeconds(2f);
            yield return RotinaSaidaBatalha();
            yield break;
        }

        MostrarMenuAcoes();
    }

    private void TentarFugir()
    {
        if (turnoOcupado) return;
        AudioManager.Instance?.TocarClique();
        StartCoroutine(RotinaFugir());
    }

    private IEnumerator RotinaFugir()
    {
        turnoOcupado = true;
        perguntaEmAndamento = false;
        actionMenuPanel.SetActive(false);
        if (timerText != null) timerText.gameObject.SetActive(false);
        battleLogText.text = "Você saiu da sala para revisar as anotações...";
        yield return new WaitForSeconds(1.2f);
        yield return RotinaSaidaBatalha();
    }

    private IEnumerator RotinaSaidaBatalha()
    {
        yield return FadeTransicao(0f, 1f, 0.25f);
        battlePanel.SetActive(false);
        AudioManager.Instance?.TocarMusicaCampus();
        yield return FadeTransicao(1f, 0f, 0.25f);

        EmBatalha = false;
        turnoOcupado = false;
    }

    private IEnumerator AnimarBarraHP(Slider slider, TMP_Text textoHP, int hpAlvo, int hpMax)
    {
        float inicial = slider.value;
        float tempo = 0f;
        float duracao = 0.4f;

        while (tempo < duracao)
        {
            tempo += Time.deltaTime;
            float valor = Mathf.Lerp(inicial, hpAlvo, tempo / duracao);
            slider.value = valor;
            textoHP.text = $"{Mathf.RoundToInt(valor)} / {hpMax}";
            yield return null;
        }

        slider.value = hpAlvo;
        textoHP.text = $"{hpAlvo} / {hpMax}";
    }

    private IEnumerator PiscarSprite(Image imagem)
    {
        Color original = imagem.color;
        for (int i = 0; i < 3; i++)
        {
            imagem.color = new Color(original.r, original.g, original.b, 0.2f);
            yield return new WaitForSeconds(0.08f);
            imagem.color = original;
            yield return new WaitForSeconds(0.08f);
        }
    }

    private IEnumerator FadeTransicao(float alphaInicial, float alphaFinal, float duracao)
    {
        float tempo = 0f;
        while (tempo < duracao)
        {
            tempo += Time.deltaTime;
            DefinirAlphaTransicao(Mathf.Lerp(alphaInicial, alphaFinal, tempo / duracao));
            yield return null;
        }
        DefinirAlphaTransicao(alphaFinal);
    }

    private void DefinirAlphaTransicao(float alpha)
    {
        if (transitionOverlay == null) return;
        Color c = transitionOverlay.color;
        c.a = alpha;
        transitionOverlay.color = c;
    }
}