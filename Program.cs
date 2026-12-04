//ВАРИАНТ #2
using System;
using System.Diagnostics;
namespace PavlovaOlga.Lab3
{
    class Program
    {
        static void Main()
        {
            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\n=== ГЛАВНОЕ МЕНЮ ===");
                Console.WriteLine("1. Отгадай ответ");
                Console.WriteLine("2. Об авторе");
                Console.WriteLine("3. Сортировка массива");
                Console.WriteLine("4. Выход");

                Console.Write("Выберите пункт меню: ");
                string menuOption = Console.ReadLine();

                switch (menuOption)
                {
                    case "1":
                        GuessAnswerGame();
                        break;

                    case "2":
                        ShowAuthor();
                        break;

                    case "3":
                        SortArray();
                        break;

                    case "4":
                        exit = ExitProgram();
                        break;

                    default:
                        Console.WriteLine("Ошибка ввода! Введите число от 1 до 4:");
                        break;
                }
            }
            Console.ReadKey();
        }

        //метод для безопасного ввода дробного числа
        static double CorrectDouble(string prompt)
        {
            double res = 0.0;
            bool isValid = false;
            while (!isValid)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                isValid = double.TryParse(input, out res);
                if (!isValid)
                {
                    Console.WriteLine("Ошибка ввода! Введите число повторно: ");
                }
            }
            return res;
        }

        static double CorrectFunctionCalculate()
        {
            const double PI = Math.PI;
            while (true)
            {
                double a = CorrectDouble("Введите a: ");
                double b = CorrectDouble("Введите b: ");
                double b5 = Math.Pow(b, 5);
                if (b5 <= 0)
                {
                    Console.WriteLine("Ошибка ОДЗ: b должно быть больше нуля!");
                    continue;
                }
                double num = PI * Math.Log(b5);
                a = a * PI / 180;
                double denom = Math.Sin(a) + 1;
                if (denom == 0)
                {
                    Console.WriteLine("Ошибка: деление на ноль!");
                    continue;
                }
                double res = num / denom;
                return Math.Round(res, 2);
            }
        }

        // 1. Отгадай ответ
        static void GuessAnswerGame()
        {
            Console.WriteLine("\n=== ОТГАДАЙ ОТВЕТ ===");
            Console.WriteLine("f = Pi * Ln(b^5) / (Sin(a) + 1)");
            double res = CorrectFunctionCalculate();
            int countTry = 3;
            Console.WriteLine($"Введите предполагаемый ответ выражения (у вас {countTry} попытки): ");
            bool isCancel = false;
            while (countTry > 0 && !isCancel)
            {
                double ans = CorrectDouble("Введите предполагаемый ответ");
                if (ans > res)
                {
                    Console.WriteLine("Неверно. Ответ меньше. Осталось " + (countTry - 1) + " попыток");
                    countTry--;
                }
                else if (ans<res)
                {
                    Console.WriteLine("Неверно. Ответ больше. Осталось " + (countTry - 1) + " попыток");
                    countTry--;  
                }
                else
                {
                    Console.WriteLine("Верно. Вы выиграли! Правильный ответ:" + res);
                    isCancel = true;
                }
            }
            if (countTry == 0)
                Console.WriteLine("Вы истратили все попытки и проиграли. Правильный ответ: " + res);
        }

        // 2. Об авторе
        static void ShowAuthor()
        {
            Console.WriteLine("\n=== ОБ АВТОРЕ ===");
            Console.WriteLine("Павлова Ольга Александровна 6101-090301D");
        }

        //метод для безопасного ввода целого числа
        static int CorrectInt(string prompt, int minValue, int maxValue)
        {
            int res=0;
            bool isValid = false;
            while (!isValid)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (int.TryParse(input, out res) && res >= minValue && res <= maxValue)
                {
                    isValid = true;
                }
                else Console.WriteLine("Ошибка ввода: число введено некорректно или вне допустимого диапазона! Введите число повторно: ");
            }
            return res;
        }

        //метод для размера массива
        static int ArrayLength()
        {
            return CorrectInt("Введите длину массива: ", 1, 100000);
        }

        //метод для создния массива
        static int[] CreateArray(int length, int minValue, int maxValue)
        {
            int[] array = new int[length];
            Random random = new Random();
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = random.Next(minValue, maxValue);
            }
            return array;
        }

        //метод для копии массива
        static int[] CopyArray(int[] originalArray)
        {
            return (int[])originalArray.Clone();
        }

        //метод для вывода массива
        static void PrintArray(int[] array)
        {
            if (array.Length > 10)
            {
                Console.WriteLine("Массив не может быть выведен на экран, так как длина массива больше 10");
                return;
            }
            for (int i = 0; i < array.Length; i++)
                if (array[i] != array[array.Length-1])
                    Console.Write("{0}, ", array[i]);
                else
                    Console.Write("{0} ", array[i]);
        }

        //методы сортировки массива
        static int[] BubbleSort(int[] array)
        {
            for (int i = array.Length - 2; i >= 0; i--)
            {
                for (int j = 0; j <= i; j++)
                {
                    if (array[j] > array[j + 1])
                    {
                        int temp = array[j];
                        array[j] = array[j + 1];
                        array[j + 1] = temp;
                    }
                }
            }
            return array;
        }

        static int[] InsertionSort(int[] array)
        {
            int j;
            for (int i = 1; i < array.Length; i++)
            {
                int temp = array[i];
                for (j = i - 1;  j >= 0 && array[j] > temp; j--)
                {
                    array[j + 1] = array[j];
                }
                array[j + 1] = temp;
            }
            return array;
        }

        // 3. Cортировка массива
        static void SortArray()
        {
            Console.WriteLine("\n=== СОРТИРОВКА МАССИВА ===");
            int[] originalArray = CreateArray(ArrayLength(), -25, 26);
            Console.WriteLine("\nИсходный массив:");
            PrintArray(originalArray);
            int[] arrayForBubble = CopyArray(originalArray);
            int[] arrayForInsertion = CopyArray(originalArray);

            Stopwatch timer = new Stopwatch();
            timer.Start();
            BubbleSort(arrayForBubble);
            timer.Stop();
            double timeBubble = timer.Elapsed.TotalMilliseconds;
            timer.Restart();
            InsertionSort(arrayForInsertion);
            timer.Stop();
            double timeInsertion = timer.Elapsed.TotalMilliseconds;
            Console.WriteLine("\nМассив после пузырьковой сортировки:");
            PrintArray(arrayForBubble);
            Console.WriteLine("\nМассив после сортировки вставками:");
            PrintArray(arrayForInsertion);

            Console.WriteLine("\n=== СРАВНЕНИЕ ВРЕМЕНИ ===");
            Console.WriteLine($"Пузырьковая сортировка: {timeBubble} мс");
            Console.WriteLine($"Сортировка вставками: {timeInsertion} мс");
            if (timeBubble < timeInsertion)
            {
                Console.WriteLine("В этом запуске быстрее пузырьковая сортировка.");
            }
            else if (timeInsertion < timeBubble)
            {
                Console.WriteLine("В этом запуске быстрее сортировка вставками.");
            }
            else
            {
                Console.WriteLine("Время сортировок одинаковое.");
            }
        }

        // 4. Выход из программы
        static bool ExitProgram()
        {
            bool exit = false;
            bool exitChoice = false;
            string choice = "";
            while (!exitChoice)
            {
                Console.WriteLine("Подтвердите выход из программы: нажмите н чтобы остаться в меню, д - выйти из меню");
                choice = Console.ReadLine();
                if (choice == "д")
                {
                    exit = true;
                    exitChoice = true;
                    Console.WriteLine("Вы вышли из меню");
                }
                else if (choice == "н")
                {
                    exit = false;
                    exitChoice = true;
                    Console.WriteLine("Вы остались в меню");
                    break;
                }
                else
                    Console.WriteLine("Ошибка! Введено некорректное значение");
            }
            return exit;
        }
    }
}