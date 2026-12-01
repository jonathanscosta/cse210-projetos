
using System;

class Program
{
    static void Main(string[] args)
    {
       

        bool continuar = true;

        while (continuar)
        {
            Console.Clear();

            Console.WriteLine("PROGRAMA DE INTROSPECÇÃO");
            Console.WriteLine();
            Console.WriteLine("1. Atividade de Respiração");
            Console.WriteLine("2. Atividade de Reflexão");
            Console.WriteLine("3. Atividade de Listagem");
            Console.WriteLine("4. Sair");
            Console.WriteLine();

            Console.Write("Escolha uma opção: ");

            if (!int.TryParse(Console.ReadLine(), out int opcao))
            {
                Console.WriteLine("\nDigite um número válido.");
                Console.WriteLine("Pressione ENTER para continuar.");
                Console.ReadLine();
                continue;
            }

            Atividade atividade = null;

            switch (opcao)
            {
                case 1:
                    atividade = new AtividadeRespiracao();
                    break;

                case 2:
                    atividade = new AtividadeReflexao();
                    break;

                case 3:
                    atividade = new AtividadeListagem();
                    break;

                case 4:
                    continuar = false;
                    Console.WriteLine("\nObrigado por utilizar o programa!");
                    break;

                default:
                    Console.WriteLine("\nOpção inválida. Tente novamente.");
                    Console.WriteLine("Pressione ENTER para continuar.");
                    Console.ReadLine();
                    break;
            }

            if (atividade != null)
            {
                Console.Clear();
                atividade.Executar();

                Console.WriteLine("\nPressione ENTER para voltar ao menu.");
                Console.ReadLine();
            }
        }
    }
}
