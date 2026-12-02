using System;
namespace Laba12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                ShowMenu();
                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Ошибка: введите целое число.");
                    continue;
                }
                if (choice == 0)
                {
                    break;
                }
                Console.WriteLine();
                RunTask(choice);
                Console.WriteLine("\nНажмите любую клавишу, чтобы продолжить...");
                Console.ReadKey();
                Console.Clear();
            }
        }
        private static void ShowMenu()
        {
            Console.WriteLine("ЛАБОРАТОРНАЯ РАБОТА №12");
            Console.WriteLine("ВЫБЕРИТЕ НОМЕР ЗАДАЧИ (0 - 4)");
            Console.WriteLine(" 0. Выход из программы");
            Console.WriteLine(" 1. Возведение чисел в квадрат (переменное количество чисел)");
            Console.WriteLine(" 2. Умножение отрицательных элементов массива на число");
            Console.WriteLine(" 3. Нумерация строк (переменное количество строк)");
            Console.WriteLine(" 4. Запуск всех трех задач на готовых данных");
            Console.Write("\nВаш выбор: ");
        }
        private static void RunTask(int choice)
        {
            switch (choice)
            {
                case 1:
                    RunTask1();
                    break;
                case 2:
                    RunTask2();
                    break;
                case 3:
                    RunTask3();
                    break;
                case 4:
                    RunAllTasks();
                    break;
                default:
                    Console.WriteLine("Такой задачи нет в списке (от 1 до 4).");
                    break;
            }
        }
        private static int[] SquareNumbers(params int[] numbers)
        {
            int[] squares = new int[numbers.Length];
            for (int i = 0; i < numbers.Length; i++)
            {
                squares[i] = numbers[i] * numbers[i];
            }
            return squares;
        }
        private static void MultiplyNegativeElements(int multiplier, params int[] numbers)
        {
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] < 0)
                {
                    numbers[i] *= multiplier;
                }
            }
        }
        private static string[] AddNumbering(int firstNumber, params string[] lines)
        {
            string[] numberedLines = new string[lines.Length];
            for (int i = 0; i < lines.Length; i++)
            {
                numberedLines[i] = $"{firstNumber + i}. {lines[i]}";
            }
            return numberedLines;
        }
        private static void RunTask1()
        {
            Console.WriteLine("Задание 1: Возведение чисел в квадрат");
            if (!TryReadIntegers("Введите целые числа через пробел: ", out int[] numbers))
            {
                return;
            }
            PrintArray("Квадраты", SquareNumbers(numbers));
        }
        private static void RunTask2()
        {
            Console.WriteLine("Задание 2: Умножение отрицательных элементов на число");
            if (!TryReadIntegers("Введите элементы массива через пробел: ", out int[] numbers))
            {
                return;
            }
            Console.Write("Введите множитель: ");
            if (!int.TryParse(Console.ReadLine(), out int multiplier))
            {
                Console.WriteLine("Ошибка ввода множителя.");
                return;
            }
            PrintArray("Исходный массив", numbers);
            MultiplyNegativeElements(multiplier, numbers);
            PrintArray("Результат", numbers);
        }
        private static void RunTask3()
        {
            Console.WriteLine("Задание 3: Нумерация строк");
            Console.Write("Введите строки через запятую: ");
            string[] lines = Console.ReadLine().Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            if (lines.Length == 0)
            {
                Console.WriteLine("Ошибка: не введено ни одной строки.");
                return;
            }
            Console.Write("Введите начальный номер: ");
            if (!int.TryParse(Console.ReadLine(), out int firstNumber))
            {
                Console.WriteLine("Ошибка ввода номера.");
                return;
            }
            for (int i = 0; i < lines.Length; i++)
            {
                lines[i] = lines[i].Trim();
            }
            PrintLines("Результат", AddNumbering(firstNumber, lines));
        }
        private static void RunAllTasks()
        {
            Console.WriteLine("Задание 1: SquareNumbers(2, -3, 4)");
            PrintArray("Квадраты", SquareNumbers(2, -3, 4));

            Console.WriteLine("\nЗадание 2: MultiplyNegativeElements(10, 5, -2, 7, -1)");
            int[] numbers = { 5, -2, 7, -1 };
            MultiplyNegativeElements(10, numbers);
            PrintArray("Результат", numbers);

            Console.WriteLine("\nЗадание 3: AddNumbering(5, \"яблоко\", \"груша\", \"слива\")");
            PrintLines("Результат", AddNumbering(5, "яблоко", "груша", "слива"));
        }
        private static bool TryReadIntegers(string message, out int[] numbers)
        {
            Console.Write(message);
            string[] parts = Console.ReadLine().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            numbers = new int[parts.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                if (!int.TryParse(parts[i], out numbers[i]))
                {
                    Console.WriteLine($"Ошибка: \"{parts[i]}\" не является целым числом.");
                    return false;
                }
            }
            if (numbers.Length == 0)
            {
                Console.WriteLine("Ошибка: не введено ни одного числа.");
                return false;
            }
            return true;
        }
        private static void PrintArray(string title, int[] array)
        {
            Console.WriteLine($"{title}: {string.Join("  ", array)}");
        }
        private static void PrintLines(string title, string[] lines)
        {
            Console.WriteLine($"{title}:");
            for (int i = 0; i < lines.Length; i++)
            {
                Console.WriteLine(lines[i]);
            }
        }
    }
}