using System;

class Program
{
    static void Main()
    {
        int maiorIdade = 0;
        int menorIdade = 0;
        int somaIdades = 0;
        int maioresDeIdade = 0;
        int menoresDeIdade = 0;

        for (int i = 1; i <= 10; i++)
        {
            Console.Write($"Digite a idade da pessoa {i}: ");
            int idade = int.Parse(Console.ReadLine());

            if (i == 1 || idade > maiorIdade) maiorIdade = idade;
            if (i == 1 || idade < menorIdade) menorIdade = idade;

            somaIdades += idade;
            if (idade >= 18) maioresDeIdade++;
            else menoresDeIdade++;
        }

        Console.WriteLine($"\nMaior idade: {maiorIdade}");
        Console.WriteLine($"Menor idade: {menorIdade}");
        Console.WriteLine($"Média das idades: {somaIdades / 10.0:F1}");
        Console.WriteLine($"Maiores de idade: {maioresDeIdade}");
        Console.WriteLine($"Menores de idade: {menoresDeIdade}");
    }
}
