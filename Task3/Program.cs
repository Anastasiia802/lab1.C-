using System;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.Write("Введіть координату x: ");
        double x = double.Parse(Console.ReadLine());

        Console.Write("Введіть координату y: ");
        double y = double.Parse(Console.ReadLine());

        double r2 = x * x + y * y;

        if (r2 > 9 && r2 < 64)
            Console.WriteLine("Так");
        else if (r2 < 9 || r2 > 64)
            Console.WriteLine("Ні");
        else
            Console.WriteLine("На межі");
    }
}