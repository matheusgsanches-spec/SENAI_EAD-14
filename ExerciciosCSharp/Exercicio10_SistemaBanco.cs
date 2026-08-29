using System;
using System.Globalization;

class Program
{
    static decimal saldo = 1000.00m;

    static void Main()
    {
        int opcao;

        do
        {
            MostrarMenu();
            Console.Write("Escolha uma opção: ");

            if (!int.TryParse(Console.ReadLine(), out opcao))
            {
                Console.WriteLine("Opção inválida.");
                continue;
            }

            switch (opcao)
            {
                case 1: ConsultarSaldo(); break;
                case 2: Depositar(); break;
                case 3: Sacar(); break;
                case 4: Console.WriteLine("Obrigado por utilizar o banco."); break;
                default: Console.WriteLine("Opção inválida."); break;
            }
        } while (opcao != 4);
    }

    static void MostrarMenu()
    {
        Console.WriteLine("\n===== BANCO =====");
        Console.WriteLine("1 - Consultar saldo");
        Console.WriteLine("2 - Depositar");
        Console.WriteLine("3 - Sacar");
        Console.WriteLine("4 - Sair");
    }

    static void ConsultarSaldo()
    {
        Console.WriteLine($"Saldo atual: R$ {saldo:F2}");
    }

    static void Depositar()
    {
        Console.Write("Valor do depósito: R$ ");
        if (!decimal.TryParse(Console.ReadLine()!.Replace(',', '.'), NumberStyles.Number,
                CultureInfo.InvariantCulture, out decimal valor) || valor <= 0)
        {
            Console.WriteLine("Erro: informe um valor maior que zero.");
            return;
        }

        saldo += valor;
        Console.WriteLine("Depósito realizado com sucesso!");
    }

    static void Sacar()
    {
        Console.Write("Valor do saque: R$ ");
        if (!decimal.TryParse(Console.ReadLine()!.Replace(',', '.'), NumberStyles.Number,
                CultureInfo.InvariantCulture, out decimal valor) || valor <= 0)
        {
            Console.WriteLine("Erro: informe um valor maior que zero.");
        }
        else if (valor > saldo)
        {
            Console.WriteLine("Erro: saldo insuficiente.");
        }
        else
        {
            saldo -= valor;
            Console.WriteLine("Saque realizado com sucesso!");
        }
    }
}
