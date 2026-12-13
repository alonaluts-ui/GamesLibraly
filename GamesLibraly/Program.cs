using System;

namespace GamesLibraly
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            double[] values = new double[100];
            int count = 0;
            bool running = true;

            while (running)
            {
                ShowMenu();
                string? choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": RunAddValue(values, ref count); Pause(); break;
                    case "2": RunRemoveAt(values, ref count); Pause(); break;
                    case "3": PrintArrayTable(values, count); Pause(); break;
                    case "4": RunMaxValue(values, count); Pause(); break;
                    case "5": RunTypeReferenceDemo(values, count); Pause(); break;
                    case "6": ShowAbout(); Pause(); break;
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
            Console.WriteLine("=== БІБЛІОТЕКА КОМП'ЮТЕРНИХ ІГОР (Варіант 17 — Лаб. 9) ===");
            Console.WriteLine("1 — додати значення у масив");
            Console.WriteLine("2 — видалити елемент за номером");
            Console.WriteLine("3 — показати масив таблицею");
            Console.WriteLine("4 — знайти найбільше значення та його номер");
            Console.WriteLine("5 — дослід: значимий параметр vs елемент масиву");
            Console.WriteLine("6 — про програму");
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

        static void AddValue(double[] values, ref int count, double newValue, int capacity)
        {
            if (count >= capacity)
            {
                Console.WriteLine("Масив заповнений, місця більше немає.");
                return;
            }

            values[count] = newValue;
            count++;
        }

        static void RunAddValue(double[] values, ref int count)
        {
            Console.WriteLine("--- Додавання значення ---");
            double val = ReadDouble("Введіть числове значення (0..10000): ", 0, 10000);
            int beforeCount = count;
            AddValue(values, ref count, val, values.Length);
            Console.WriteLine($"Лічильник у Main до виклику: {beforeCount}, після виклику: {count}.");
        }

        static void RemoveAt(double[] values, ref int count, int index)
        {
            if (index < 0 || index >= count)
            {
                Console.WriteLine("Помилка: некоректний номер елемента. Видалення не виконано.");
                return;
            }

            for (int i = index; i < count - 1; i++)
            {
                values[i] = values[i + 1];
            }

            count--;
            values[count] = 0.0;
        }

        static void RunRemoveAt(double[] values, ref int count)
        {
            Console.WriteLine("--- Видалення елемента за номером ---");
            if (count <= 0)
            {
                Console.WriteLine("Масив порожній, видаляти нічого.");
                return;
            }

            int index = ReadInt($"Введіть номер елемента (0..{count - 1}): ", -100, 1000);
            RemoveAt(values, ref count, index);
        }

        static void PrintArrayTable(double[] values, int count)
        {
            Console.WriteLine("--- Вміст масиву ---");
            if (count <= 0)
            {
                Console.WriteLine("Масив порожній.");
                return;
            }

            Console.WriteLine($"{"№",6} | {"Значення",14}");
            Console.WriteLine(new string('-', 24));
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{i,6} | {values[i],14:F2}");
            }
        }

        static void FindMaxValue(double[] values, int count, out double maxValue, out int maxIndex)
        {
            if (count <= 0)
            {
                maxValue = 0.0;
                maxIndex = -1;
                return;
            }

            maxValue = values[0];
            maxIndex = 0;

            for (int i = 1; i < count; i++)
            {
                if (values[i] > maxValue)
                {
                    maxValue = values[i];
                    maxIndex = i;
                }
            }
        }

        static void RunMaxValue(double[] values, int count)
        {
            Console.WriteLine("--- Пошук найбільшого значення ---");
            FindMaxValue(values, count, out double maxValue, out int maxIndex);

            if (maxIndex < 0)
            {
                Console.WriteLine("Набір порожній: найбільше значення відсутнє.");
                return;
            }

            Console.WriteLine($"Найбільше значення: {maxValue:F2} (номер елемента: {maxIndex}).");
        }

        static void TryChangeInt(int number)
        {
            number = number + 500;
        }

        static void ChangeFirstElement(double[] values, int count, double delta)
        {
            if (count <= 0)
            {
                return;
            }
            values[0] = values[0] + delta;
        }

        static void RunTypeReferenceDemo(double[] values, int count)
        {
            Console.WriteLine("--- Дослід: значимий тип (int) vs масив ---");
            int sampleInt = 25;
            Console.WriteLine($"До виклику TryChangeInt: sampleInt = {sampleInt}");
            TryChangeInt(sampleInt);
            Console.WriteLine($"Після виклику TryChangeInt: sampleInt = {sampleInt} (не змінилося, бо передано копію)");

            if (count > 0)
            {
                Console.WriteLine($"До виклику ChangeFirstElement: values[0] = {values[0]:F2}");
                ChangeFirstElement(values, count, 15.0);
                Console.WriteLine($"Після виклику ChangeFirstElement: values[0] = {values[0]:F2} (змінилося, бо масив передається посиланням)");
            }
            else
            {
                Console.WriteLine("Масив ще порожній — додайте хоча б одне значення, щоб побачити зміну елемента масиву.");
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