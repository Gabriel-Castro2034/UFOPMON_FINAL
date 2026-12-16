using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameProgressManager : MonoBehaviour
{
    public static GameProgressManager Instance { get; private set; }

    [Header("Configuração da Progressão")]
    [SerializeField] private int totalAlunosNecessarios = 2;
    [SerializeField] private string nomeCenaMenuPrincipal = "MainMenu";

    [Header("HUD do Campus")]
    [SerializeField] private GameObject progressHUDPanel;
    [SerializeField] private TMP_Text progressHUDText;

    [Header("Tela de Vitória Final")]
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private TMP_Text victoryTitleText;
    [SerializeField] private TMP_Text victorySummaryText;
    [SerializeField] private Button btnVoltarMenu;

    public bool JogoFinalizado { get; private set; }

    private int alunosDerrotados;
    private bool bossDerrotado;
    private bool vitoriaFinalPendente;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (btnVoltarMenu != null)
        {
            btnVoltarMenu.onClick.AddListener(VoltarAoMenuPrincipal);
        }

        if (victoryPanel != null) victoryPanel.SetActive(false);
        if (progressHUDPanel != null) progressHUDPanel.SetActive(true);
        AtualizarHUD();
    }

    public bool PodeEnfrentarBoss()
    {
        return alunosDerrotados >= totalAlunosNecessarios;
    }

    public void RegistrarAlunoDerrotado()
    {
        if (JogoFinalizado) return;

        alunosDerrotados = Mathf.Min(totalAlunosNecessarios, alunosDerrotados + 1);
        AtualizarHUD();
    }

    public void RegistrarVitoriaBoss()
    {
        if (JogoFinalizado) return;

        bossDerrotado = true;
        vitoriaFinalPendente = true;
        AtualizarHUD();
    }

    public void VerificarExibirVitoriaFinal()
    {
        if (!vitoriaFinalPendente || JogoFinalizado) return;

        vitoriaFinalPendente = false;
        JogoFinalizado = true;

        if (progressHUDPanel != null) progressHUDPanel.SetActive(false);

        AudioManager.Instance?.PararMusica();
        AudioManager.Instance?.TocarVitoria();

        if (victoryTitleText != null)
            victoryTitleText.text = "Semestre Concluído!";

        if (victorySummaryText != null)
            victorySummaryText.text = "Você derrotou os melhores alunos, venceu a Professora Gilda e concluiu o semestre!";

        if (victoryPanel != null)
            victoryPanel.SetActive(true);
    }

    private void AtualizarHUD()
    {
        if (progressHUDText == null) return;

        if (bossDerrotado)
        {
            progressHUDText.text = "Avaliação final concluída!";
        }
        else if (PodeEnfrentarBoss())
        {
            progressHUDText.text = $"Alunos: {alunosDerrotados}/{totalAlunosNecessarios} — Desafie a Prof. Gilda!";
        }
        else
        {
            progressHUDText.text = $"Melhores alunos derrotados: {alunosDerrotados}/{totalAlunosNecessarios}";
        }
    }

    private void VoltarAoMenuPrincipal()
    {
        AudioManager.Instance?.TocarClique();

        if (!string.IsNullOrEmpty(nomeCenaMenuPrincipal) && Application.CanStreamedLevelBeLoaded(nomeCenaMenuPrincipal))
        {
            SceneManager.LoadScene(nomeCenaMenuPrincipal);
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}