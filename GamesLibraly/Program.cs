using System;

namespace GamesLibraly
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            const int Capacity = 100;
            int[] ids = new int[Capacity];
            string[] titles = new string[Capacity];
            double[] prices = new double[Capacity];
            double[] hoursPlayed = new double[Capacity];
            int[] genreIds = new int[Capacity];

            int count = 0;
            int nextId = 1;
            bool running = true;

            while (running)
            {
                ShowMenu();
                string? choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        PrintGamesTable(ids, titles, prices, hoursPlayed, genreIds, count);
                        Pause();
                        break;
                    case "2":
                        AddGame(ids, titles, prices, hoursPlayed, genreIds, ref count, ref nextId, Capacity);
                        Pause();
                        break;
                    case "3":
                        ShowAbout();
                        Pause();
                        break;
                    case "0":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Немає такого пункту.");
                        Pause();
                        break;
                }
            }
        }

        static void ShowMenu()
        {
            Console.Clear();
            Console.WriteLine("=== БІБЛІОТЕКА КОМП'ЮТЕРНИХ ІГОР (Варіант 17 — Лаб. 10) ===");
            Console.WriteLine("1 — показати всі записи");
            Console.WriteLine("2 — додати запис");
            Console.WriteLine("3 — про програму");
            Console.WriteLine("0 — вихід");
            Console.Write("Ваш вибір: ");
        }

        static void Pause()
        {
            Console.WriteLine();
            Console.Write("Натисніть Enter, щоб продовжити...");
            Console.ReadLine();
        }

        static void ShowAbout()
        {
            Console.WriteLine("=== Про програму ===");
            Console.WriteLine("Тема: Варіант 17 — Бібліотека комп'ютерних ігор.");
            Console.WriteLine("Головна сутність Game (паралельні масиви):");
            Console.WriteLine("  Id (int) — унікальний номер запису (призначає програма)");
            Console.WriteLine("  Title (string) — назва гри");
            Console.WriteLine("  Price (double) — вартість гри у грн");
            Console.WriteLine("  HoursPlayed (double) — награні години");
            Console.WriteLine("  GenreId (int) — код жанру з довідника (1..5)");
        }

        static double CalculateTotalLibraryCost(double[] prices, int count)
        {
            if (count <= 0)
            {
                return 0.0;
            }

            double total = 0.0;
            for (int i = 0; i < count; i++)
            {
                total += prices[i];
            }
            return total;
        }

        static void PrintGamesTable(
            int[] ids,
            string[] titles,
            double[] prices,
            double[] hoursPlayed,
            int[] genreIds,
            int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            Console.WriteLine($"{"№",4}  {"Назва гри",-28} {"Ціна, грн",11} {"Години",9} {"Код жанру",11}");
            Console.WriteLine(new string('-', 69));

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{ids[i],4}  {titles[i],-28} {prices[i],11:F2} {hoursPlayed[i],9:F1} {genreIds[i],11}");
            }

            Console.WriteLine(new string('-', 69));
            double totalCost = CalculateTotalLibraryCost(prices, count);
            Console.WriteLine($"Записів: {count}.");
            Console.WriteLine($"Загальна вартість бібліотеки: {totalCost:F2} грн.");
        }

        static void AddGame(
            int[] ids,
            string[] titles,
            double[] prices,
            double[] hoursPlayed,
            int[] genreIds,
            ref int count,
            ref int nextId,
            int capacity)
        {
            if (count == capacity)
            {
                Console.WriteLine("Сховище заповнене, видаліть щось зайве.");
                return;
            }

            Console.WriteLine("--- Додавання нової гри ---");
            string title = ReadText("Назва гри: ");
            double price = ReadDouble("Вартість гри у грн (0..20000): ", 0, 20000);
            double hours = ReadDouble("Награно годин (0..10000): ", 0, 10000);
            int genreId = ReadInt("Код жанру (1-RPG, 2-Strategy, 3-Action, 4-Indie, 5-Adventure): ", 1, 5);

            ids[count] = nextId;
            titles[count] = title;
            prices[count] = price;
            hoursPlayed[count] = hours;
            genreIds[count] = genreId;

            count++;
            nextId++;

            Console.WriteLine($"Додано гру №{ids[count - 1]} («{titles[count - 1]}»).");
        }

        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }
                Console.WriteLine("Помилка: рядок не може бути порожнім.");
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (!double.TryParse(input, out double value))
                {
                    Console.WriteLine("Помилка: введено не число. Спробуйте ще раз.");
                    continue;
                }
                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: значення має бути в межах від {min} до {max}.");
                    continue;
                }
                return value;
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (!int.TryParse(input, out int value))
                {
                    Console.WriteLine("Помилка: введено не ціле число. Спробуйте ще раз.");
                    continue;
                }
                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: значення має бути в межах від {min} до {max}.");
                    continue;
                }
                return value;
            }
        }
    }
}