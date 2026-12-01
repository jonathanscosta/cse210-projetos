
using System;
using System.Diagnostics;
using System.Threading;

public class AtividadeListagem : Atividade
{
    private string[] _perguntas =
    {
        "Quem são as pessoas que você aprecia?",
        "Quais são seus pontos fortes pessoais?",
        "Quem são as pessoas que você ajudou esta semana?",
        "Quando você sentiu o Espírito Santo neste mês?",
        "Quem são alguns dos seus heróis pessoais?"
    };

    private Random _aleatorio = new Random();

    private int _quantidadeItens = 0;

    public AtividadeListagem()
        : base(
            "Listagem",
            "Esta atividade ajudará você a refletir sobre as coisas boas da sua vida,\nfazendo com que você liste o máximo de coisas que puder em uma determinada área.")
    {
    }

    protected override void ExecutarAtividade()
    {
        
        int indicePergunta = _aleatorio.Next(_perguntas.Length);

        Console.WriteLine("\n" + _perguntas[indicePergunta]);

        Console.WriteLine("\nPrepare-se para começar a listar!");

        
        Stopwatch cronometroPreparacao = Stopwatch.StartNew();

        int contagemAnterior = -1;

        while (cronometroPreparacao.Elapsed.TotalSeconds < 5)
        {
            int segundosRestantes =
                5 - (int)cronometroPreparacao.Elapsed.TotalSeconds;

            if (segundosRestantes != contagemAnterior)
            {
                Console.Write($"\rComeçando em {segundosRestantes}... ");

                contagemAnterior = segundosRestantes;
            }

            Thread.Sleep(100);
        }

        Console.WriteLine("\n\nComece a listar seus itens!");
        Console.WriteLine("Pressione ENTER após cada item.\n");

        
        string itemAtual = "";

        
        while (_cronometro.Elapsed.TotalSeconds < _duracao)
        {
            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo tecla = Console.ReadKey(true);

                if (tecla.Key == ConsoleKey.Enter)
                {
                    if (!string.IsNullOrWhiteSpace(itemAtual))
                    {
                        _quantidadeItens++;

                        Console.WriteLine(
                            $"Item {_quantidadeItens}: {itemAtual}");

                        itemAtual = "";
                    }
                }
                else if (tecla.Key == ConsoleKey.Backspace)
                {
                    if (itemAtual.Length > 0)
                    {
                        itemAtual = itemAtual.Substring(
                            0, itemAtual.Length - 1);

                        Console.Write("\b \b");
                    }
                }
                else if (!char.IsControl(tecla.KeyChar))
                {
                    itemAtual += tecla.KeyChar;

                    Console.Write(tecla.KeyChar);
                }
            }
            else
            {
                Thread.Sleep(50);
            }
        }

        Console.WriteLine("\n\nTempo encerrado!");

        Console.WriteLine(
            $"Você conseguiu listar {_quantidadeItens} itens.");
    }
}
