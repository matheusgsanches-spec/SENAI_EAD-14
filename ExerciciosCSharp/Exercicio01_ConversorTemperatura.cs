using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        Console.Write("Digite a temperatura em Celsius: ");
        double celsius = double.Parse(Console.ReadLine()!.Replace(',', '.'), CultureInfo.InvariantCulture);
        double fahrenheit = celsius * 1.8 + 32;
        double kelvin = celsius + 273.15;

        Console.WriteLine($"Temperatura em Fahrenheit: {fahrenheit:G}");
        Console.WriteLine($"Temperatura em Kelvin: {kelvin:G}");
    }
}
