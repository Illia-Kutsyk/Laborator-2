using System;
using System.Collections.Generic;

class Program
{
    static string[] movies = { "Інтерстеллар", "Джон Вік", "Месники" };
    static double[] prices = { 45, 35, 40 };

    static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== СЕРВІС ПРОКАТУ ФІЛЬМІВ ===\n");
            Console.WriteLine("1. Каталог фільмів");
            Console.WriteLine("2. Оформити прокат");
            Console.WriteLine("3. Інформація про сервіс");
            Console.WriteLine("4. Налаштування (заглушка)");
            Console.WriteLine("0. Вихід");
            Console.Write("\nВаш вибір: ");

            int choice = ReadIntSmart();

            switch (choice)
            {
                case 1:
                    ShowCatalog();
                    break;
                case 2:
                    RentMovie();
                    break;
                case 3:
                    ShowInfo();
                    break;
                case 4:
                    DummySettings();
                    break;
                case 0:
                    return;
                default:
                    Console.WriteLine("Невірний вибір!");
                    Pause();
                    break;
            }
        }
    }

    static void ShowCatalog()
    {
        Console.Clear();
        Console.WriteLine("--- Каталог фільмів ---\n");

        for (int i = 0; i < movies.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {movies[i]} - {prices[i]} грн/день");
        }

        Pause();
    }

    static void RentMovie()
    {
        Console.Clear();
        Console.WriteLine("--- Оформлення прокату ---\n");

        for (int i = 0; i < movies.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {movies[i]} - {prices[i]} грн/день");
        }

        Console.Write("\nОберіть номер фільму: ");
        int index = ReadIntInRange(1, movies.Length) - 1;

        Console.Write("Кількість днів: ");
        int days = ReadPositiveInt();

        double total = prices[index] * days;
        double discounted = Math.Round(total * 0.9, 2);

        Console.WriteLine($"\nВи взяли: {movies[index]}");
        Console.WriteLine($"Ціна за день: {prices[index]} грн");
        Console.WriteLine($"Кількість днів: {days}");
        Console.WriteLine($"Загальна сума: {total} грн");
        Console.WriteLine($"Сума зі знижкою (10%): {discounted} грн");

        Pause();
    }

    static void ShowInfo()
    {
        Console.Clear();
        Console.WriteLine("--- Інформація про сервіс ---\n");
        Console.WriteLine("Онлайн-сервіс прокату фільмів.");
        Console.WriteLine("Доступно 3 фільми.");
        Console.WriteLine("Можливий розрахунок знижки.");
        Pause();
    }

    static void DummySettings()
    {
        Console.Clear();
        Console.WriteLine("Налаштування ще не доступні.");
        Pause();
    }

    static int ReadIntSmart()
    {
        string input = "";
        while (true)
        {
            ConsoleKeyInfo key = Console.ReadKey(intercept: true);

            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                if (input == "") input = "0";
                return int.Parse(input);
            }

            if (key.Key == ConsoleKey.Backspace)
            {
                if (input.Length > 0)
                {
                    input = input.Remove(input.Length - 1);
                    Console.Write("\b \b");
                }
                continue;
            }

            if (!char.IsDigit(key.KeyChar))
                continue;

            input += key.KeyChar;
            Console.Write(key.KeyChar);
        }
    }

    static int ReadPositiveInt()
    {
        int n = ReadIntSmart();
        while (n <= 0)
        {
            Console.Write("Число має бути > 0, спробуйте ще раз: ");
            n = ReadIntSmart();
        }
        return n;
    }

    static int ReadIntInRange(int min, int max)
    {
        int n = ReadIntSmart();
        while (n < min || n > max)
        {
            Console.Write($"Введіть число від {min} до {max}: ");
            n = ReadIntSmart();
        }
        return n;
    }

    static void Pause()
    {
        Console.WriteLine("\nНатисніть Enter для продовження...");
        Console.ReadLine();
    }
}
