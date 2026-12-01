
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

        
        PrepararAtividade();

       
        _cronometro = Stopwatch.StartNew();

        ExecutarAtividade();

        _cronometro.Stop();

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
        Console.Write("Por quantos segundos você gostaria que esta sessão durasse? ");

        if (!int.TryParse(Console.ReadLine(), out _duracao) || _duracao <= 0)
        {
            Console.WriteLine("\nInforme um tempo válido em segundos.");
            return false;
        }

        return true;
    }

    
    protected void Preparacao()
    {
        Console.WriteLine("\nPrepare-se para iniciar...");
        ExibirContagemRegressiva(5, "Começando em");
        Console.WriteLine();
    }

    
    protected virtual void PrepararAtividade()
    {
    }

   
    protected void ExibirContagemRegressiva(int segundos, string mensagem)
    {
        Stopwatch cronometro = Stopwatch.StartNew();
        int contagemAnterior = -1;

        while (cronometro.Elapsed.TotalSeconds < segundos)
        {
            int segundosRestantes =
                segundos - (int)cronometro.Elapsed.TotalSeconds;

            if (segundosRestantes != contagemAnterior)
            {
                Console.Write($"\r{mensagem}: {segundosRestantes} ");
                contagemAnterior = segundosRestantes;
            }

            Thread.Sleep(100);
        }

        Console.WriteLine();
    }

    
    protected void ExibirSpinner(int segundos, string mensagem)
    {
        char[] spinner = { '|', '/', '-', '\\' };

        Stopwatch cronometroSpinner = Stopwatch.StartNew();
        int indice = 0;

        while (cronometroSpinner.Elapsed.TotalSeconds < segundos &&
               _cronometro.Elapsed.TotalSeconds < _duracao)
        {
            Console.Write($"\r{spinner[indice]} {mensagem} ");

            indice = (indice + 1) % spinner.Length;

            Thread.Sleep(200);
        }

        Console.Write("\r                                      \r");
    }

   
    protected abstract void ExecutarAtividade();

    
    protected virtual string ObterResultadoAdicional()
    {
        return "";
    }

    
    protected void Finalizacao()
    {
        double tempoReal = _cronometro.Elapsed.TotalSeconds;

        Console.WriteLine("\nAtividade concluída!");
        Console.WriteLine("Muito bem! Você completou esta atividade.");

    

        string resultadoAdicional = ObterResultadoAdicional();

        if (!string.IsNullOrWhiteSpace(resultadoAdicional))
        {
            Console.WriteLine(resultadoAdicional);
        }
    }
}
