using System;

class Program
{
    static void Main()
    {
        const string senhaCorreta = "123456";

        for (int tentativa = 1; tentativa <= 3; tentativa++)
        {
            Console.Write("Digite a senha: ");
            string senha = Console.ReadLine();

            if (senha == senhaCorreta)
            {
                Console.WriteLine("Acesso permitido!");
                return;
            }

            Console.WriteLine("Senha incorreta.");
        }

        Console.WriteLine("Acesso bloqueado!");
    }
}
