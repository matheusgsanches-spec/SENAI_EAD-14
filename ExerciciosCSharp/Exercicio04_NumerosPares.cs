using System;

class Program
{
    static void Main()
    {
        int pares = 0;
        int impares = 0;
        int somaPares = 0;

        for (int i = 1; i <= 10; i++)
        {
            Console.Write($"Digite o {i}º número: ");
            int numero = int.Parse(Console.ReadLine());

            if (numero % 2 == 0)
            {
                pares++;
                somaPares += numero;
            }
            else
            {
                impares++;
            }
        }

        Console.WriteLine($"Quantidade de pares: {pares}");
        Console.WriteLine($"Quantidade de ímpares: {impares}");
        Console.WriteLine($"Soma dos pares: {somaPares}");
    }
}
