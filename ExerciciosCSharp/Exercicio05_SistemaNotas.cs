using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        Console.Write("Nome do aluno: ");
        string nome = Console.ReadLine()!;
        double soma = 0;

        for (int i = 1; i <= 3; i++)
        {
            Console.Write($"Nota {i}: ");
            soma += double.Parse(Console.ReadLine()!.Replace(',', '.'), CultureInfo.InvariantCulture);
        }

        double media = soma / 3;
        string situacao;

        if (media >= 7)
            situacao = "Aprovado";
        else if (media >= 5)
            situacao = "Recuperação";
        else
            situacao = "Reprovado";

        Console.WriteLine($"\nAluno: {nome}");
        Console.WriteLine($"Média: {media:F1}");
        Console.WriteLine($"Situação: {situacao}");
    }
}
