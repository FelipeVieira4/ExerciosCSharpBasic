using Atividades;

namespace Program {
    public class Program {
        public static void Main(string[] args) {
            int atividSel,num=0;
            
            if (args.Length > 0) {
                atividSel = Convert.ToInt32(args[0]); 
            }
            else {
                Console.WriteLine("Digite o número da Atividade:");
                atividSel = Convert.ToInt32(Console.ReadLine());
            }

            switch (atividSel) {
                case 1:
                    Console.WriteLine("Digite um valor Inteiro:");
                    num = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine($"O valor ({num}) é: {(AtividLista.IsPar(num) ? "Par" : "Impar")}");
                    break;
                case 2:
                    Console.WriteLine("Digite primeiro valor:");
                    int num1 = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("Digite segundo valor:");
                    int num2 = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("Digite terceiro valor:");
                    int num3 = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("O maior valor é:"+AtividLista.NumMaior(num1,num2,num3));

                    break;
                case 3:
                    Ativid3.Calculadora();
                    break;
                case 4:
                    Console.WriteLine("Digite um valor Inteiro:");
                    num = Convert.ToInt32(Console.ReadLine());

                    AtividLista.GerarTabuada(num);
                    break;
                case 5:
                    Console.WriteLine("Digite um valor Inteiro:");
                    num = Convert.ToInt32(Console.ReadLine());

                    AtividLista.SomarAteN(num);
                    break;
                case 6:
                    Console.WriteLine("Digite um valor Inteiro:");
                    num = Convert.ToInt32(Console.ReadLine());

                    AtividLista.ContagemRegressiva(num);
                    break;
                case 7:
                    Console.WriteLine("Digite um valor Inteiro:");
                    num = Convert.ToInt32(Console.ReadLine());

                    AtividLista.VerificarPrimo(num);
                    break;
                case 8:
                    Console.WriteLine("Digite um valor Inteiro:");
                    num = Convert.ToInt32(Console.ReadLine());

                    AtividLista.CalcularFatorial(num);
                    break;
                case 9:
                    AtividLista.CalcularMedia();
                    break;
                case 10:
                    Ativid10.exec();
                    break;
                case 11:
                    AtividLista.EncontrarMaior();
                    break;
                case 12:
                    AtividLista.CalcularMediaLista();
                    break;
                case 13:
                    var listaPares = new List<int> { 1, 2, 3, 4, 5, 6 };
                    Console.WriteLine("Pares na lista: " + AtividLista.ContarPares(listaPares));
                    break;
                case 14:
                    AtividLista.InverterLista(new List<int> { 1, 2, 3, 4, 5 });
                    break;
                case 15:
                    Console.WriteLine("Média: " + AtividLista.CalcularMedia(new List<int> { 10, 20, 30 }));
                    break;
                case 16:
                    var semDup = AtividLista.RemoverDuplicadosManual(new List<int> { 1, 1, 2, 3, 3 });
                    Console.WriteLine("Sem duplicados: " + string.Join(", ", semDup));
                    break;
                case 17:
                    Console.WriteLine("Existe 10 na lista? " + AtividLista.ExisteNaLista(new List<int> { 5, 10, 15 }, 10));
                    break;
                case 18:
                    var listaOrd = new List<int> { 5, 1, 4, 2 };
                    AtividLista.OrdenarManual(listaOrd);
                    Console.WriteLine("Ordenada manualmente: " + string.Join(", ", listaOrd));
                    break;
                case 19:
                    Console.WriteLine("Digite uma palavra:");
                    string txt = Console.ReadLine();
                    Console.WriteLine("Total de vogais: " + AtividLista.ContarVogais(txt));
                    break;
                case 20:
                    Console.WriteLine("Digite uma palavra:");
                    string pal = Console.ReadLine();
                    Console.WriteLine(AtividLista.EhPalindromo(pal) ? "É palíndromo" : "Não é palíndromo");
                    break;
                case 21: case 22: case 23: case 24: case 25:
                    AtividLista.ExecutarLinqInteiros();
                    break;
                case 26: case 27: case 28: case 29: case 30:
                    AtividLista.ExecutarLinqStrings();
                    break;
                default:
                    Console.WriteLine("Atividade não encontrada.");
                    break;
            }
        }
    }
}