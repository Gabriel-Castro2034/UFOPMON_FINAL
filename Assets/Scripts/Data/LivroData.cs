using UnityEngine;

public enum EfeitoPassivoLivro
{
    TempoExtraCalculo,
    DanoCriticoCompGrafica,
    EscudoEDicaOpenGL
}

[CreateAssetMenu(fileName = "NovoLivro", menuName = "RPG Faculdade/Livro")]
public class LivroData : ScriptableObject
{
    public string nomeLivro = "Livro de Computação Gráfica";
    public Sprite spriteBatalha;
    public int hpMaximo = 100;

    [Header("Passiva Exclusiva do Livro")]
    public EfeitoPassivoLivro efeitoPassivo = EfeitoPassivoLivro.TempoExtraCalculo;
    [TextArea(2, 3)]
    public string descricaoPassiva = "+10s para responder cada pergunta.";
}