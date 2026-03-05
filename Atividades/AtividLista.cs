public class AtividLista
{
    public static bool IsPar(int i)
    {
        return (i%2==0)? true:false;
    }

    public static int NumMaior(int num,int num2, int num3)
    {
        if (num >= num2 && num >= num3) return num;
        else if (num2 >= num && num2 >= num3) return num2;
        else return num3;
    }

    public static void SomarAteN(int valorN)
    {
        int soma = 0;

        for (int i = 1; i <= valorN; i++)soma += i;

        Console.WriteLine($"\nA soma de todos os números de 1 até {valorN} é: {soma}");
    }

    public static void GerarTabuada(int valor)
    {
        Console.WriteLine($"\n--- Tabuada do {valor} ---");

        for (int i = 1; i <= 10; i++)
        {
            int resultado = valor * i;
            
            Console.WriteLine($"{valor} x {i} = {resultado}");
        }
    }

    public static void ContagemRegressiva(int cont)
    {
        Console.WriteLine($"\nIniciando contagem regressiva a partir de: {cont}");

        while (cont >= 0)
        {
            Console.WriteLine(cont);
            cont--; 
        }

        Console.WriteLine("Finalizado");
    }

    public static void VerificarPrimo(int numero)
    {
        if (numero <= 1)
        {
            Console.WriteLine($"{numero} não é um número primo.");
            return;
        }

        bool isPrimo = true;
        
        for (int i = 2; i <= numero / 2; i++)
        {
            if (numero % i == 0)
            {
                isPrimo = false;
                break;
            }
        }

        if (isPrimo) Console.WriteLine($"{numero} é um número primo!");
        else Console.WriteLine($"{numero} não é um número primo.");
    }

    public static void CalcularMedia()
    {
        double soma = 0;
        int totalNotas = 4;

        Console.WriteLine("--- Cálculo de Média Escolar ---");

        for (int i = 1; i <= totalNotas; i++)
        {
            Console.Write($"Digite a nota {i}: ");
            
            double nota = double.Parse(Console.ReadLine());
            soma += nota;
        }

        double media = soma / totalNotas;

        Console.WriteLine($"\nMédia Final: {media:F2}");

        if (media >= 7.0)
        {
            Console.WriteLine("Status: APROVADO!");
        }
        else
        {
            Console.WriteLine("Status: REPROVADO.");
        }
    }

    public static void CalcularMediaLista()
    {
        List<int> numeros = new List<int>();
        string entrada;

        Console.WriteLine("--- Média com List<int> ---");
        Console.WriteLine("Digite os números (ou digite 'S' para calcular):");

        // Laço para preencher a lista dinamicamente
        while (true)
        {
            Console.Write("Número: ");
            entrada = Console.ReadLine();

            if (entrada.ToUpper() == "S") break;

            if (int.TryParse(entrada, out int numero))
            {
                numeros.Add(numero);
            }
            else
            {
                Console.WriteLine("Valor inválido! Digite um número ou 'S'.");
            }
        }

        // Verifica se a lista não está vazia para evitar divisão por zero
        if (numeros.Count > 0)
        {
            // Usando LINQ para somar e contar
            double soma = numeros.Sum();
            double media = soma / numeros.Count;

            Console.WriteLine($"\nNúmeros digitados: {string.Join(", ", numeros)}");
            Console.WriteLine($"Total de elementos: {numeros.Count}");
            Console.WriteLine($"Média aritmética: {media:F2}");
        }
        else
        {
            Console.WriteLine("Nenhum número foi inserido.");
        }
    }

    public static void EncontrarMaior()
    {
        int totalNumeros = 10;
        double maior = double.MinValue; // Inicializa com o menor valor possível

        Console.WriteLine($"--- Digite {totalNumeros} números ---");

        for (int i = 1; i <= totalNumeros; i++)
        {
            Console.Write($"Número {i}: ");
            double atual = double.Parse(Console.ReadLine());

            if (atual > maior)
            {
                maior = atual;
            }
        }

        Console.WriteLine($"\nO maior valor digitado foi: {maior}");
    }

    public static void CalcularFatorial(int numero)
    {
        if (numero < 0)
        {
            Console.WriteLine("Não existe fatorial de número negativo.");
            return;
        }

        long fatorial = 1;
        for (int i = 1; i <= numero; i++)fatorial *= i;

        Console.WriteLine($"O fatorial de {numero} ({numero}!) é: {fatorial}");
    }

    public static int ContarPares(List<int> lista) {
        int cont = 0;
        foreach (int n in lista) if (n % 2 == 0) cont++;
        return cont;
    }

    public static void InverterLista(List<int> lista) {
        for (int i = lista.Count - 1; i >= 0; i--) Console.Write(lista[i] + " ");
    }

    public static double CalcularMedia(List<int> lista) {
        if (lista.Count == 0) return 0;
        double soma = 0;
        foreach (int n in lista) soma += n;
        return soma / lista.Count;
    }

    public static List<int> RemoverDuplicadosManual(List<int> lista) {
        List<int> semRepetidos = new List<int>();
        foreach (int n in lista) if (!semRepetidos.Contains(n)) semRepetidos.Add(n);
        return semRepetidos;
    }

    public static bool ExisteNaLista(List<int> lista, int busca) => lista.Contains(busca);

    public static void OrdenarManual(List<int> lista) {
        for (int i = 0; i < lista.Count - 1; i++) {
            for (int j = 0; j < lista.Count - i - 1; j++) {
                if (lista[j] > lista[j + 1]) {
                    int temp = lista[j];
                    lista[j] = lista[j + 1];
                    lista[j + 1] = temp;
                }
            }
        }
    }


    public static int ContarVogais(string texto) {
        string vogais = "aeiouAEIOU";
        int total = 0;
        foreach (char c in texto) if (vogais.Contains(c)) total++;
        return total;
    }


    public static bool EhPalindromo(string palavra) {
        string invertida = new string(palavra.Reverse().ToArray());
        return palavra.Equals(invertida, StringComparison.OrdinalIgnoreCase);
    }


    public static void ExecutarLinqInteiros() {
        var numeros = new List<int> { 5, 12, 8, 20, 3, 15, 7, 20, 8 };
        Console.WriteLine("Lista Original: " + string.Join(", ", numeros));
        
        Console.WriteLine("21. Maiores que 10: " + string.Join(", ", numeros.Where(n => n > 10)));
        Console.WriteLine("22. Ordem Crescente: " + string.Join(", ", numeros.OrderBy(n => n)));
        Console.WriteLine("23. Sem Duplicados: " + string.Join(", ", numeros.Distinct()));
        Console.WriteLine("24. Soma Total: " + numeros.Sum());
        Console.WriteLine("25. Média: " + numeros.Average());
    }


    public static void ExecutarLinqStrings() {
        var nomes = new List<string> { "Ana", "Carlos", "Amanda", "Bruno", "Fernanda", "João", "Amanda" };
        Console.WriteLine("Lista Original: " + string.Join(", ", nomes));

        Console.WriteLine("26. Ordem Alfabética: " + string.Join(", ", nomes.OrderBy(n => n)));
        Console.WriteLine("27. Começam com 'A': " + string.Join(", ", nomes.Where(n => n.StartsWith("A"))));
        Console.WriteLine("28. Mais de 5 letras: " + string.Join(", ", nomes.Where(n => n.Length > 5)));
        Console.WriteLine("29. Existe 'João'? " + (nomes.Contains("João") ? "Sim" : "Não"));
        Console.WriteLine("30. Tamanho de cada nome: " + string.Join(", ", nomes.Select(n => n.Length)));
    }
}
