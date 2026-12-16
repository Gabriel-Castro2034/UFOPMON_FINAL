using UnityEngine;

public static class DadosDoJogo
{
    public static string livroEscolhido = "";
    public static bool recebeuReforcos = false;

    private const string CHAVE_LIVRO = "LivroEscolhido";

    public static void SalvarLivroEscolhido(string nomeLivro)
    {
        livroEscolhido = nomeLivro;
        PlayerPrefs.SetString(CHAVE_LIVRO, nomeLivro);
        PlayerPrefs.Save();
    }

    public static string ObterLivroEscolhido()
    {
        if (!string.IsNullOrEmpty(livroEscolhido))
            return livroEscolhido;

        return PlayerPrefs.GetString(CHAVE_LIVRO, "");
    }
}