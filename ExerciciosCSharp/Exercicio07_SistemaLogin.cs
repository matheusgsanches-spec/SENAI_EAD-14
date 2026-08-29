using System;

class Program
{
    static void Main()
    {
        const string usuarioCorreto = "admin";
        const string senhaCorreta = "1234";

        for (int tentativa = 1; tentativa <= 3; tentativa++)
        {
            Console.Write("Usuário: ");
            string usuario = Console.ReadLine();
            Console.Write("Senha: ");
            string senha = Console.ReadLine();

            if (usuario == usuarioCorreto && senha == senhaCorreta)
            {
                Console.WriteLine("Login realizado com sucesso!");
                return;
            }

            Console.WriteLine("Usuário ou senha incorretos.");
        }

        Console.WriteLine("Usuário bloqueado.");
    }
}
