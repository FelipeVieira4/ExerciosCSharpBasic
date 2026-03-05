namespace Atividades{

    public class Ativid3
    {
    
        public static void Calculadora()
        {
            string opc = "";

            while (opc.ToUpper() != "S")
            {
                Console.WriteLine("\n--- Calculadora Simples ---");
                Console.WriteLine("Digite a operação: (+, -, *, /) ou (S) para sair:");
                opc = Console.ReadLine();

                if (opc.ToUpper() == "S") break;

                // Solicita os números ao usuário
                Console.Write("Digite o primeiro número: ");
                double num1 = Convert.ToDouble(Console.ReadLine());

                Console.Write("Digite o segundo número: ");
                double num2 = Convert.ToDouble(Console.ReadLine());

                double resultado = 0;
                bool operacaoValida = true;

                switch (opc)
                {
                    case "+":
                        resultado = num1 + num2;
                        break;
                    case "-":
                        resultado = num1 - num2;
                        break;
                    case "*":
                        resultado = num1 * num2;
                        break;
                    case "/":
                        if (num2 != 0) {
                            resultado = num1 / num2;
                        } else {
                            Console.WriteLine("Erro: Divisão por zero não permitida!");
                            operacaoValida = false;
                        }
                        break;
                    default:
                        Console.WriteLine("Opção inválida!");
                        operacaoValida = false;
                        break;
                }

                if (operacaoValida)
                {
                    Console.WriteLine($"Resultado: {num1} {opc} {num2} = {resultado}");
                }
            }
            
            Console.WriteLine("Saindo...");
        }

    }
}