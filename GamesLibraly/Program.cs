using System;

namespace GamesLibraly
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            bool running = true;

            while (running)
            {
                ShowMenu();
                string? choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": RunTabulation(); Pause(); break;
                    case "2": RunGenreTable(); Pause(); break;
                    case "3": RunCostCalculation(); Pause(); break;
                    case "4": ShowAbout(); Pause(); break;
                    case "0": running = false; break;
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
            Console.WriteLine("=== БІБЛІОТЕКА КОМП'ЮТЕРНИХ ІГОР (Варіант 17) ===");
            Console.WriteLine("1 — табулювання функції (вартість / година)");
            Console.WriteLine("2 — таблиця показників за жанрами та днями");
            Console.WriteLine("3 — розрахунок вартості однієї години гри");
            Console.WriteLine("4 — про програму");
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
            Console.WriteLine("Сутності та поля:");
            Console.WriteLine("  1. User (Користувач): Id (int), Nickname (string), Email (string)");
            Console.WriteLine("  2. Game (Гра — головна): Id (int), Title (string), Price (double), HoursPlayed (double), GenreId (int)");
            Console.WriteLine("  3. Genre (Жанр — довідник): Id (int), Name (string), Description (string)");
        }

        static double CalculateCostPerHour(double price, double hours)
        {
            if (hours <= 0)
            {
                return 0.0;
            }
            return price / hours;
        }

        static void RunCostCalculation()
        {
            Console.WriteLine("--- Розрахунок вартості години гри ---");
            double price = ReadDouble("Введіть вартість гри у грн (0..10000): ", 0, 10000);
            double hours = ReadDouble("Введіть кількість награних годин (0.1..5000): ", 0.1, 5000);

            double costPerHour = CalculateCostPerHour(price, hours);
            Console.WriteLine($"Вартість однієї години гри: {costPerHour:F2} грн/год.");
        }

        static void RunTabulation()
        {
            Console.WriteLine("--- Табулювання функції вартості години ---");
            double start = ReadDouble("Введіть початкову кількість годин (1..500): ", 1, 500);
            double end = ReadDouble("Введіть кінцеву кількість годин (1..500): ", 1, 500);
            double step = ReadDouble("Введіть крок табулювання (0.5..100): ", 0.5, 100);

            TabulateCostTable(start, end, step);
        }

        static void TabulateCostTable(double start, double end, double step)
        {
            if (step <= 0)
            {
                Console.WriteLine("Помилка: крок має бути більшим за нуль.");
                return;
            }

            if (start > end)
            {
                double temp = start;
                start = end;
                end = temp;
                Console.WriteLine("Примітка: межі діапазону впорядковано від меншого до більшого.");
            }

            const double baseGamePrice = 600.0;
            Console.WriteLine();
            Console.WriteLine($"{"Години (X)",14} | {"Ціна/год f(X)",18}");
            Console.WriteLine(new string('-', 35));

            for (double x = start; x <= end + 1e-9; x += step)
            {
                double fx = CalculateCostPerHour(baseGamePrice, x);
                Console.WriteLine($"{x,14:F2} | {fx,18:F2}");
            }
        }

        static void RunGenreTable()
        {
            Console.WriteLine("--- Зведена таблиця витрат за жанрами та днями ---");
            int daysCount = ReadInt("Введіть кількість днів для звіту (1..7): ", 1, 7);
            ShowGenreActivityTable(daysCount);
        }

        static void ShowGenreActivityTable(int daysCount)
        {
            string[] genres = { "RPG", "Strategy", "Action", "Indie" };
            string[] allDays = { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Нд" };

            int rows = genres.Length;
            int cols = daysCount;

            double[,] matrix = new double[rows, cols];
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    matrix[r, c] = Math.Round((r + 1) * 12.5 + (c + 1) * 6.0, 2);
                }
            }

            double[] colTotals = new double[cols];
            double grandTotal = 0.0;

            Console.WriteLine();
            Console.Write($"{"Жанр",12}");
            for (int c = 0; c < cols; c++)
            {
                Console.Write($"{allDays[c],10}");
            }
            Console.WriteLine($"{"Разом",12}");
            Console.WriteLine(new string('-', 12 + cols * 10 + 12));

            for (int r = 0; r < rows; r++)
            {
                double rowTotal = 0.0;
                Console.Write($"{genres[r],12}");

                for (int c = 0; c < cols; c++)
                {
                    double val = matrix[r, c];
                    Console.Write($"{val,10:F2}");
                    rowTotal += val;
                    colTotals[c] += val;
                }

                grandTotal += rowTotal;
                Console.WriteLine($"{rowTotal,12:F2}");
            }

            Console.WriteLine(new string('-', 12 + cols * 10 + 12));
            Console.Write($"{"Підсумок",12}");
            for (int c = 0; c < cols; c++)
            {
                Console.Write($"{colTotals[c],10:F2}");
            }
            Console.WriteLine($"{grandTotal,12:F2}");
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