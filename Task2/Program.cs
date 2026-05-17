using System;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.Write("Введіть двозначне число: ");
        int n = Math.Abs(int.Parse(Console.ReadLine()));

        bool isSame = (n / 10) == (n % 10);

        Console.WriteLine(isSame ? "Так" : "Ні");
    }
}