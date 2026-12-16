using UnityEngine;

public class NPCController : MonoBehaviour
{
    [Header("Identificação")]
    public string nomeNPC = "Aluno";

    [Header("Configuração de Boss Final (Professora Gilda)")]
    [Tooltip("Marque apenas na Professora Gilda. Ela exigirá derrotar os 2 alunos antes de liberar a batalha.")]
    public bool ehBossFinal = false;

    [TextArea(2, 4)]
    public string[] falasBloqueado =
    {
        "Antes de me enfrentar na avaliação final, prove que está preparado derrotando os meus dois melhores alunos!"
    };

    [Header("Diálogo Principal")]
    [TextArea(2, 4)]
    public string[] falasIniciais;

    [Header("Opções de Resposta (Opcional)")]
    public bool temOpcoes;
    public string textoOpcao1 = "Sim, vamos batalhar!";
    public string textoOpcao2 = "Agora não";

    [TextArea(2, 3)]
    public string[] falasAposOpcao1;
    [TextArea(2, 3)]
    public string[] falasAposOpcao2;

    [Header("Batalha (Opcional — dispara ao escolher Opção 1)")]
    public BatalhaData batalha;

    [TextArea(2, 3)]
    public string[] falasAposVitoria = { "Parabéns! Você mandou muito bem." };

    private bool foiDerrotado;

    public void Interagir()
    {
        if (DialogueManager.Instance == null) return;

        // 1. Se já foi derrotado, exibe apenas a fala pós-vitória
        if (foiDerrotado && falasAposVitoria != null && falasAposVitoria.Length > 0)
        {
            DialogueManager.Instance.IniciarDialogoSimples(nomeNPC, falasAposVitoria);
            return;
        }

        // 2. Se for o Boss Final e os 2 alunos ainda não foram derrotados, bloqueia a batalha
        if (ehBossFinal && GameProgressManager.Instance != null && !GameProgressManager.Instance.PodeEnfrentarBoss())
        {
            DialogueManager.Instance.IniciarDialogoSimples(nomeNPC, falasBloqueado);
            return;
        }

        // 3. Fluxo normal de diálogo / desafio
        if (!temOpcoes)
        {
            DialogueManager.Instance.IniciarDialogoSimples(nomeNPC, falasIniciais);
        }
        else
        {
            DialogueManager.Instance.IniciarDialogoComOpcoes(
                nomeNPC,
                falasIniciais,
                textoOpcao1,
                textoOpcao2,
                onEscolherOpcao1: () =>
                {
                    if (batalha != null && BattleManager.Instance != null)
                    {
                        BattleManager.Instance.IniciarBatalha(batalha, AoVencerBatalha);
                    }
                    else if (falasAposOpcao1 != null && falasAposOpcao1.Length > 0)
                    {
                        DialogueManager.Instance.IniciarDialogoSimples(nomeNPC, falasAposOpcao1);
                    }
                },
                onEscolherOpcao2: () =>
                {
                    if (falasAposOpcao2 != null && falasAposOpcao2.Length > 0)
                    {
                        DialogueManager.Instance.IniciarDialogoSimples(nomeNPC, falasAposOpcao2);
                    }
                }
            );
        }
    }

    private void AoVencerBatalha()
    {
        if (!foiDerrotado)
        {
            foiDerrotado = true;

            if (ehBossFinal)
            {
                GameProgressManager.Instance?.RegistrarVitoriaBoss();
            }
            else
            {
                GameProgressManager.Instance?.RegistrarAlunoDerrotado();
            }
        }

        if (DialogueManager.Instance != null && falasAposVitoria != null && falasAposVitoria.Length > 0)
        {
            DialogueManager.Instance.IniciarDialogoSimples(nomeNPC, falasAposVitoria);
        }
        else
        {
            GameProgressManager.Instance?.VerificarExibirVitoriaFinal();
        }
    }
}