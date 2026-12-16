using System.Collections;
using UnityEngine;
using TMPro;

public class TextoDigitadoAoAtivar : MonoBehaviour
{
    [TextArea(1, 2)]
    public string textoParaDigitar = "REFORÇOS ADQUIRIDOS!";
    public float atrasoInicial = 0.15f;
    public float velocidade = 0.04f;

    private TMP_Text campoTexto;
    private Coroutine rotina;

    void Awake()
    {
        campoTexto = GetComponent<TMP_Text>();
    }

    void OnEnable()
    {
        if (campoTexto == null) return;

        if (rotina != null)
            StopCoroutine(rotina);

        rotina = StartCoroutine(Digitar());
    }

    IEnumerator Digitar()
    {
        campoTexto.text = "";
        yield return new WaitForSeconds(atrasoInicial);

        foreach (char letra in textoParaDigitar)
        {
            campoTexto.text += letra;
            yield return new WaitForSeconds(velocidade);
        }
    }
}