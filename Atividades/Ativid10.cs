using System;
using Atividades;

namespace Atividades
{
    class Ativid10
    {
        public static void exec()
        {
            int opcao;

            do
            {
                Console.Clear(); // Limpa a tela a cada repetição
                Console.WriteLine("=== MENU DE ATIVIDADES C# ===");
                Console.WriteLine("1 - Tabuada");
                Console.WriteLine("2 - Soma de 1 até N");
                Console.WriteLine("3 - Contagem Regressiva");
                Console.WriteLine("4 - Verificar Número Primo");
                Console.WriteLine("5 - Calcular Fatorial");
                Console.WriteLine("6 - Média de Notas");
                Console.WriteLine("0 - Sair");
                Console.Write("\nEscolha uma opção: ");

                // Tentativa de ler a opção de forma segura
                if (!int.TryParse(Console.ReadLine(), out opcao))
                {
                    Console.WriteLine("Por favor, digite um número válido.");
                    continue;
                }

                Console.WriteLine(); // Espaçamento

                switch (opcao)
                {
                    case 1:
                        Console.Write("Digite o número para a tabuada: ");
                        int n1 = int.Parse(Console.ReadLine());
                        AtividLista.GerarTabuada(n1);
                        break;
                    case 2:
                        Console.Write("Somar até qual número? ");
                        int n2 = int.Parse(Console.ReadLine());
                        AtividLista.SomarAteN(n2);
                        break;
                    case 3:
                        Console.Write("Iniciar contagem em: ");
                        int n3 = int.Parse(Console.ReadLine());
                        AtividLista.ContagemRegressiva(n3);
                        break;
                    case 4:
                        Console.Write("Verificar se o número é primo: ");
                        int n4 = int.Parse(Console.ReadLine());
                        AtividLista.VerificarPrimo(n4);
                        break;
                    case 5:
                        Console.Write("Calcular fatorial de: ");
                        int n5 = int.Parse(Console.ReadLine());
                        AtividLista.CalcularFatorial(n5);
                        break;
                    case 6:
                        AtividLista.CalcularMedia();
                        break;
                    case 0:
                        Console.WriteLine("Saindo...!");
                        break;
                    default:
                        Console.WriteLine("Opção inválida! Tente novamente.");
                        break;
                }

                if (opcao != 0) 
                {
                    Console.WriteLine("\nPressione qualquer tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcao != 0);
        }
    }
}