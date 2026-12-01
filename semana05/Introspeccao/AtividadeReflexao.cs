
using System;
using System.Diagnostics;
using System.Threading;

public class AtividadeReflexao : Atividade
{
    private string[] _situacoes =
    {
        "Pense em uma ocasião em que você defendeu outra pessoa.",
        "Pense em uma ocasião em que você fez algo realmente difícil.",
        "Pense em uma ocasião em que você ajudou alguém necessitado.",
        "Pense em uma ocasião em que você fez algo verdadeiramente altruísta."
    };

    private string[] _perguntas =
    {
        "Por que essa experiência foi significativa para você?",
        "Você já fez algo assim antes?",
        "Como você começou?",
        "Como você se sentiu quando terminou?",
        "O que tornou esse momento diferente de outras vezes em que você não teve tanto sucesso?",
        "Qual é a sua coisa favorita sobre essa experiência?",
        "O que você pode aprender com essa experiência que se aplica a outras situações?",
        "O que você aprendeu sobre si mesmo por meio dessa experiência?",
        "Como você pode manter essa experiência em mente no futuro?"
    };

    private Random _aleatorio = new Random();

    public AtividadeReflexao()
        : base(
            "Reflexão",
            "Esta atividade ajudará você a refletir sobre momentos da sua vida em que demonstrou força e resiliência.\nIsso ajudará você a reconhecer o poder que possui e como pode usá-lo em outros aspectos da sua vida.")
    {
    }

    protected override void ExecutarAtividade()
    {

        int indiceSituacao = _aleatorio.Next(_situacoes.Length);

        Console.WriteLine("\n" + _situacoes[indiceSituacao]);

        Console.WriteLine("\nReflita sobre essa experiência:");

        int perguntaAnterior = -1;


        while (_cronometro.Elapsed.TotalSeconds < _duracao)
        {

            int indicePergunta;

            do
            {
                indicePergunta = _aleatorio.Next(_perguntas.Length);

            } while (indicePergunta == perguntaAnterior
                     && _perguntas.Length > 1);

            perguntaAnterior = indicePergunta;
            
            Console.WriteLine("\n" + _perguntas[indicePergunta]);
            



            ExibirSpinner(5);
        }
    }


    private void ExibirSpinner(int segundos)
    {
        char[] spinner = { '|', '/', '-', '\\' };

        Stopwatch cronometroSpinner = Stopwatch.StartNew();

        int indice = 0;

        while (cronometroSpinner.Elapsed.TotalSeconds < segundos
               && _cronometro.Elapsed.TotalSeconds < _duracao)
        {
            Console.Write($"\r{spinner[indice]} Reflita... ");

            indice = (indice + 1) % spinner.Length;

            Thread.Sleep(200);
        }

        Console.Write("\r                    \r");
    }
}
