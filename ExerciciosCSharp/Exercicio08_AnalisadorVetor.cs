using System;

class Program
{
    static void Main()
    {
        int[] numeros = new int[10];
        int soma = 0;
        int pares = 0;
        int negativos = 0;

        for (int i = 0; i < numeros.Length; i++)
        {
            Console.Write($"Digite o {i + 1}º número: ");
            numeros[i] = int.Parse(Console.ReadLine());
            soma += numeros[i];

            if (numeros[i] % 2 == 0) pares++;
            if (numeros[i] < 0) negativos++;
        }

        int maior = numeros[0];
        int menor = numeros[0];

        foreach (int numero in numeros)
        {
            if (numero > maior) maior = numero;
            if (numero < menor) menor = numero;
        }

        Console.WriteLine($"\nMaior número: {maior}");
        Console.WriteLine($"Menor número: {menor}");
        Console.WriteLine($"Soma: {soma}");
        Console.WriteLine($"Média: {soma / 10.0:F1}");
        Console.WriteLine($"Quantidade de pares: {pares}");
        Console.WriteLine($"Quantidade de negativos: {negativos}");
    }
}
