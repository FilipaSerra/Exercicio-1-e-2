
using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class Pergunta
{
    public string pergunta;
    public string[] opcoes;
    public string resposta;
    public string dificuldade;
}

[System.Serializable]
public class ListaPerguntas
{
    public List<Pergunta> perguntas;
}

public class GestorPerguntas : MonoBehaviour
{
    public List<Pergunta> perguntas = new List<Pergunta>();

    void Start()
    {
        CarregarPerguntas();
    }

    void CarregarPerguntas()
    {
        TextAsset ficheiro = Resources.Load<TextAsset>("questoes");

        if (ficheiro != null)
        {
            ListaPerguntas dados =
                JsonUtility.FromJson<ListaPerguntas>(ficheiro.text);

            perguntas = dados.perguntas;

            Debug.Log("Perguntas carregadas: " + perguntas.Count);
        }
        else
        {
            Debug.LogError("Ficheiro questoes.json não encontrado!");
        }
    }
}
