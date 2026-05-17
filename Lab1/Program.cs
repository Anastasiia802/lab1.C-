using System;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.Write("Введіть перший катет: ");
        double a = double.Parse(Console.ReadLine());

        Console.Write("Введіть другий катет: ");
        double b = double.Parse(Console.ReadLine());

        double c = Math.Sqrt(a * a + b * b);
        double p = a + b + c;

        Console.WriteLine($"Периметр трикутника: {p}");
    }
}