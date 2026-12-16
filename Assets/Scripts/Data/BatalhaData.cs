using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class PerguntaData
{
    [TextArea(2, 4)]
    public string enunciado;
    public string[] alternativas = new string[4];
    [Range(0, 3)]
    [Tooltip("0 = A, 1 = B, 2 = C, 3 = D")]
    public int indiceCorreto;

    [Header("Ajuda do Computador")]
    [TextArea(2, 3)]
    public string dicaComputador = "Analise os conceitos fundamentais da aula antes de marcar.";
}

[CreateAssetMenu(fileName = "NovaBatalha", menuName = "RPG Faculdade/Batalha de Quiz")]
public class BatalhaData : ScriptableObject
{
    [Header("Oponente")]
    public string nomeOponente = "Prof. Silva";
    public Sprite spriteBatalha;
    public int hpMaximo = 100;

    [Header("Balanceamento Base")]
    public int danoAoAcertar = 35;
    public int danoAoErrar = 25;

    [Header("Perguntas do Quiz")]
    public List<PerguntaData> perguntas = new List<PerguntaData>();
}