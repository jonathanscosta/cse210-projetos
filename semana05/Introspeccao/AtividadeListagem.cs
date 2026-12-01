
using System;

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
            "Esta atividade ajudará você a refletir sobre as coisas boas da sua vida,\n" +
            "fazendo com que você liste o máximo de coisas que puder em uma determinada área.")
    {
    }

   
    protected override void PrepararAtividade()
    {
        
        int indicePergunta = _aleatorio.Next(_perguntas.Length);

        Console.WriteLine("\n" + _perguntas[indicePergunta]);

        Console.WriteLine("\nPrepare-se para começar a listar!");

      
        ExibirContagemRegressiva(5, "Começando em");

        Console.WriteLine("\nComece a listar seus itens!");
        Console.WriteLine("Pressione ENTER após cada item.\n");
    }

    // Executa a atividade de listagem.
    protected override void ExecutarAtividade()
    {
        string itemAtual = "";

        while (_cronometro.Elapsed.TotalSeconds < _duracao)
        {
            
            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo tecla = Console.ReadKey(true);

                // ENTER confirma o item digitado.
                if (tecla.Key == ConsoleKey.Enter)
                {
                    RegistrarItem(ref itemAtual);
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
                
                System.Threading.Thread.Sleep(50);
            }
        }

        
        if (!string.IsNullOrWhiteSpace(itemAtual))
        {
            RegistrarItem(ref itemAtual);
        }

        Console.WriteLine("\n\nTempo encerrado!");
        Console.WriteLine($"Você conseguiu listar {_quantidadeItens} itens.");
    }

    // Registra um item e atualiza a quantidade.
    private void RegistrarItem(ref string itemAtual)
    {
        if (!string.IsNullOrWhiteSpace(itemAtual))
        {
            _quantidadeItens++;

            Console.WriteLine(
                $"\nItem {_quantidadeItens}: {itemAtual}");

            itemAtual = "";
        }
    }

   
    protected override string ObterResultadoAdicional()
    {
        return $"Quantidade de itens listados: {_quantidadeItens}";
    }
}
