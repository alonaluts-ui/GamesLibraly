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
                    case "1": TabulateCostPerHour(); Pause(); break;
                    case "2": ShowGenreActivityTable(); Pause(); break;
                    case "3": ShowAbout(); Pause(); break;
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
            Console.WriteLine("Сутності та поля:");
            Console.WriteLine("  1. User (Користувач): Id (int), Nickname (string), Email (string)");
            Console.WriteLine("  2. Game (Гра — головна): Id (int), Title (string), Price (double), HoursPlayed (double), GenreId (int)");
            Console.WriteLine("  3. Genre (Жанр — довідник): Id (int), Name (string), Description (string)");
        }

        static void TabulateCostPerHour()
        {
            Console.WriteLine("--- Табулювання функції ---");
            double start = ReadDouble("Введіть початкове значення (1..1000): ", 1, 1000);
            double end = ReadDouble("Введіть кінцеве значення (1..1000): ", 1, 1000);
            double step = ReadDouble("Введіть крок табулювання (0.1..500): ", 0.1, 500);

            if (start > end)
            {
                double temp = start;
                start = end;
                end = temp;
            }

            Console.WriteLine();
            Console.WriteLine($"{"X (аргумент)",14} | {"f(X) (значення)",18}");
            Console.WriteLine(new string('-', 35));

            for (double x = start; x <= end + 1e-9; x += step)
            {
                double fx = x == 0 ? 0.0 : (100.0 + 15.0 * Math.Sqrt(Math.Abs(x))) / Math.Max(1.0, Math.Abs(x));
                Console.WriteLine($"{x,14:F2} | {fx,18:F2}");
            }
        }

        static void ShowGenreActivityTable()
        {
            Console.WriteLine("--- Зведена таблиця за жанрами та днями ---");
            string[] genres = { "RPG", "Strategy", "Action", "Indie" };
            string[] days = { "Пн", "Вт", "Ср", "Чт", "Пт" };

            int rows = genres.Length;
            int cols = days.Length;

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

            Console.Write($"{"Жанр",12}");
            for (int c = 0; c < cols; c++) Console.Write($"{days[c],10}");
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
            for (int c = 0; c < cols; c++) Console.Write($"{colTotals[c],10:F2}");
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