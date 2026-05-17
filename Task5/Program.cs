using System;

class Program
{
    static double CalculateQuotient(double a, double b)
    {
        return a / b;
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.Write("Введіть дійсне число a: ");
        double x = double.Parse(Console.ReadLine());

        Console.Write("Введіть дійсне число b: ");
        double y = double.Parse(Console.ReadLine());

        Console.WriteLine($"Частка: {CalculateQuotient(x, y)}");
    }
}