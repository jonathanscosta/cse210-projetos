
using System;
using System.Diagnostics;
using System.Threading;

public abstract class Atividade
{
   
    protected string _nome;
    protected string _descricao;
    protected int _duracao;

    protected Stopwatch _cronometro;

    
    public Atividade(string nome, string descricao)
    {
        _nome = nome;
        _descricao = descricao;
    }

    
    public void Executar()
    {
        ExibirInicio();

        if (!PerguntarDuracao())
        {
            return;
        }

        Preparacao();

        _cronometro = Stopwatch.StartNew();

        
        ExecutarAtividade();

        Finalizacao();
    }

    
    protected void ExibirInicio()
    {
        Console.WriteLine($"Bem-vindo(a) à Atividade de {_nome}");
        Console.WriteLine();
        Console.WriteLine(_descricao);
        Console.WriteLine();
    }

    
    protected bool PerguntarDuracao()
    {
        Console.Write("Por quantos segundos você gostaria que essa sessão durasse? ");

        if (!int.TryParse(Console.ReadLine(), out _duracao) || _duracao <= 0)
        {
            Console.WriteLine("Informe um tempo válido em segundos.");
            return false;
        }

        return true;
    }

   
    protected void Preparacao()
    {
        Console.WriteLine("\nPrepare-se para iniciar...");

        Stopwatch cronometroPreparacao = Stopwatch.StartNew();

        int contagemAnterior = -1;

        while (cronometroPreparacao.Elapsed.TotalSeconds < 5)
        {
            int segundosRestantes =
                5 - (int)cronometroPreparacao.Elapsed.TotalSeconds;

            if (segundosRestantes != contagemAnterior)
            {
                Console.Write($"\rPREPARE-SE... {segundosRestantes} ");

                contagemAnterior = segundosRestantes;
            }

            Thread.Sleep(100);
        }

        Console.WriteLine("\n");
    }

    
    protected abstract void ExecutarAtividade();

    
    protected void Finalizacao()
    {
        Console.WriteLine("\nAtividade concluída!");
        Console.WriteLine("Muito bem! Você completou esta atividade.");

        Stopwatch cronometroFinalizacao = Stopwatch.StartNew();

        int contagemAnterior = -1;

        while (cronometroFinalizacao.Elapsed.TotalSeconds < 5)
        {
            int segundosRestantes =
                5 - (int)cronometroFinalizacao.Elapsed.TotalSeconds;

            if (segundosRestantes != contagemAnterior)
            {
                Console.Write($"\rVocê concluiu outros {_duracao} segundos da atividade {_nome}... ");

                contagemAnterior = segundosRestantes;
            }

            Thread.Sleep(100);
        }

        Console.WriteLine("\n");
    }
}
