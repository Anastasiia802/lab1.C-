using System;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.Write("Введіть кількість місяців m, що пройшли: ");
        int m = int.Parse(Console.ReadLine());

        int currentMonth = DateTime.Now.Month;
        int targetMonth = currentMonth - (m % 12);

        if (targetMonth <= 0)
        {
            targetMonth += 12;
        }

        string monthName = targetMonth switch
        {
            1 => "Січень",
            2 => "Лютий",
            3 => "Березень",
            4 => "Квітень",
            5 => "Травень",
            6 => "Червень",
            7 => "Липень",
            8 => "Серпень",
            9 => "Вересень",
            10 => "Жовтень",
            11 => "Листопад",
            12 => "Грудень",
            _ => "Помилка"
        };

        Console.WriteLine($"Назва шуканого місяця: {monthName}");
    }
}