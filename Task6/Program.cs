using System;

class Program
{
    static void Main()
        
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.Write("Введіть дійсне число a: ");
        double a = double.Parse(Console.ReadLine());

        Console.Write("Введіть дійсне число b: ");
        double b = double.Parse(Console.ReadLine());

        double result = (a / (a * a + 1)) + (b / (b * b + 1));

        Console.WriteLine($"Результат виразу: {result}"); Console.WriteLine(result);    
    }
}