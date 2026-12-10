using System;
using System.Text;

namespace GamesLibraly
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            bool running = true;

            while (running)
            {
                Console.WriteLine("=== Бібліотека комп'ютерних ігор ===");
                Console.WriteLine("1 — довідка про застосунок");
                Console.WriteLine("2 — таблиця вартості години гри (табулювання)");
                Console.WriteLine("3 — таблиця награних годин за жанрами і днями");
                Console.WriteLine("4 — показати всі ігри (поки не зроблено)");
                Console.WriteLine("5 — додати гру (поки не зроблено)");
                Console.WriteLine("0 — вихід");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAbout();
                        Pause();
                        break;

                    case "2":
                        ShowCostPerHourTable();
                        Pause();
                        break;

                    case "3":
                        ShowGenreActivityTable();
                        Pause();
                        break;

                    case "4":
                    case "5":
                        Console.WriteLine("Цей функціонал буде реалізовано в наступних лабораторних роботах.");
                        Pause();
                        break;

                    case "0":
                        running = false;
                        Console.WriteLine("Роботу завершено. До побачення!");
                        break;

                    default:
                        Console.WriteLine("Помилка: такого пункту меню не існує. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
        }

        // Пауза перед очищенням екрана та поверненням у меню
        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу для повернення в меню...");
            Console.ReadKey(true);
            Console.Clear();
        }

        // Пункт 1: Довідка про тему проєкту (Варіант 17)
        static void ShowAbout()
        {
            Console.WriteLine("=== Довідка про наскрізний проєкт ===");
            Console.WriteLine("Тема (варіант 17): Бібліотека комп'ютерних ігор");
            Console.WriteLine("Сутності: Користувач, Гра (головна), Жанр (довідник).");
            Console.WriteLine("Підсумкова величина: скільки грошей витрачено й скільки годин награно за жанрами.\n");
            Console.WriteLine("Поля головної сутності «Гра» (8 полів):");
            Console.WriteLine("  1. код (int) — унікальний ідентифікатор запису");
            Console.WriteLine("  2. назва (string) — назва комп'ютерної гри");
            Console.WriteLine("  3. студія (string) — розробник гри");
            Console.WriteLine("  4. код жанру (int) — посилання на довідник жанрів");
            Console.WriteLine("  5. рік виходу (int) — рік релізу гри");
            Console.WriteLine("  6. ціна (double) — вартість придбання гри у грн");
            Console.WriteLine("  7. годин награно (int) — загальний час у грі");
            Console.WriteLine("  8. оцінка (int) — особистий рейтинг гри (від 1 до 10)");
        }

        // Пункт 2: Табулювання функції (вартість однієї години гри залежно від часу проходження)
        static void ShowCostPerHourTable()
        {
            Console.WriteLine("=== Табулювання ефективності витрат на гру (базова ціна 1200 грн) ===");
            Console.Write("Введіть початкову кількість годин (наприклад, 5,0): ");
            if (!double.TryParse(Console.ReadLine(), out double from) || from <= 0)
            {
                Console.WriteLine("Помилка: потрібно ввести додатне число.");
                return;
            }

            Console.Write("Введіть кінцеву кількість годин (наприклад, 25,0): ");
            if (!double.TryParse(Console.ReadLine(), out double to) || to < from)
            {
                Console.WriteLine("Помилка: кінцеве значення має бути не меншим за початкове.");
                return;
            }

            Console.Write("Введіть крок табулювання (наприклад, 2,5): ");
            if (!double.TryParse(Console.ReadLine(), out double step) || step <= 0)
            {
                Console.WriteLine("Помилка: крок має бути додатним числом (більшим за нуль).");
                return;
            }

            Console.WriteLine();
            Console.WriteLine($"{"Годин у грі",14} | {"Вартість 1 год (грн)",22}");
            Console.WriteLine(new string('-', 40));

            double basePrice = 1200.0;
            int rowsCount = 0;

            for (double hours = from; hours <= to + 1e-9; hours += step)
            {
                double costPerHour = (basePrice / hours) + 1.5 * Math.Sqrt(hours);
                Console.WriteLine($"{hours,14:F2} | {costPerHour,22:F2}");
                rowsCount++;
            }

            Console.WriteLine(new string('-', 40));
            Console.WriteLine($"Побудовано рядків: {rowsCount}");
        }

        // Пункт 3: Таблиця з двома входами вкладеними циклами та підсумками
        static void ShowGenreActivityTable()
        {
            Console.WriteLine("=== Таблиця награних годин за жанрами та днями тижня ===");
            Console.Write("Введіть кількість жанрів (рядків, від 1 до 10): ");
            if (!int.TryParse(Console.ReadLine(), out int rows) || rows <= 0 || rows > 10)
            {
                Console.WriteLine("Помилка: кількість рядків має бути цілим числом від 1 до 10.");
                return;
            }

            Console.Write("Введіть кількість днів (стовпців, від 1 до 7): ");
            if (!int.TryParse(Console.ReadLine(), out int cols) || cols <= 0 || cols > 7)
            {
                Console.WriteLine("Помилка: кількість стовпців має бути цілим числом від 1 до 7.");
                return;
            }

            Console.WriteLine();

            int[] colTotals = new int[cols];
            int grandTotal = 0;

            Console.Write($"{"Жанр \\ День",-14}");
            for (int c = 1; c <= cols; c++)
            {
                Console.Write($"{"День " + c,9}");
            }
            Console.WriteLine($"{"Разом",10}");
            Console.WriteLine(new string('-', 14 + cols * 9 + 10));

            for (int r = 1; r <= rows; r++)
            {
                int rowTotal = 0;
                Console.Write($"{"Жанр #" + r,-14}");

                for (int c = 1; c <= cols; c++)
                {
                    int hoursPlayed = (r * 2 + c) % 6 + 1;

                    Console.Write($"{hoursPlayed,9}");
                    rowTotal += hoursPlayed;
                    colTotals[c - 1] += hoursPlayed;
                }

                grandTotal += rowTotal;
                Console.WriteLine($"{rowTotal,10}");
            }

            Console.WriteLine(new string('-', 14 + cols * 9 + 10));
            Console.Write($"{"Підсумок",-14}");
            for (int c = 0; c < cols; c++)
            {
                Console.Write($"{colTotals[c],9}");
            }
            Console.WriteLine($"{grandTotal,10}");
        }
    }
}