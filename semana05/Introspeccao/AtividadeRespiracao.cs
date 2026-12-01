
using System;
using System.Diagnostics;
using System.Threading;

public class AtividadeRespiracao : Atividade
{
    
    public AtividadeRespiracao()
        : base(
            "Respiração",
            "Esta atividade vai ajudar você a relaxar e se concentrar na respiração.\n" +
            "Respire lentamente, esvazie sua mente e foque na respiração.")
    {
    }

    
    protected override void ExecutarAtividade()
    {
        string[] fases = { "INSPIRE", "EXPIRE" };

        int faseAtual = 0;

        Stopwatch cronometroFase = Stopwatch.StartNew();

        int contagemAnterior = -1;

        while (_cronometro.Elapsed.TotalSeconds < _duracao)
        {
            int segundosRestantes =
                3 - (int)cronometroFase.Elapsed.TotalSeconds;

            
            if (segundosRestantes <= 0)
            {
                faseAtual = 1 - faseAtual;

                cronometroFase.Restart();

                contagemAnterior = -1;

                continue;
            }

           
            if (segundosRestantes != contagemAnterior)
            {
                Console.Write(
                    $"\r{fases[faseAtual]}... {segundosRestantes}");

                contagemAnterior = segundosRestantes;
            }

            Thread.Sleep(100);
        }

        Console.WriteLine();
    }
}
