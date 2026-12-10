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
                        Console.WriteLine("Табулювання: поки не зроблено.");
                        Pause();
                        break;

                    case "3":
                        Console.WriteLine("Таблиця за жанрами: поки не зроблено.");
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

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу для повернення в меню...");
            Console.ReadKey(true);
            Console.Clear();
        }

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
    }
}