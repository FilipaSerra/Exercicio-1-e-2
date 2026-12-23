using System;

[Serializable]
public class EstruturaPergunta
{
    public string pergunta;

    public string[] opcoes = new string[4];

    public string respostaCorreta;

    public string dificuldade;
}
