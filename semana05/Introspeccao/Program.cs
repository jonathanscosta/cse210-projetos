
using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Programa de Introspecção");

        string mensagem =
            "\nDigite 1 para Atividade de Respiração\n" +
            "Digite 2 para Atividade de Reflexão\n" +
            "Digite 3 para Atividade de Listagem\n" +
            "Digite 4 para sair";

        while (true)
        {
            Console.WriteLine(mensagem);

            Console.Write("\nEscolha uma das atividades: ");

            if (!int.TryParse(Console.ReadLine(), out int numero))
            {
                Console.WriteLine("Digite uma opção válida.");
                continue;
            }

            if (numero == 4)
            {
                Console.WriteLine("Programa encerrado.");
                break;
            }

            
            Atividade atividade = null;

            switch (numero)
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

                default:
                    Console.WriteLine("Opção incorreta. Tente novamente.");
                    continue;
            }

            
            atividade.Executar();

            Console.WriteLine("\nVoltando ao menu...");
        }
    }
}
