using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class TransicaoOnibusManager : MonoBehaviour
{
    [Header("Componentes")]
    public VideoPlayer videoPlayer;

    [Header("Configuracoes")]
    public string nomeProximaCena = "04_BatalhaGilda";
    public bool permitirPular = true;
    public float tempoMinimoParaPular = 1.0f;

    private bool jaTrocouDeCena = false;
    private float tempoNaCena = 0f;

    void Start()
    {
        // Se voce esquecer de arrastar o VideoPlayer no Inspector, ele acha sozinho no mesmo objeto
        if (videoPlayer == null)
            videoPlayer = GetComponent<VideoPlayer>();

        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached += AoTerminarVideo;
        }
        else
        {
            Debug.LogWarning("Nenhum VideoPlayer encontrado no ControladorOnibus!");
        }
    }

    void Update()
    {
        if (jaTrocouDeCena || !permitirPular) return;

        tempoNaCena += Time.deltaTime;
        if (tempoNaCena < tempoMinimoParaPular) return;

        bool apertouPular = false;

        #if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null &&
            (Keyboard.current.spaceKey.wasPressedThisFrame ||
             Keyboard.current.enterKey.wasPressedThisFrame ||
             Keyboard.current.escapeKey.wasPressedThisFrame))
        {
            apertouPular = true;
        }
        #else
        if (Input.GetKeyDown(KeyCode.Space) ||
            Input.GetKeyDown(KeyCode.Return) ||
            Input.GetKeyDown(KeyCode.Escape))
        {
            apertouPular = true;
        }
        #endif

        if (apertouPular)
        {
            IrParaProximaCena();
        }
    }

    void AoTerminarVideo(VideoPlayer vp)
    {
        IrParaProximaCena();
    }

    void IrParaProximaCena()
    {
        if (jaTrocouDeCena) return;
        jaTrocouDeCena = true;

        SceneManager.LoadScene(nomeProximaCena);
    }

    void OnDestroy()
    {
        if (videoPlayer != null)
            videoPlayer.loopPointReached -= AoTerminarVideo;
    }
}
