using System;
using System.Globalization;

class Aluno
{
    public string Nome;
    public int Idade;
    public double Nota1;
    public double Nota2;
    public double Media;
}

class Program
{
    static void Main()
    {
        Aluno[] alunos = new Aluno[5];

        for (int i = 0; i < alunos.Length; i++)
        {
            alunos[i] = CadastrarAluno(i + 1);
        }

        MostrarResultado(alunos);
    }

    static Aluno CadastrarAluno(int numero)
    {
        Aluno aluno = new Aluno();
        Console.WriteLine($"\n--- Cadastro do aluno {numero} ---");
        Console.Write("Nome: ");
        aluno.Nome = Console.ReadLine()!;
        Console.Write("Idade: ");
        aluno.Idade = int.Parse(Console.ReadLine());
        Console.Write("Nota 1: ");
        aluno.Nota1 = double.Parse(Console.ReadLine()!.Replace(',', '.'), CultureInfo.InvariantCulture);
        Console.Write("Nota 2: ");
        aluno.Nota2 = double.Parse(Console.ReadLine()!.Replace(',', '.'), CultureInfo.InvariantCulture);
        aluno.Media = CalcularMedia(aluno.Nota1, aluno.Nota2);
        return aluno;
    }

    static double CalcularMedia(double nota1, double nota2)
    {
        return (nota1 + nota2) / 2;
    }

    static void MostrarAlunos(Aluno[] alunos)
    {
        foreach (Aluno aluno in alunos)
        {
            string situacao = aluno.Media >= 7 ? "Aprovado" : "Reprovado";
            Console.WriteLine($"Nome: {aluno.Nome} | Idade: {aluno.Idade} | Média: {aluno.Media:F1} | Situação: {situacao}");
        }
    }

    static void MostrarResultado(Aluno[] alunos)
    {
        Aluno melhorAluno = alunos[0];
        double somaMedias = 0;

        foreach (Aluno aluno in alunos)
        {
            somaMedias += aluno.Media;
            if (aluno.Media > melhorAluno.Media) melhorAluno = aluno;
        }

        Console.WriteLine("\n===== ALUNOS CADASTRADOS =====");
        MostrarAlunos(alunos);
        Console.WriteLine($"\nAluno com maior média: {melhorAluno.Nome} ({melhorAluno.Media:F1})");
        Console.WriteLine($"Média geral da turma: {somaMedias / alunos.Length:F1}");
    }
}
