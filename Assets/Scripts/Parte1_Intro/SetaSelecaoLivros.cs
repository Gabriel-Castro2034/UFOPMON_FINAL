using UnityEngine;
using TMPro;

public class SetaSelecaoLivros : MonoBehaviour
{
    [Header("Livro onde a seta começa")]
    public RectTransform botaoInicial;

    [Header("Texto da Caixa de Descrição")]
    public TMP_Text textoDescricao;
    [TextArea(2, 3)]
    public string descricaoInicial = "Gonzalez & Woods — Processamento de Imagens Digitais";

    [Header("Posição e Animação")]
    public float alturaAcimaDoLivro = 60f;
    public float velocidadeDeslize = 15f;
    public float amplitudeFlutuar = 12f;
    public float velocidadeFlutuar = 6f;

    private RectTransform rectTransform;
    private Vector3 posicaoBaseAtual;
    private Vector3 posicaoBaseAlvo;
    private bool jaInicializou = false;

    void OnEnable()
    {
        if (rectTransform == null)
            rectTransform = GetComponent<RectTransform>();

        if (botaoInicial != null)
        {
            MoverParaBotao(botaoInicial);
            posicaoBaseAtual = posicaoBaseAlvo;
            rectTransform.localPosition = posicaoBaseAtual;
        }

        if (textoDescricao != null)
            textoDescricao.text = descricaoInicial;
    }

    void Update()
    {
        if (!jaInicializou) return;

        posicaoBaseAtual = Vector3.Lerp(posicaoBaseAtual, posicaoBaseAlvo, Time.deltaTime * velocidadeDeslize);
        float deslocamentoVertical = Mathf.Sin(Time.time * velocidadeFlutuar) * amplitudeFlutuar;

        rectTransform.localPosition = new Vector3(
            posicaoBaseAtual.x,
            posicaoBaseAtual.y + deslocamentoVertical,
            posicaoBaseAtual.z
        );
    }

    public void MoverParaBotao(RectTransform botaoAlvo)
    {
        if (botaoAlvo == null) return;

        if (rectTransform == null)
            rectTransform = GetComponent<RectTransform>();

        RectTransform pai = rectTransform.parent as RectTransform;
        if (pai == null) return;

        Vector3 topoNoMundo = botaoAlvo.TransformPoint(new Vector3(botaoAlvo.rect.center.x, botaoAlvo.rect.yMax, 0f));
        Vector3 topoNoPainel = pai.InverseTransformPoint(topoNoMundo);

        posicaoBaseAlvo = new Vector3(topoNoPainel.x, topoNoPainel.y + alturaAcimaDoLivro, 0f);

        if (!jaInicializou)
        {
            posicaoBaseAtual = posicaoBaseAlvo;
            jaInicializou = true;
        }
    }

    public void MostrarDescricao(string texto)
    {
        if (textoDescricao != null)
            textoDescricao.text = texto;
    }
}